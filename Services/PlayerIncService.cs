using NationChanger.Models;
using NationChanger.Parsing;
using System.Text.RegularExpressions;

namespace NationChanger.Services;

public sealed class PlayerIncService
{
    private static readonly Regex SetHumanRegex = new(
        "^(?<prefix>\\s*sethuman\\s+)(?<playerId>\\d+)(?<middle>\\s+\")(?<tribe>[^\"]+)(?<suffix>\".*)$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static readonly string[] DefaultTribes =
    {
        "#TRIBE_TYPE_HUMAN_VIKING",
        "#TRIBE_TYPE_HUMAN_byzantine",
        "#TRIBE_TYPE_HUMAN_saracen"
    };

    public async Task<PlayerIncDocument> LoadAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Ścieżka do pliku nie może być pusta.", nameof(filePath));
        }

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Nie znaleziono pliku player.inc.", filePath);
        }

        var content = await File.ReadAllTextAsync(filePath, cancellationToken);
        var document = PlayerIncDocument.Parse(filePath, content);

        if (document.Players.Count == 0)
        {
            throw new InvalidDataException("Plik nie zawiera żadnych wpisów 'player ...'.");
        }

        return document;
    }

    public async Task<int> SaveAsync(PlayerIncDocument document, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);

        var content = document.BuildContent();
        await File.WriteAllTextAsync(document.FilePath, content, cancellationToken);

        var staticObjectsPath = Path.Combine(Path.GetDirectoryName(document.FilePath) ?? string.Empty, "staticobjects.inc");
        if (!File.Exists(staticObjectsPath))
        {
            return 0;
        }

        var playerTribes = document.Players.ToDictionary(player => player.PlayerId, player => ToStaticObjectsTribe(player.TribeType));
        return await UpdateStaticObjectsSetHumanAsync(staticObjectsPath, playerTribes, cancellationToken);
    }

    public async Task<(string FolderPath, int UpdatedSetHumanEntries)> SaveMapVariantAsync(PlayerIncDocument document, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);

        var mapFolderPath = Path.GetDirectoryName(document.FilePath);
        if (string.IsNullOrWhiteSpace(mapFolderPath) || !Directory.Exists(mapFolderPath))
        {
            throw new DirectoryNotFoundException("Nie znaleziono folderu mapy dla pliku player.inc.");
        }

        var playerZero = document.Players.FirstOrDefault(player => player.PlayerId == 0)
            ?? throw new InvalidDataException("Brak wpisu player 0 w player.inc.");

        var nationSuffix = BuildNationSuffix(playerZero.TribeType);
        var parentDirectory = Directory.GetParent(mapFolderPath)?.FullName
            ?? throw new InvalidOperationException("Nie można określić folderu nadrzędnego mapy.");

        var sourceFolderName = Path.GetFileName(mapFolderPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
        var targetFolderName = $"{sourceFolderName}_{nationSuffix}";
        var targetFolderPath = Path.Combine(parentDirectory, targetFolderName);

        if (Directory.Exists(targetFolderPath))
        {
            throw new IOException($"Folder docelowy już istnieje: {targetFolderPath}");
        }

        CopyDirectoryRecursive(mapFolderPath, targetFolderPath);

        var targetPlayerIncPath = Path.Combine(targetFolderPath, "player.inc");
        if (!File.Exists(targetPlayerIncPath))
        {
            throw new FileNotFoundException("Po skopiowaniu nie znaleziono player.inc w folderze docelowym.", targetPlayerIncPath);
        }

        var targetContent = document.BuildContent();
        await File.WriteAllTextAsync(targetPlayerIncPath, targetContent, cancellationToken);

        var targetStaticObjectsPath = Path.Combine(targetFolderPath, "staticobjects.inc");
        var updatedSetHumanEntries = 0;
        if (File.Exists(targetStaticObjectsPath))
        {
            var playerTribes = document.Players.ToDictionary(player => player.PlayerId, player => ToStaticObjectsTribe(player.TribeType));
            updatedSetHumanEntries = await UpdateStaticObjectsSetHumanAsync(targetStaticObjectsPath, playerTribes, cancellationToken);
        }

        return (targetFolderPath, updatedSetHumanEntries);
    }

    public static IEnumerable<string> BuildTribeSuggestions(IEnumerable<PlayerEntry> players)
    {
        var fromFile = players
            .Select(player => player.TribeType)
            .Where(value => !string.IsNullOrWhiteSpace(value));

        return fromFile
            .Concat(DefaultTribes)
            .Distinct(StringComparer.Ordinal)
            .OrderBy(value => value, StringComparer.Ordinal);
    }

    private static void CopyDirectoryRecursive(string sourceDirectory, string destinationDirectory)
    {
        Directory.CreateDirectory(destinationDirectory);

        foreach (var filePath in Directory.GetFiles(sourceDirectory))
        {
            var targetFilePath = Path.Combine(destinationDirectory, Path.GetFileName(filePath));
            File.Copy(filePath, targetFilePath, false);
        }

        foreach (var subDirectoryPath in Directory.GetDirectories(sourceDirectory))
        {
            var targetSubDirectoryPath = Path.Combine(destinationDirectory, Path.GetFileName(subDirectoryPath));
            CopyDirectoryRecursive(subDirectoryPath, targetSubDirectoryPath);
        }
    }

    private static async Task<int> UpdateStaticObjectsSetHumanAsync(
        string staticObjectsPath,
        IReadOnlyDictionary<int, string> playerTribes,
        CancellationToken cancellationToken)
    {
        var content = await File.ReadAllTextAsync(staticObjectsPath, cancellationToken);
        var lines = content.Replace("\r\n", "\n").Split('\n');
        var changedCount = 0;

        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            if (line.TrimStart().StartsWith("//", StringComparison.Ordinal))
            {
                continue;
            }

            var match = SetHumanRegex.Match(line);
            if (!match.Success)
            {
                continue;
            }

            if (!int.TryParse(match.Groups["playerId"].Value, out var playerId))
            {
                continue;
            }

            if (!playerTribes.TryGetValue(playerId, out var newTribe))
            {
                continue;
            }

            var oldTribe = match.Groups["tribe"].Value;
            if (string.Equals(oldTribe, newTribe, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            lines[i] = $"{match.Groups["prefix"].Value}{playerId}{match.Groups["middle"].Value}{newTribe}{match.Groups["suffix"].Value}";
            changedCount++;
        }

        if (changedCount > 0)
        {
            var updatedContent = string.Join("\r\n", lines);
            await File.WriteAllTextAsync(staticObjectsPath, updatedContent, cancellationToken);
        }

        return changedCount;
    }

    private static string ToStaticObjectsTribe(string playerIncTribe)
    {
        if (string.IsNullOrWhiteSpace(playerIncTribe))
        {
            return "viking";
        }

        return playerIncTribe switch
        {
            "#TRIBE_TYPE_HUMAN_VIKING" => "viking",
            "#TRIBE_TYPE_HUMAN_byzantine" => "byzantine",
            "#TRIBE_TYPE_HUMAN_saracen" => "saracen",
            _ => NormalizeFallbackTribe(playerIncTribe)
        };
    }

    private static string BuildNationSuffix(string playerIncTribe)
    {
        var normalizedTribe = ToStaticObjectsTribe(playerIncTribe);
        return normalizedTribe switch
        {
            "viking" => "vik",
            "byzantine" => "biz",
            "saracen" => "sar",
            _ => normalizedTribe
        };
    }

    private static string NormalizeFallbackTribe(string tribe)
    {
        const string prefix = "#TRIBE_TYPE_HUMAN_";
        if (tribe.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            return tribe[prefix.Length..].Trim().ToLowerInvariant();
        }

        return tribe.Trim().Trim('"').ToLowerInvariant();
    }
}
