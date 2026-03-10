#nullable enable
namespace SaitekMSFS.App.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private GroupBox grpSim = null!;
    private Label lblSimStatus = null!;
    private Button btnReconnect = null!;
    private GroupBox grpPanels = null!;
    private Label lblPanelCount = null!;
    private ListBox lstPanels = null!;
    private GroupBox grpProfiles = null!;
    private ComboBox cmbProfiles = null!;
    private Button btnLoadProfile = null!;
    private Button btnNewProfile = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        Text = "MSFS 2020 – Saitek Flight Panels Controller";
        Size = new Size(520, 460);
        MinimumSize = new Size(520, 460);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.Sizable;

        // ---- Simulator status group ----
        grpSim = new GroupBox { Text = "Simulator", Dock = DockStyle.Top, Height = 70, Padding = new Padding(8) };
        lblSimStatus = new Label { AutoSize = true, Location = new Point(10, 24), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
        btnReconnect = new Button { Text = "Reconnect", Location = new Point(grpSim.Width - 110, 22), Width = 100, Height = 28, Anchor = AnchorStyles.Top | AnchorStyles.Right };
        btnReconnect.Click += (object? s, EventArgs ev) => btnReconnect_Click(s!, ev);
        grpSim.Controls.AddRange(new Control[] { lblSimStatus, btnReconnect });

        // ---- Panels group ----
        grpPanels = new GroupBox { Text = "Connected Panels", Dock = DockStyle.Fill, Padding = new Padding(8) };
        lblPanelCount = new Label { AutoSize = true, Location = new Point(10, 24) };
        lstPanels = new ListBox { Location = new Point(10, 45), Size = new Size(460, 130), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        grpPanels.Controls.AddRange(new Control[] { lblPanelCount, lstPanels });

        // ---- Profiles group ----
        grpProfiles = new GroupBox { Text = "Mapping Profiles", Dock = DockStyle.Bottom, Height = 120, Padding = new Padding(8) };
        cmbProfiles = new ComboBox { Location = new Point(10, 24), Width = 320, DropDownStyle = ComboBoxStyle.DropDownList, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        btnLoadProfile = new Button { Text = "Load", Location = new Point(340, 23), Width = 70, Height = 28 };
        btnNewProfile = new Button { Text = "New / Edit…", Location = new Point(420, 23), Width = 90, Height = 28 };
        btnLoadProfile.Click += (object? s, EventArgs ev) => btnLoadProfile_Click(s!, ev);
        btnNewProfile.Click += (object? s, EventArgs ev) => btnNewProfile_Click(s!, ev);
        grpProfiles.Controls.AddRange(new Control[] { cmbProfiles, btnLoadProfile, btnNewProfile });

        // ---- Layout ----
        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8) };
        panel.Controls.Add(grpPanels);

        Controls.Add(panel);
        Controls.Add(grpProfiles);
        Controls.Add(grpSim);
    }
}
