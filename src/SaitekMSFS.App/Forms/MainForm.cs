using SaitekMSFS.App.Controllers;
using SaitekMSFS.Core.Devices;
using SaitekMSFS.Core.Mapping;
using SaitekMSFS.Core.Services;

namespace SaitekMSFS.App.Forms;

/// <summary>
/// Main application window that shows connection status, connected panels,
/// and lets the user switch between mapping profiles.
/// </summary>
public partial class MainForm : Form
{
    private readonly DeviceManager _deviceManager;
    private readonly ProfileManager _profileManager;
    private readonly IFlightSimService _simService;
    private readonly PanelController _controller;

    private NotifyIcon? _trayIcon;
    private ContextMenuStrip? _trayMenu;

    public MainForm(
        DeviceManager deviceManager,
        ProfileManager profileManager,
        IFlightSimService simService,
        PanelController controller)
    {
        _deviceManager = deviceManager;
        _profileManager = profileManager;
        _simService = simService;
        _controller = controller;

        InitializeComponent();
        InitializeTray();
        RefreshPanelList();
        RefreshProfileList();
        UpdateSimStatus();

        _deviceManager.DeviceConnected += (_, _) => InvokeIfRequired(RefreshPanelList);
        _deviceManager.DeviceDisconnected += (_, _) => InvokeIfRequired(RefreshPanelList);
        _simService.Connected += (_, _) => InvokeIfRequired(UpdateSimStatus);
        _simService.Disconnected += (_, _) => InvokeIfRequired(UpdateSimStatus);
        _profileManager.ProfileChanged += (_, _) => InvokeIfRequired(RefreshProfileList);
    }

    private void InitializeTray()
    {
        _trayMenu = new ContextMenuStrip();
        _trayMenu.Items.Add("Show / Hide", null, (_, _) => ToggleVisibility());
        _trayMenu.Items.Add("-");
        _trayMenu.Items.Add("Exit", null, (_, _) => Application.Exit());

        _trayIcon = new NotifyIcon
        {
            Text = "MSFS Saitek Controller",
            Icon = SystemIcons.Application,
            ContextMenuStrip = _trayMenu,
            Visible = true,
        };
        _trayIcon.DoubleClick += (_, _) => ToggleVisibility();
    }

    private void ToggleVisibility()
    {
        Visible = !Visible;
        if (Visible) BringToFront();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing)
        {
            // Minimize to tray instead of closing when the user presses X.
            e.Cancel = true;
            Hide();
            return;
        }
        base.OnFormClosing(e);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _trayIcon?.Dispose();
        base.OnFormClosed(e);
    }

    // ------------------------------------------------------------------ //
    // UI helpers                                                           //
    // ------------------------------------------------------------------ //

    private void RefreshPanelList()
    {
        lstPanels.Items.Clear();
        foreach (var device in _deviceManager.Devices)
        {
            lstPanels.Items.Add($"{device.DisplayName}  [{(device.IsOpen ? "Open" : "Closed")}]");
        }
        lblPanelCount.Text = $"Panels detected: {_deviceManager.Devices.Count}";
    }

    private void RefreshProfileList()
    {
        cmbProfiles.Items.Clear();
        foreach (var name in _profileManager.ListProfiles())
            cmbProfiles.Items.Add(name);

        var active = _profileManager.ActiveProfile.Name;
        var idx = cmbProfiles.Items.IndexOf(active);
        if (idx >= 0)
            cmbProfiles.SelectedIndex = idx;
    }

    private void UpdateSimStatus()
    {
        bool connected = _simService.IsConnected;
        lblSimStatus.Text = connected ? "✔ Connected to MSFS 2020" : "✘ Not connected";
        lblSimStatus.ForeColor = connected ? Color.Green : Color.Red;
    }

    private void InvokeIfRequired(Action action)
    {
        if (InvokeRequired)
            BeginInvoke(action);
        else
            action();
    }

    // ------------------------------------------------------------------ //
    // Event handlers (buttons etc.)                                        //
    // ------------------------------------------------------------------ //

    private void btnLoadProfile_Click(object sender, EventArgs e)
    {
        if (cmbProfiles.SelectedItem is not string name) return;
        try
        {
            _profileManager.LoadProfile(name);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load profile:\n{ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnNewProfile_Click(object sender, EventArgs e)
    {
        using var dlg = new ProfileEditorForm(_profileManager);
        dlg.ShowDialog(this);
        RefreshProfileList();
    }

    private void btnReconnect_Click(object sender, EventArgs e)
    {
        _simService.Disconnect();
        _simService.Connect();
        UpdateSimStatus();
    }
}
