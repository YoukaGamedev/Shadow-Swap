using UnityEditor;
using UnityEngine;
using System.IO;
using System.Linq;

namespace ShadowSwap.EditorTools
{
    public static class BuildScript
    {
        private const string BuildFolder = "Builds";

        [MenuItem("Shadow Swap/Build/Windows (Development)", priority = 0)]
        public static void BuildWindowsDevelopment()
        {
            Build(BuildTarget.StandaloneWindows64, "Windows_Dev", BuildOptions.Development | BuildOptions.AllowDebugging);
        }

        [MenuItem("Shadow Swap/Build/Windows (Release)", priority = 1)]
        public static void BuildWindowsRelease()
        {
            Build(BuildTarget.StandaloneWindows64, "Windows_Release", BuildOptions.None);
        }

        [MenuItem("Shadow Swap/Build/Windows And Run", priority = 2)]
        public static void BuildWindowsAndRun()
        {
            Build(BuildTarget.StandaloneWindows64, "Windows_Run", BuildOptions.AutoRunPlayer);
        }

        [MenuItem("Shadow Swap/Build/Linux (Release)", priority = 20)]
        public static void BuildLinuxRelease()
        {
            Build(BuildTarget.StandaloneLinux64, "Linux_Release", BuildOptions.None);
        }

        [MenuItem("Shadow Swap/Build/macOS (Release)", priority = 21)]
        public static void BuildMacRelease()
        {
            Build(BuildTarget.StandaloneOSX, "Mac_Release", BuildOptions.None);
        }

        [MenuItem("Shadow Swap/Build/Open Build Folder", priority = 40)]
        public static void OpenBuildFolder()
        {
            string path = Path.Combine(Directory.GetParent(Application.dataPath).FullName, BuildFolder);
            Directory.CreateDirectory(path);
            EditorUtility.RevealInFinder(path);
        }

        private static void Build(BuildTarget target, string subFolder, BuildOptions options)
        {
            string[] scenes = EditorBuildSettings.scenes
                .Where(s => s.enabled)
                .Select(s => s.path)
                .ToArray();

            if (scenes.Length == 0)
            {
                EditorUtility.DisplayDialog("Shadow Swap Build", "Tidak ada scene di Build Settings. Tambahkan scene terlebih dahulu.", "OK");
                return;
            }

            string root = Directory.GetParent(Application.dataPath).FullName;
            string outputFolder = Path.Combine(root, BuildFolder, subFolder);
            Directory.CreateDirectory(outputFolder);

            string exeName = "ShadowSwap";
            if (target == BuildTarget.StandaloneWindows64)
                exeName += ".exe";
            else if (target == BuildTarget.StandaloneLinux64)
                exeName += ".x86_64";

            string locationPath = target == BuildTarget.StandaloneOSX
                ? Path.Combine(outputFolder, "ShadowSwap.app")
                : Path.Combine(outputFolder, exeName);

            BuildPlayerOptions buildOptions = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = locationPath,
                target = target,
                options = options
            };

            BuildReport(BuildPipeline.BuildPlayer(buildOptions));
        }

        private static void BuildReport(UnityEditor.Build.Reporting.BuildReport report)
        {
            var summary = report.summary;

            if (summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                Debug.Log($"Shadow Swap build selesai: {summary.totalSize} bytes, output di {summary.outputPath}");
                EditorUtility.RevealInFinder(summary.outputPath);
            }
            else
            {
                Debug.LogError($"Shadow Swap build gagal: {summary.result}");
            }
        }
    }
}
