namespace JsonMasker;

partial class MainForm
{
    // ── Designer boilerplate ──────────────────────────────────────────────────
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    // ── Color palette ─────────────────────────────────────────────────────────
    private static readonly Color ColorBack     = Color.FromArgb(210, 213, 220);
    private static readonly Color ColorPanel    = Color.FromArgb(228, 230, 235);
    private static readonly Color ColorAccent   = Color.FromArgb(30, 100, 200);
    private static readonly Color ColorGreen    = Color.FromArgb(40, 140, 70);
    internal static readonly Color ColorOrange  = Color.FromArgb(200, 100, 0);
    internal static readonly Color ColorRed     = Color.FromArgb(200, 50, 50);
    private static readonly Color ColorText     = Color.FromArgb(30, 30, 30);
    internal static readonly Color ColorSubText = Color.FromArgb(90, 95, 105);
    private static readonly Color ColorBorder   = Color.FromArgb(180, 185, 195);

    // ── Controls ─────────────────────────────────────────────────────────────
    private RichTextBox      _inputBox       = null!;
    private CheckedListBox   _fieldList      = null!;
    private RichTextBox      _outputBox      = null!;
    private Button           _loadFileBtn    = null!;
    private Button           _pasteBtn       = null!;
    private Button           _maskBtn        = null!;
    private Button           _copyBtn        = null!;
    private Button           _saveBtn        = null!;
    private Button           _clearBtn       = null!;
    private Button           _selectAllBtn   = null!;
    private Button           _deselectAllBtn = null!;
    private Label            _statusLabel    = null!;
    private Label            _outputLabel    = null!;
    private TextBox          _maskValueBox   = null!;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        // ── Form ──────────────────────────────────────────────────────────────
        Text          = "JSON Masker";
        MinimumSize   = new Size(1100, 680);
        Size          = new Size(1280, 760);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor     = ColorBack;
        Font          = new Font("Segoe UI", 9f);

        // ── Status bar ────────────────────────────────────────────────────────
        _statusLabel = new Label
        {
            Dock      = DockStyle.Bottom,
            Height    = 26,
            BackColor = Color.FromArgb(195, 198, 208),
            ForeColor = ColorSubText,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding   = new Padding(10, 0, 0, 0),
            Text      = "Ready  —  load or paste JSON to begin"
        };

        // ── Header ────────────────────────────────────────────────────────────
        var header = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 54,
            BackColor = Color.FromArgb(218, 220, 228)
        };
        var titleLabel = new Label
        {
            Text      = "JSON Masker",
            Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = ColorAccent,
            AutoSize  = true,
            Location  = new Point(16, 10)
        };
        var subtitleLabel = new Label
        {
            Text      = "Select fields and mask sensitive data",
            Font      = new Font("Segoe UI", 8.5f),
            ForeColor = ColorSubText,
            AutoSize  = true,
            Location  = new Point(18, 34)
        };
        header.Controls.AddRange([titleLabel, subtitleLabel]);

        // ── Three-column TableLayoutPanel ─────────────────────────────────────
        var mainTable = new TableLayoutPanel
        {
            Dock        = DockStyle.Fill,
            ColumnCount = 3,
            RowCount    = 1,
            BackColor   = ColorBack,
            Padding     = new Padding(10)
        };
        mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40f));
        mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240f));
        mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60f));

        // ── LEFT — Input JSON ─────────────────────────────────────────────────
        var inputPanel = MakePanel();
        var inputLabel = MakeSectionLabel("INPUT JSON");

        _inputBox = new RichTextBox
        {
            Dock        = DockStyle.Fill,
            BackColor   = ColorPanel,
            ForeColor   = ColorText,
            Font        = new Font("Cascadia Code", 9f),
            BorderStyle = BorderStyle.None,
            ScrollBars  = RichTextBoxScrollBars.Both,
            WordWrap    = false,
            AcceptsTab  = true
        };

        _loadFileBtn = MakeButton("📂 Open File", ColorAccent);
        _pasteBtn    = MakeButton("📋 Paste",     ColorSubText);
        _clearBtn    = MakeButton("✕ Clear",      ColorSubText);

        var inputBtnRow = new FlowLayoutPanel
        {
            Dock          = DockStyle.Bottom,
            Height        = 38,
            BackColor     = ColorPanel,
            FlowDirection = FlowDirection.LeftToRight,
            Padding       = new Padding(4, 5, 4, 0),
            WrapContents  = false
        };
        inputBtnRow.Controls.AddRange([_loadFileBtn, _pasteBtn, _clearBtn]);

        var inputInner = new Panel { Dock = DockStyle.Fill, BackColor = ColorPanel, Padding = new Padding(6) };
        inputInner.Controls.Add(_inputBox);

        inputPanel.Controls.Add(inputInner);
        inputPanel.Controls.Add(inputBtnRow);
        inputPanel.Controls.Add(inputLabel);

        // ── MIDDLE — Fields ───────────────────────────────────────────────────
        var fieldsPanel = MakePanel();
        var fieldsLabel = MakeSectionLabel("FIELDS");

        _fieldList = new CheckedListBox
        {
            Dock         = DockStyle.Fill,
            BackColor    = ColorPanel,
            ForeColor    = ColorText,
            BorderStyle  = BorderStyle.None,
            Font         = new Font("Cascadia Code", 8.5f),
            CheckOnClick = true,
            HorizontalScrollbar = true
        };
        
        var fieldToolTip = new ToolTip();
        _fieldList.MouseMove += (s, e) =>
        {
            int index = _fieldList.IndexFromPoint(e.Location);
            if (index >= 0)
                fieldToolTip.SetToolTip(_fieldList, _fieldList.Items[index].ToString());
        };

        _maskBtn        = MakeButton("🔒 Mask Selected", ColorOrange, fullWidth: true);
        _selectAllBtn   = MakeButton("☑ Select All",    ColorSubText);
        _deselectAllBtn = MakeButton("☐ Deselect All",  ColorSubText);
        _selectAllBtn.Width   = 110;
        _deselectAllBtn.Width = 110;

        var selectRow = new FlowLayoutPanel
        {
            Dock          = DockStyle.None,
            Width         = 228,
            Height        = 28,
            BackColor     = ColorPanel,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents  = false,
            Padding       = new Padding(0)
        };
        selectRow.Controls.AddRange([_selectAllBtn, _deselectAllBtn]);

        var maskLabel = new Label
        {
            Text      = "Replace masked value with:",
            ForeColor = ColorOrange,
            Font      = new Font("Segoe UI", 7.5f, FontStyle.Bold),
            Width     = 222,
            Height    = 16,
            Margin    = new Padding(2, 2, 2, 0)
        };

        _maskValueBox = new TextBox
        {
            Dock            = DockStyle.None,
            Width           = 222,
            Height          = 24,
            BackColor       = ColorPanel,
            ForeColor       = ColorText,
            Font            = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            BorderStyle     = BorderStyle.FixedSingle,
            PlaceholderText = "default: ***MASKED***",
            Margin          = new Padding(2, 0, 2, 2)
        };

        var fieldsBtnArea = new FlowLayoutPanel
        {
            Dock          = DockStyle.Bottom,
            Height        = 126,
            BackColor     = ColorPanel,
            FlowDirection = FlowDirection.TopDown,
            Padding       = new Padding(6, 2, 6, 2),
            WrapContents  = false
        };
        fieldsBtnArea.Controls.Add(maskLabel);
        fieldsBtnArea.Controls.Add(_maskValueBox);
        fieldsBtnArea.Controls.Add(_maskBtn);
        fieldsBtnArea.Controls.Add(selectRow);

        var fieldsInner = new Panel { Dock = DockStyle.Fill, BackColor = ColorPanel, Padding = new Padding(4, 4, 4, 0) };
        fieldsInner.Controls.Add(_fieldList);

        fieldsPanel.Controls.Add(fieldsInner);
        fieldsPanel.Controls.Add(fieldsBtnArea);
        fieldsPanel.Controls.Add(fieldsLabel);

        // ── RIGHT — Masked Output ─────────────────────────────────────────────
        var outputPanel = MakePanel();
        _outputLabel    = MakeSectionLabel("MASKED OUTPUT");

        _outputBox = new RichTextBox
        {
            Dock        = DockStyle.Fill,
            BackColor   = ColorPanel,
            ForeColor   = ColorText,
            Font        = new Font("Cascadia Code", 9f),
            BorderStyle = BorderStyle.None,
            ScrollBars  = RichTextBoxScrollBars.Both,
            WordWrap    = false,
            ReadOnly    = true
        };

        _copyBtn = MakeButton("📋 Copy",     ColorAccent);
        _saveBtn = MakeButton("💾 Save As…", ColorGreen);

        var outputBtnRow = new FlowLayoutPanel
        {
            Dock          = DockStyle.Bottom,
            Height        = 38,
            BackColor     = ColorPanel,
            FlowDirection = FlowDirection.LeftToRight,
            Padding       = new Padding(4, 5, 4, 0),
            WrapContents  = false
        };
        outputBtnRow.Controls.AddRange([_copyBtn, _saveBtn]);

        var outputInner = new Panel { Dock = DockStyle.Fill, BackColor = ColorPanel, Padding = new Padding(6) };
        outputInner.Controls.Add(_outputBox);

        outputPanel.Controls.Add(outputInner);
        outputPanel.Controls.Add(outputBtnRow);
        outputPanel.Controls.Add(_outputLabel);

        // ── Assemble ──────────────────────────────────────────────────────────
        mainTable.Controls.Add(inputPanel,  0, 0);
        mainTable.Controls.Add(fieldsPanel, 1, 0);
        mainTable.Controls.Add(outputPanel, 2, 0);

        Controls.Add(mainTable);
        Controls.Add(_statusLabel);
        Controls.Add(header);
    }

    // ── Factory helpers ───────────────────────────────────────────────────────

    private static Panel MakePanel() => new()
    {
        Dock      = DockStyle.Fill,
        BackColor = ColorPanel,
        Padding   = new Padding(0),
        Margin    = new Padding(4)
    };

    private static Label MakeSectionLabel(string text) => new()
    {
        Dock      = DockStyle.Top,
        Height    = 28,
        Text      = text,
        BackColor = Color.FromArgb(195, 198, 208),
        ForeColor = ColorAccent,
        Font      = new Font("Segoe UI", 8f, FontStyle.Bold),
        TextAlign = ContentAlignment.MiddleLeft,
        Padding   = new Padding(8, 0, 0, 0)
    };

    private static Button MakeButton(string text, Color foreColor, bool fullWidth = false) => new()
    {
        Text      = text,
        ForeColor = foreColor,
        BackColor = Color.FromArgb(205, 208, 218),
        FlatStyle = FlatStyle.Flat,
        Height    = 26,
        Width     = fullWidth ? 222 : 104,
        Margin    = new Padding(2, 0, 2, 0),
        Font      = new Font("Segoe UI", 8.5f),
        FlatAppearance = { BorderColor = ColorBorder, BorderSize = 1 },
        Cursor    = Cursors.Hand
    };
}