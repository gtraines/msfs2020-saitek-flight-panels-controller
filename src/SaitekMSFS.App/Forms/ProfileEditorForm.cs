using SaitekMSFS.Core.Mapping;

namespace SaitekMSFS.App.Forms;

/// <summary>
/// Dialog for creating a new mapping profile or editing an existing one.
/// Shows a list of bindings with Add / Edit / Delete / Save capabilities.
/// </summary>
public class ProfileEditorForm : Form
{
    private readonly ProfileManager _profileManager;

    private TextBox txtProfileName = null!;
    private TextBox txtDescription = null!;
    private DataGridView dgvBindings = null!;
    private Button btnAdd = null!;
    private Button btnRemove = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;

    public ProfileEditorForm(ProfileManager profileManager)
    {
        _profileManager = profileManager;
        InitializeComponent();
        PopulateFromProfile(_profileManager.ActiveProfile);
    }

    private void InitializeComponent()
    {
        Text = "Profile Editor";
        Size = new Size(780, 560);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimumSize = new Size(600, 400);

        var lblName = new Label { Text = "Profile Name:", Location = new Point(10, 12), AutoSize = true };
        txtProfileName = new TextBox { Location = new Point(120, 10), Width = 300 };
        var lblDesc = new Label { Text = "Description:", Location = new Point(10, 42), AutoSize = true };
        txtDescription = new TextBox { Location = new Point(120, 40), Width = 420, Multiline = false };

        dgvBindings = new DataGridView
        {
            Location = new Point(10, 75),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Size = new Size(ClientSize.Width - 20, ClientSize.Height - 145),
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AllowUserToAddRows = false,
        };

        dgvBindings.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Name", FillWeight = 20 });
        dgvBindings.Columns.Add(new DataGridViewTextBoxColumn { Name = "PanelType", HeaderText = "Panel", FillWeight = 15 });
        dgvBindings.Columns.Add(new DataGridViewTextBoxColumn { Name = "InputName", HeaderText = "Input", FillWeight = 20 });
        dgvBindings.Columns.Add(new DataGridViewTextBoxColumn { Name = "OnPress", HeaderText = "On Press", FillWeight = 10 });
        dgvBindings.Columns.Add(new DataGridViewTextBoxColumn { Name = "ActionType", HeaderText = "Action", FillWeight = 15 });
        dgvBindings.Columns.Add(new DataGridViewTextBoxColumn { Name = "EventName", HeaderText = "Event / Variable", FillWeight = 20 });

        btnAdd = new Button { Text = "Add", Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
        btnRemove = new Button { Text = "Remove", Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
        btnSave = new Button { Text = "Save", Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
        btnCancel = new Button { Text = "Cancel", Anchor = AnchorStyles.Bottom | AnchorStyles.Right };

        btnAdd.Click += BtnAdd_Click;
        btnRemove.Click += BtnRemove_Click;
        btnSave.Click += BtnSave_Click;
        btnCancel.Click += (_, _) => DialogResult = DialogResult.Cancel;

        var btnPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 40,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(4),
        };
        btnPanel.Controls.AddRange(new Control[] { btnCancel, btnSave, btnRemove, btnAdd });

        Controls.AddRange(new Control[] { lblName, txtProfileName, lblDesc, txtDescription, dgvBindings, btnPanel });
        ResumeLayout();
    }

    private void PopulateFromProfile(MappingProfile profile)
    {
        txtProfileName.Text = profile.Name;
        txtDescription.Text = profile.Description;
        dgvBindings.Rows.Clear();

        foreach (var binding in profile.Bindings)
        {
            dgvBindings.Rows.Add(
                binding.Name,
                binding.PanelType,
                binding.InputName,
                binding.OnPress,
                binding.ActionType.ToString(),
                binding.EventName ?? binding.VariableName ?? binding.KeyStroke ?? "");
        }
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        // Simple stub: add a blank row for user to fill in
        dgvBindings.Rows.Add("New Binding", "MultiPanel", "ApMaster", true, "SimEvent", "AP_MASTER");
    }

    private void BtnRemove_Click(object? sender, EventArgs e)
    {
        foreach (DataGridViewRow row in dgvBindings.SelectedRows)
        {
            if (!row.IsNewRow)
                dgvBindings.Rows.Remove(row);
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        var profile = BuildProfileFromGrid();
        _profileManager.SetActiveProfile(profile);

        var name = txtProfileName.Text.Trim();
        if (!string.IsNullOrEmpty(name))
        {
            try
            {
                _profileManager.SaveProfile(name);
                MessageBox.Show($"Profile '{name}' saved.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save profile:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private MappingProfile BuildProfileFromGrid()
    {
        var profile = new MappingProfile
        {
            Name = txtProfileName.Text.Trim(),
            Description = txtDescription.Text.Trim(),
        };

        foreach (DataGridViewRow row in dgvBindings.Rows)
        {
            if (row.IsNewRow) continue;

            Enum.TryParse<ActionType>(row.Cells["ActionType"].Value?.ToString(), out var actionType);
            bool.TryParse(row.Cells["OnPress"].Value?.ToString(), out bool onPress);

            profile.Bindings.Add(new PanelBinding
            {
                Name = row.Cells["Name"].Value?.ToString() ?? "",
                PanelType = row.Cells["PanelType"].Value?.ToString() ?? "",
                InputName = row.Cells["InputName"].Value?.ToString() ?? "",
                OnPress = onPress,
                ActionType = actionType,
                EventName = actionType == ActionType.SimEvent
                    ? row.Cells["EventName"].Value?.ToString()
                    : null,
                VariableName = actionType == ActionType.SimVariable
                    ? row.Cells["EventName"].Value?.ToString()
                    : null,
                KeyStroke = actionType == ActionType.KeyStroke
                    ? row.Cells["EventName"].Value?.ToString()
                    : null,
            });
        }

        return profile;
    }
}
