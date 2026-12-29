using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
#if UNITY_IOS
using UnityEditor.iOS.Xcode;
#endif
using UnityEngine;

namespace PaperCityPanic.EditorTools
{
    // Paper City Panic > Build for iPhone: makes an Xcode project in Builds/iOS and shows it in Finder.
    // Open it in Xcode, pick your team under Signing and Capabilities, and press Run with the iPhone connected.
    public static class PhoneBuild
    {
        private const string OutputFolder = "Builds/iOS";
        private const string IconPath = "Assets/Art/UI/app_icon.png";
        private const string ArtFolder = "Assets/Art";
        private const string PhonePlatform = "iPhone";
        private const string ScoresMenu = "Paper City Panic/Online Scores";
        private const string ScoresKey = "PaperCityPanic.OnlineScores";
        private const string Entitlements = "PaperCityPanic.entitlements";
        private const string AppTarget = "Unity-iPhone";
        private const string AppId = "com.derrymeiraldy.papercitypanic";

        [MenuItem("Paper City Panic/Build for iPhone")]
        private static void BuildForPhone()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.iOS, BuildTarget.iOS))
            {
                Debug.LogError("iOS Build Support is missing. In Unity Hub, open Installs, then Manage, Add modules, and pick iOS Build Support.");
                return;
            }

            ApplySettings();
            CompressPictures();
            Directory.CreateDirectory(OutputFolder);
            var options = new BuildPlayerOptions
            {
                scenes = EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes),
                locationPathName = OutputFolder,
                target = BuildTarget.iOS,
                targetGroup = BuildTargetGroup.iOS,
                options = BuildOptions.None
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            // Unity can call a build a success although the Xcode project was never written, so look for the project itself.
            const string project = OutputFolder + "/Unity-iPhone.xcodeproj";
            if (report.summary.result != BuildResult.Succeeded || !Directory.Exists(project))
            {
                Debug.LogError("The iPhone build failed with " + report.summary.totalErrors + " errors. If iOS Build Support was just installed, restart Unity and try again.");
                return;
            }
            if (HasScores) AddGameCenter();
            Debug.Log("The iPhone build is ready after " + report.summary.totalTime + ": " + project);
            EditorUtility.RevealInFinder(project);
        }

        // Puts Game Center in the next builds. Only a paid Apple Developer account can sign such a build, so it starts switched off.
        [MenuItem(ScoresMenu)]
        private static void SwitchScores()
        {
            EditorUserSettings.SetConfigValue(ScoresKey, HasScores ? "" : "on");
        }

        [MenuItem(ScoresMenu, true)]
        private static bool ShowScores()
        {
            Menu.SetChecked(ScoresMenu, HasScores);
            return true;
        }

        private static bool HasScores => EditorUserSettings.GetConfigValue(ScoresKey) == "on";

        private static void AddGameCenter()
        {
#if UNITY_IOS
            var capabilities = new ProjectCapabilityManager(PBXProject.GetPBXProjectPath(OutputFolder), Entitlements, AppTarget);
            capabilities.AddGameCenter();
            capabilities.WriteToFile();
#endif
        }

        private static void ApplySettings()
        {
            NamedBuildTarget phone = NamedBuildTarget.iOS;
            PlayerSettings.SetApplicationIdentifier(phone, AppId);
            PlayerSettings.iOS.appleEnableAutomaticSigning = true;
            KeepTeam();
            PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad;
            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
            AssetDatabase.SaveAssets();
        }

        // Every build writes the Xcode project again. This takes over the team that was picked in Xcode the last time.
        private static void KeepTeam()
        {
            const string path = OutputFolder + "/Unity-iPhone.xcodeproj/project.pbxproj";
            if (!File.Exists(path)) return;
            Match team = Regex.Match(File.ReadAllText(path), "DEVELOPMENT_TEAM = ([A-Z0-9]+);");
            if (team.Success) PlayerSettings.iOS.appleDeveloperTeamID = team.Groups[1].Value;
        }

        // Without this, every picture takes four bytes per pixel in the memory of the phone. ASTC 5x5 needs about a sixth of that.
        // A picture with mipmaps only gets compressed when its sides are powers of two, so the others have no mipmaps.
        private static void CompressPictures()
        {
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { ArtFolder }))
                {
                    var importer = AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid)) as TextureImporter;
                    if (importer == null) continue;
                    TextureImporterPlatformSettings settings = importer.GetPlatformTextureSettings(PhonePlatform);
                    TextureImporterFormat wanted = importer.assetPath == IconPath ? TextureImporterFormat.RGBA32 : TextureImporterFormat.ASTC_5x5;
                    if (settings.overridden && settings.format == wanted && settings.maxTextureSize == importer.maxTextureSize) continue;
                    settings.overridden = true;
                    settings.format = wanted;
                    settings.maxTextureSize = importer.maxTextureSize;
                    importer.SetPlatformTextureSettings(settings);
                    importer.SaveAndReimport();
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }
        }
    }
}
