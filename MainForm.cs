using Microsoft.Web.WebView2.WinForms;

namespace AppBarExample;

public sealed class MainForm : Form
{
    const int VerticalDockThickness   = 420;
    const int HorizontalDockThickness = 200;
    const int FloatingWidth  = 1000;
    const int FloatingHeight = 680;
    const string HomeUrl = "https://www.bing.com";

    readonly TextBox  _address = new();
    readonly Button   _go      = new() { Text = "Go" };
    readonly Button   _menu    = new() { Text = "⋯", Font = new Font("Segoe UI", 12f, FontStyle.Bold) };
    readonly WebView2 _web     = new();
    readonly ContextMenuStrip   _dropdown     = new();
    readonly ToolStripMenuItem  _reserveItem  = new("Reserve space (AppBar registration)") { CheckOnClick = true };

    AppBar.Edge? _currentEdge;

    bool ReserveSpace => _reserveItem.Checked;

    public MainForm()
    {
        Text = "AppBar WebView";
        ClientSize = new Size(FloatingWidth, FloatingHeight);
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(320, 200);

        var topBar = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 48,
            ColumnCount = 3,
            RowCount = 1,
            Padding = new Padding(6),
        };
        topBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        topBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56));
        topBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40));
        topBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        _address.Dock = DockStyle.Fill;
        _go.Dock      = DockStyle.Fill;
        _menu.Dock    = DockStyle.Fill;
        _web.Dock     = DockStyle.Fill;

        topBar.Controls.Add(_address, 0, 0);
        topBar.Controls.Add(_go,      1, 0);
        topBar.Controls.Add(_menu,    2, 0);

        Controls.Add(_web);
        Controls.Add(topBar);

        _address.Text = HomeUrl;
        _address.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { Navigate(); e.Handled = e.SuppressKeyPress = true; } };
        _go.Click += (_, _) => Navigate();
        _menu.Click += (_, _) => _dropdown.Show(_menu, new Point(0, _menu.Height));

        BuildDropdown();

        Load += async (_, _) =>
        {
            await _web.EnsureCoreWebView2Async();
            Navigate();
        };

        FormClosing += (_, _) => AppBar.Unregister(Handle);
    }

    void BuildDropdown()
    {
        _reserveItem.CheckedChanged += (_, _) => OnReserveChanged();
        _dropdown.Items.Add(_reserveItem);
        _dropdown.Items.Add(new ToolStripSeparator());
        _dropdown.Items.Add("Dock Left",   null, (_, _) => DockTo(AppBar.Edge.Left));
        _dropdown.Items.Add("Dock Top",    null, (_, _) => DockTo(AppBar.Edge.Top));
        _dropdown.Items.Add("Dock Right",  null, (_, _) => DockTo(AppBar.Edge.Right));
        _dropdown.Items.Add("Dock Bottom", null, (_, _) => DockTo(AppBar.Edge.Bottom));
        _dropdown.Items.Add(new ToolStripSeparator());
        _dropdown.Items.Add("Undock",      null, (_, _) => Undock());
    }

    void OnReserveChanged()
    {
        if (ReserveSpace) AppBar.Register(Handle);
        else AppBar.Unregister(Handle);
        if (_currentEdge is { } edge) DockTo(edge);
    }

    void DockTo(AppBar.Edge edge)
    {
        _currentEdge = edge;
        FormBorderStyle = FormBorderStyle.None;
        bool vertical = edge is AppBar.Edge.Left or AppBar.Edge.Right;
        int thickness = vertical ? VerticalDockThickness : HorizontalDockThickness;
        AppBar.SetPosition(Handle, edge, thickness, ReserveSpace);
    }

    void Undock()
    {
        _currentEdge = null;
        AppBar.Unregister(Handle);
        _reserveItem.Checked = false;
        FormBorderStyle = FormBorderStyle.Sizable;
        AppBar.RestoreFloating(Handle, FloatingWidth, FloatingHeight);
    }

    void Navigate()
    {
        var raw = _address.Text?.Trim();
        if (string.IsNullOrEmpty(raw)) return;
        if (!raw.Contains("://")) raw = "https://" + raw;
        if (Uri.TryCreate(raw, UriKind.Absolute, out var uri))
            _web.Source = uri;
    }
}
