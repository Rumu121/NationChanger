using NationChanger.Models;
using System.Text.RegularExpressions;

namespace NationChanger.Parsing;

public sealed class PlayerIncDocument
{
    private static readonly Regex PlayerLineRegex = new(
        @"^\s*player\s+(?<id>\d+)\s+(?<playerType>#\S+)\s+(?<tribeType>#\S+)\s+(?<colorType>#\S+)",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public PlayerIncDocument(string filePath, IReadOnlyList<string> lines, IReadOnlyList<PlayerEntry> players)
    {
        FilePath = filePath;
        Lines = lines;
        Players = players;
    }

    public string FilePath { get; }

    public IReadOnlyList<string> Lines { get; }

    public IReadOnlyList<PlayerEntry> Players { get; }

    public static PlayerIncDocument Parse(string filePath, string content)
    {
        var normalized = content.Replace("\r\n", "\n");
        var rawLines = normalized.Split('\n');
        var lineList = rawLines.ToList();
        var players = new List<PlayerEntry>();

        for (var i = 0; i < lineList.Count; i++)
        {
            var line = lineList[i];
            if (line.TrimStart().StartsWith("//", StringComparison.Ordinal))
            {
                continue;
            }

            var match = PlayerLineRegex.Match(line);
            if (!match.Success)
            {
                continue;
            }

            var playerIdText = match.Groups["id"].Value;
            if (!int.TryParse(playerIdText, out var playerId))
            {
                throw new FormatException($"Niepoprawny numer gracza w linii {i + 1}: '{playerIdText}'.");
            }

            players.Add(new PlayerEntry
            {
                PlayerId = playerId,
                PlayerType = match.Groups["playerType"].Value,
                TribeType = match.Groups["tribeType"].Value,
                ColorType = match.Groups["colorType"].Value,
                SourceLineIndex = i
            });
        }

        return new PlayerIncDocument(filePath, lineList, players);
    }

    public string BuildContent()
    {
        var updatedLines = Lines.ToArray();

        foreach (var player in Players)
        {
            if (player.SourceLineIndex < 0 || player.SourceLineIndex >= updatedLines.Length)
            {
                throw new InvalidOperationException($"Niepoprawny indeks linii dla gracza {player.PlayerId}.");
            }

            var originalLine = updatedLines[player.SourceLineIndex];
            var match = PlayerLineRegex.Match(originalLine);
            if (!match.Success)
            {
                throw new InvalidOperationException($"Nie mo¿na zaktualizowaæ linii {player.SourceLineIndex + 1} (format player jest niepoprawny).");
            }

            var replacement = $"player {player.PlayerId} {player.PlayerType} {player.TribeType} {player.ColorType}";
            updatedLines[player.SourceLineIndex] = PlayerLineRegex.Replace(originalLine, replacement, 1);
        }

        return string.Join("\r\n", updatedLines);
    }
}
