namespace NationChanger.UI;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;
    private TableLayoutPanel rootLayoutPanel = null!;
    private TableLayoutPanel actionsLayoutPanel = null!;
    private Button openButton = null!;
    private TextBox filePathTextBox = null!;
    private ComboBox selectedNationComboBox = null!;
    private Button applySelectedButton = null!;
    private Button saveButton = null!;
    private Button saveMapButton = null!;
    private DataGridView playersGrid = null!;
    private StatusStrip mainStatusStrip = null!;
    private ToolStripStatusLabel statusLabel = null!;
    private DataGridViewTextBoxColumn playerIdColumn = null!;
    private DataGridViewTextBoxColumn playerTypeColumn = null!;
    private DataGridViewComboBoxColumn nationColumn = null!;
    private DataGridViewTextBoxColumn colorColumn = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        rootLayoutPanel = new TableLayoutPanel();
        actionsLayoutPanel = new TableLayoutPanel();
        openButton = new Button();
        filePathTextBox = new TextBox();
        selectedNationComboBox = new ComboBox();
        applySelectedButton = new Button();
        saveButton = new Button();
        saveMapButton = new Button();
        playersGrid = new DataGridView();
        playerIdColumn = new DataGridViewTextBoxColumn();
        playerTypeColumn = new DataGridViewTextBoxColumn();
        nationColumn = new DataGridViewComboBoxColumn();
        colorColumn = new DataGridViewTextBoxColumn();
        mainStatusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();
        rootLayoutPanel.SuspendLayout();
        actionsLayoutPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)playersGrid).BeginInit();
        mainStatusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // rootLayoutPanel
        // 
        rootLayoutPanel.ColumnCount = 1;
        rootLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayoutPanel.Controls.Add(actionsLayoutPanel, 0, 0);
        rootLayoutPanel.Controls.Add(playersGrid, 0, 1);
        rootLayoutPanel.Controls.Add(mainStatusStrip, 0, 2);
        rootLayoutPanel.Dock = DockStyle.Fill;
        rootLayoutPanel.Location = new Point(0, 0);
        rootLayoutPanel.Name = "rootLayoutPanel";
        rootLayoutPanel.RowCount = 3;
        rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        rootLayoutPanel.Size = new Size(1220, 660);
        rootLayoutPanel.TabIndex = 0;
        // 
        // actionsLayoutPanel
        // 
        actionsLayoutPanel.ColumnCount = 5;
        actionsLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
        actionsLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        actionsLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260F));
        actionsLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        actionsLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        actionsLayoutPanel.Controls.Add(openButton, 0, 0);
        actionsLayoutPanel.Controls.Add(filePathTextBox, 1, 0);
        actionsLayoutPanel.Controls.Add(selectedNationComboBox, 2, 0);
        actionsLayoutPanel.Controls.Add(applySelectedButton, 3, 0);
        actionsLayoutPanel.Controls.Add(saveButton, 3, 1);
        actionsLayoutPanel.Controls.Add(saveMapButton, 4, 1);
        actionsLayoutPanel.Dock = DockStyle.Fill;
        actionsLayoutPanel.Location = new Point(8, 8);
        actionsLayoutPanel.Margin = new Padding(8);
        actionsLayoutPanel.Name = "actionsLayoutPanel";
        actionsLayoutPanel.RowCount = 2;
        actionsLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        actionsLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        actionsLayoutPanel.Size = new Size(1204, 72);
        actionsLayoutPanel.TabIndex = 0;
        // 
        // openButton
        // 
        openButton.Dock = DockStyle.Fill;
        openButton.Location = new Point(3, 3);
        openButton.Name = "openButton";
        actionsLayoutPanel.SetRowSpan(openButton, 2);
        openButton.Size = new Size(114, 66);
        openButton.TabIndex = 0;
        openButton.Text = "Otwórz folder";
        openButton.UseVisualStyleBackColor = true;
        openButton.Click += OpenButton_Click;
        // 
        // filePathTextBox
        // 
        filePathTextBox.Dock = DockStyle.Fill;
        filePathTextBox.Location = new Point(123, 3);
        filePathTextBox.Name = "filePathTextBox";
        actionsLayoutPanel.SetRowSpan(filePathTextBox, 2);
        filePathTextBox.ReadOnly = true;
        filePathTextBox.Size = new Size(458, 23);
        filePathTextBox.TabIndex = 1;
        // 
        // selectedNationComboBox
        // 
        selectedNationComboBox.Dock = DockStyle.Fill;
        selectedNationComboBox.FormattingEnabled = true;
        selectedNationComboBox.Location = new Point(587, 3);
        selectedNationComboBox.Name = "selectedNationComboBox";
        selectedNationComboBox.Size = new Size(254, 23);
        selectedNationComboBox.TabIndex = 2;
        // 
        // applySelectedButton
        // 
        applySelectedButton.Dock = DockStyle.Fill;
        applySelectedButton.Location = new Point(847, 3);
        applySelectedButton.Name = "applySelectedButton";
        applySelectedButton.Size = new Size(174, 30);
        applySelectedButton.TabIndex = 3;
        applySelectedButton.Text = "Ustaw nację zaznaczonym";
        applySelectedButton.UseVisualStyleBackColor = true;
        applySelectedButton.Click += ApplySelectedButton_Click;
        // 
        // saveButton
        // 
        saveButton.Dock = DockStyle.Fill;
        saveButton.Location = new Point(847, 39);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(174, 30);
        saveButton.TabIndex = 4;
        saveButton.Text = "Zapisz";
        saveButton.UseVisualStyleBackColor = true;
        saveButton.Click += SaveButton_Click;
        // 
        // saveMapButton
        // 
        saveMapButton.Dock = DockStyle.Fill;
        saveMapButton.Location = new Point(1027, 39);
        saveMapButton.Name = "saveMapButton";
        saveMapButton.Size = new Size(174, 30);
        saveMapButton.TabIndex = 5;
        saveMapButton.Text = "Zapisz mapę";
        saveMapButton.UseVisualStyleBackColor = true;
        saveMapButton.Click += SaveMapButton_Click;
        // 
        // playersGrid
        // 
        playersGrid.AllowUserToAddRows = false;
        playersGrid.AllowUserToDeleteRows = false;
        playersGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        playersGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        playersGrid.Columns.AddRange(new DataGridViewColumn[] { playerIdColumn, playerTypeColumn, nationColumn, colorColumn });
        playersGrid.Dock = DockStyle.Fill;
        playersGrid.Location = new Point(8, 96);
        playersGrid.Margin = new Padding(8);
        playersGrid.MultiSelect = true;
        playersGrid.Name = "playersGrid";
        playersGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        playersGrid.Size = new Size(1204, 530);
        playersGrid.TabIndex = 1;
        // 
        // playerIdColumn
        // 
        playerIdColumn.DataPropertyName = "PlayerId";
        playerIdColumn.FillWeight = 60F;
        playerIdColumn.HeaderText = "Player ID";
        playerIdColumn.Name = "playerIdColumn";
        playerIdColumn.ReadOnly = true;
        // 
        // playerTypeColumn
        // 
        playerTypeColumn.DataPropertyName = "PlayerType";
        playerTypeColumn.FillWeight = 140F;
        playerTypeColumn.HeaderText = "Typ gracza";
        playerTypeColumn.Name = "playerTypeColumn";
        playerTypeColumn.ReadOnly = true;
        // 
        // nationColumn
        // 
        nationColumn.DataPropertyName = "TribeType";
        nationColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
        nationColumn.FillWeight = 170F;
        nationColumn.FlatStyle = FlatStyle.Flat;
        nationColumn.HeaderText = "Nacja";
        nationColumn.Name = "nationColumn";
        nationColumn.Resizable = DataGridViewTriState.True;
        nationColumn.SortMode = DataGridViewColumnSortMode.Automatic;
        // 
        // colorColumn
        // 
        colorColumn.DataPropertyName = "ColorType";
        colorColumn.FillWeight = 130F;
        colorColumn.HeaderText = "Kolor";
        colorColumn.Name = "colorColumn";
        colorColumn.ReadOnly = true;
        // 
        // mainStatusStrip
        // 
        mainStatusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
        mainStatusStrip.Location = new Point(0, 634);
        mainStatusStrip.Name = "mainStatusStrip";
        mainStatusStrip.Size = new Size(1220, 26);
        mainStatusStrip.TabIndex = 2;
        mainStatusStrip.Text = "statusStrip1";
        // 
        // statusLabel
        // 
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(125, 21);
        statusLabel.Text = "Gotowy do pracy.";
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1220, 660);
        Controls.Add(rootLayoutPanel);
        MinimumSize = new Size(1000, 500);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Nation Changer (player.inc)";
        rootLayoutPanel.ResumeLayout(false);
        rootLayoutPanel.PerformLayout();
        actionsLayoutPanel.ResumeLayout(false);
        actionsLayoutPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)playersGrid).EndInit();
        mainStatusStrip.ResumeLayout(false);
        mainStatusStrip.PerformLayout();
        ResumeLayout(false);
    }
}
