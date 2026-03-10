using SaitekMSFS.App.Controllers;
using SaitekMSFS.App.Services;
using SaitekMSFS.Core.Devices;
using SaitekMSFS.Core.Mapping;

namespace SaitekMSFS.App;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var profilesDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SaitekMSFS", "Profiles");

        using var deviceManager = new DeviceManager();
        using var simService = new SimConnectService();

        var profileManager = new ProfileManager(profilesDir);

        // Ensure a default profile exists on first run
        if (!profileManager.ListProfiles().Any())
        {
            var defaultProfile = profileManager.CreateDefaultProfile("Default");
            profileManager.SaveProfile("Default");
        }
        else
        {
            profileManager.LoadProfile(profileManager.ListProfiles().First());
        }

        using var controller = new PanelController(deviceManager, profileManager, simService);

        deviceManager.Initialize();
        controller.Start();

        using var mainForm = new Forms.MainForm(deviceManager, profileManager, simService, controller);
        Application.Run(mainForm);

        controller.Stop();
        deviceManager.Shutdown();
    }
}
