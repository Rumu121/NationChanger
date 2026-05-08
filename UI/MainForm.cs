using NationChanger.Models;
using NationChanger.Parsing;
using NationChanger.Services;
using System.ComponentModel;

namespace NationChanger.UI;

public partial class MainForm : Form
{
    private readonly PlayerIncService playerIncService;
    private readonly BindingList<PlayerEntry> playerEntries;
    private PlayerIncDocument? currentDocument;

    public MainForm()
    {
        InitializeComponent();

        playerIncService = new PlayerIncService();
        playerEntries = new BindingList<PlayerEntry>();

        playersGrid.AutoGenerateColumns = false;
        playersGrid.DataSource = playerEntries;
    }

    private async void OpenButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "Wybierz folder mapy zawierający plik player.inc",
            UseDescriptionForTitle = true,
            ShowNewFolderButton = false
        };

        if (dialog.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(dialog.SelectedPath))
        {
            return;
        }

        var selectedDirectory = dialog.SelectedPath;
        var directPlayerIncPath = Path.Combine(selectedDirectory, "player.inc");
        if (File.Exists(directPlayerIncPath))
        {
            await LoadDocumentAsync(directPlayerIncPath);
            return;
        }

        var nestedMatches = Directory
            .GetFiles(selectedDirectory, "player.inc", SearchOption.AllDirectories)
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (nestedMatches.Length == 0)
        {
            MessageBox.Show(this, "W wybranym folderze nie znaleziono pliku player.inc.", "Brak pliku", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        await LoadDocumentAsync(nestedMatches[0]);
    }

    private async Task LoadDocumentAsync(string filePath)
    {
        try
        {
            SetUiBusyState(true, "Wczytywanie pliku...");
            currentDocument = await playerIncService.LoadAsync(filePath);

            playerEntries.Clear();
            foreach (var player in currentDocument.Players.OrderBy(player => player.PlayerId))
            {
                playerEntries.Add(player);
            }

            FillTribeLists(currentDocument.Players);
            filePathTextBox.Text = filePath;
            statusLabel.Text = $"Wczytano: {Path.GetFileName(filePath)} (gracze: {playerEntries.Count}).";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Błąd wczytywania", MessageBoxButtons.OK, MessageBoxIcon.Error);
            statusLabel.Text = "Błąd wczytywania pliku.";
        }
        finally
        {
            SetUiBusyState(false, string.Empty);
        }
    }

    private void FillTribeLists(IEnumerable<PlayerEntry> players)
    {
        var suggestions = PlayerIncService.BuildTribeSuggestions(players).ToArray();

        selectedNationComboBox.BeginUpdate();
        selectedNationComboBox.Items.Clear();
        selectedNationComboBox.Items.AddRange(suggestions);
        if (selectedNationComboBox.Items.Count > 0)
        {
            selectedNationComboBox.SelectedIndex = 0;
        }

        selectedNationComboBox.EndUpdate();

        if (nationColumn is DataGridViewComboBoxColumn comboColumn)
        {
            comboColumn.Items.Clear();
            comboColumn.Items.AddRange(suggestions);
        }
    }

    private void ApplySelectedButton_Click(object? sender, EventArgs e)
    {
        if (currentDocument is null)
        {
            MessageBox.Show(this, "Najpierw wczytaj plik player.inc.", "Brak pliku", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(selectedNationComboBox.Text))
        {
            MessageBox.Show(this, "Wybierz lub wpisz nację.", "Brak nacji", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var selectedRows = playersGrid.SelectedRows.Cast<DataGridViewRow>().Where(row => row.DataBoundItem is PlayerEntry).ToArray();
        if (selectedRows.Length == 0)
        {
            MessageBox.Show(this, "Zaznacz przynajmniej jednego gracza w tabeli.", "Brak zaznaczenia", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        foreach (var row in selectedRows)
        {
            if (row.DataBoundItem is PlayerEntry player)
            {
                player.TribeType = selectedNationComboBox.Text.Trim();
            }
        }

        playersGrid.Refresh();
        statusLabel.Text = $"Zmieniono nację dla {selectedRows.Length} graczy.";
    }

    private async void SaveButton_Click(object? sender, EventArgs e)
    {
        if (currentDocument is null)
        {
            MessageBox.Show(this, "Najpierw wczytaj plik player.inc.", "Brak pliku", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            SetUiBusyState(true, "Zapisywanie...");
            var updatedSetHumanEntries = await playerIncService.SaveAsync(currentDocument);
            statusLabel.Text = $"Zapisano zmiany: {currentDocument.FilePath}. sethuman zaktualizowane: {updatedSetHumanEntries}.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Błąd zapisu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            statusLabel.Text = "Błąd zapisu pliku.";
        }
        finally
        {
            SetUiBusyState(false, string.Empty);
        }
    }

    private async void SaveMapButton_Click(object? sender, EventArgs e)
    {
        if (currentDocument is null)
        {
            MessageBox.Show(this, "Najpierw wczytaj plik player.inc.", "Brak pliku", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            SetUiBusyState(true, "Zapisywanie folderu mapy...");
            var result = await playerIncService.SaveMapVariantAsync(currentDocument);
            statusLabel.Text = $"Zapisano kopię mapy: {result.FolderPath}. sethuman zaktualizowane: {result.UpdatedSetHumanEntries}.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Błąd zapisu mapy", MessageBoxButtons.OK, MessageBoxIcon.Error);
            statusLabel.Text = "Błąd zapisu folderu mapy.";
        }
        finally
        {
            SetUiBusyState(false, string.Empty);
        }
    }

    private void SetUiBusyState(bool busy, string operationMessage)
    {
        openButton.Enabled = !busy;
        saveButton.Enabled = !busy;
        saveMapButton.Enabled = !busy;
        applySelectedButton.Enabled = !busy;
        playersGrid.Enabled = !busy;
        if (!string.IsNullOrWhiteSpace(operationMessage))
        {
            statusLabel.Text = operationMessage;
        }

        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
    }
}
