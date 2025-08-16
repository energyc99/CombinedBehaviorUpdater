using System;
using System.Diagnostics;
using System.IO;
using System.Media;
using System.Threading;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.UIA2;
using Serilog;

namespace CombinedBehaviorUpdater
{
    internal class Program
    {
        private static string _fnisPath = "";
        private static string _fnisRedirectPath = "";
        private static string _nemesisPath = "";
        
        private static string _redirectCharacterPath = "";
        private static string _redirectActorsPath = "";
        private static string _redirectAuxbonesPath = "";

        private static string _actorsPath = "";
        private static string _auxbonesPath = "";
        
        private static string _soundPath = "";
        
        public static void Main(string[] args)
        {
            try
            {
                var start = DateTime.Now;
                ConfigLog();
                FindPath();
                CleanBefore();
                var fnisStart = DateTime.Now;
                Fnis();
                var fnisEnd = DateTime.Now;
                var nemesisStart = DateTime.Now;
                Nemesis();
                var nemesisEnd = DateTime.Now;
                Adjust();
                CleanAfter();
                var end = DateTime.Now;
            
                var soundPlayer = new SoundPlayer(_soundPath);
                soundPlayer.Play();
                Log.Information($"FNIS time: {fnisEnd - fnisStart}");
                Log.Information($"Nemesis time: {nemesisEnd - nemesisStart}");
                Log.Information($"Total time: {end - start}");
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
            catch (Exception e)
            {
                Log.Error(e, "Error occurred");
            }
        }

        private static void ConfigLog()
        {
            if (File.Exists("CombinedBehaviorUpdater.log"))
            {
                File.WriteAllText("CombinedBehaviorUpdater.log", "");
                Log.Information("Cleared log file");
            }
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss.fff} {Level:u3}] {Message:lj}{NewLine}{Exception}")
                .WriteTo.File("CombinedBehaviorUpdater.log", outputTemplate: "[{Timestamp:HH:mm:ss.fff} {Level:u3}] {Message:lj}{NewLine}{Exception}")
                .CreateLogger();
        }

        private static void FindPath()
        {
            var dataDir = Directory.GetParent(Directory.GetCurrentDirectory()).FullName;
            Log.Information($"Data directory: {dataDir}");
            _fnisPath = Path.Combine(dataDir, "tools", "GenerateFNIS_for_Users", "GenerateFNISforUsers.exe");
            Log.Information($"FNIS path: {_fnisPath}");
            _fnisRedirectPath = Path.Combine(dataDir, "__FNIS_Redirect");
            Log.Information($"FNIS redirect path: {_fnisRedirectPath}");
            _nemesisPath = Path.Combine(dataDir, "Nemesis_Engine", "Nemesis Unlimited Behavior Engine.exe");
            Log.Information($"Nemesis path: {_nemesisPath}");
            _redirectCharacterPath = Path.Combine(dataDir, "__FNIS_Redirect", "meshes", "actors", "character");
            Log.Information($"Redirect character path: {_redirectCharacterPath}");
            _redirectActorsPath = Path.Combine(dataDir, "__FNIS_Redirect", "meshes", "actors");
            Log.Information($"Redirect actors path: {_redirectActorsPath}");
            _redirectAuxbonesPath = Path.Combine(dataDir, "__FNIS_Redirect", "meshes", "auxbones");
            Log.Information($"Redirect auxbones path: {_redirectAuxbonesPath}");
            _actorsPath = Path.Combine(dataDir, "meshes", "actors");
            Log.Information($"Actors path: {_actorsPath}");
            _auxbonesPath = Path.Combine(dataDir, "meshes", "auxbones");
            Log.Information($"Auxbones path: {_auxbonesPath}");
            _soundPath = Path.Combine(dataDir, "Combined Behavior Updater", "BehaviorUpdated.wav");
            Log.Information($"Sound path: {_soundPath}");
        }

        private static void CleanBefore()
        {
            if (Directory.Exists(_fnisRedirectPath))
            {
                Directory.Delete(_fnisRedirectPath, true);
                Log.Information($"Deleted FNIS redirect directory: {_fnisRedirectPath}");
            }

            Directory.CreateDirectory(_fnisRedirectPath);
            Log.Information($"Created FNIS redirect directory: {_fnisRedirectPath}");
        }

        private static void Fnis()
        {
            var fnisDir = Path.GetDirectoryName(_fnisPath);
            Directory.SetCurrentDirectory(fnisDir);
            
            Log.Information("Opening FNIS...");
            var startInfo = new ProcessStartInfo();
            startInfo.FileName = _fnisPath;
            startInfo.Arguments = $"RedirectFiles=\"{_fnisRedirectPath}\"";
            startInfo.WindowStyle = ProcessWindowStyle.Minimized;
            var process = Process.Start(startInfo);
            var app = Application.Attach(process.Id);
            Log.Information("Opened FNIS");

            using (var automation = new UIA2Automation())
            {
                
                var mainWindow = app.GetMainWindow(automation);
                Log.Information(mainWindow.ToString());
                var uninstallCreatureButton = mainWindow.FindFirstDescendant(cf => cf.ByName("De-Install Creatures")).AsButton();
                Log.Information(uninstallCreatureButton.ToString());
                var updateButton = mainWindow.FindFirstDescendant(cf => cf.ByName("Update FNIS Behavior")).AsButton();
                Log.Information(updateButton.ToString());
                var logText = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("TextBox1")).AsTextBox();
                var closeButton = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("Close")).AsButton();
                Log.Information(closeButton.ToString());

                Log.Information("Uninstalling Creatures...");
                uninstallCreatureButton.Invoke();
                var dialogWindow = mainWindow.FindFirstDescendant(cf => cf.ByName("GenerateFNISforUsers")).AsWindow();
                Log.Information(dialogWindow.ToString());
                var yesButton = dialogWindow.FindFirstDescendant(cf => cf.ByAutomationId("6")).AsButton();
                Log.Information(yesButton.ToString());
                yesButton.Invoke();
                Log.Information("Uninstalled Creatures");

                Log.Information("Updating FNIS Behavior...");
                updateButton.Invoke();
                while (!updateButton.IsEnabled)
                {
                    Thread.Sleep(100);
                }
                Log.Information("Updated FNIS Behavior");
                Log.Information("FNIS Log:\n\n\n" +
                                new string('=', 150) + "\n" +
                                logText.Text +
                                new string('=', 150) + "\n\n\n");
                
                closeButton.Invoke();
                Log.Information("Closed FNIS");
            }
        }

        private static void Nemesis()
        {
            var nemesisDir = Path.GetDirectoryName(_nemesisPath);
            Directory.SetCurrentDirectory(nemesisDir);
            
            Log.Information("Opening Nemesis...");
            var startInfo = new ProcessStartInfo();
            startInfo.FileName = _nemesisPath;
            startInfo.WindowStyle = ProcessWindowStyle.Minimized;
            var process = Process.Start(startInfo);
            var app = Application.Attach(process.Id);
            Log.Information("Opened Nemesis");
            
            using (var automation = new UIA2Automation())
            {
                var mainWindow = app.GetMainWindow(automation);
                Log.Information(mainWindow.ToString());
                var launchButton = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("NemesisMainGUIClass.buttonLaunch")).AsButton();
                Log.Information(launchButton.ToString());
                var logText = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("NemesisMainGUIClass.textBrowser")).AsTextBox();
                Log.Information(logText.ToString());
                var closeButton = mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("Close")).AsButton();
                Log.Information(closeButton.ToString());

                Log.Information("Updating Nemesis Behavior...");
                launchButton.Invoke();
                while (launchButton.IsEnabled)
                {
                    Thread.Sleep(100);
                }

                while (!launchButton.IsEnabled)
                {
                    Thread.Sleep(100);
                }
                Log.Information("Updated Nemesis Behavior");
                Log.Information("Nemesis Log:\n\n\n" +
                                new string('=', 150) + "\n" +
                                logText.Text + "\n" +
                                new string('=', 150) + "\n\n\n");
                
                closeButton.Invoke();
                Log.Information("Closed Nemesis");
            }
        }

        private static void Adjust()
        {
            if (Directory.Exists(_redirectCharacterPath))
            {
                Directory.Delete(_redirectCharacterPath, true);
                Log.Information($"Deleted redirect character directory: {_redirectCharacterPath}");
            }
            if (Directory.Exists(_redirectActorsPath))
            {
                CopyDirectory(_redirectActorsPath, _actorsPath);
                Log.Information($"Copied redirect actors directory: {_redirectActorsPath} to {_actorsPath}");
            }
            if (Directory.Exists(_redirectAuxbonesPath))
            {
                CopyDirectory(_redirectAuxbonesPath, _auxbonesPath);
                Log.Information($"Copied redirect auxbones directory: {_redirectAuxbonesPath} to {_auxbonesPath}");
            }
        }
        
        private static void CopyDirectory(string sourceDir, string destDir)
        {
            if (!Directory.Exists(destDir))
            {
                Directory.CreateDirectory(destDir);
            }
            foreach (var file in Directory.GetFiles(sourceDir))
            {
                var destFile = Path.Combine(destDir, Path.GetFileName(file));
                File.Copy(file, destFile, true);
            }
            foreach (var dir in Directory.GetDirectories(sourceDir))
            {
                var destSubDir = Path.Combine(destDir, Path.GetFileName(dir));
                CopyDirectory(dir, destSubDir);
            }
        }
        
        private static void CleanAfter()
        {
            if (Directory.Exists(_fnisRedirectPath))
            {
                Directory.Delete(_fnisRedirectPath, true);
                Log.Information($"Deleted FNIS redirect directory: {_fnisRedirectPath}");
            }
        }
    }
}