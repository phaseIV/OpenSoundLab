using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Command line: Unity -batchmode -quit -projectPath . -buildTarget Android -executeMethod Editor_QuestBuild.BuildApk
public static class Editor_QuestBuild
{
    const string ApkPath = "Builds/OpenSoundLab.apk";
    const string NativePlugin = "Assets/OSLNative/arm64/Release/libOSLNative.so";

    [MenuItem("Build/Build Quest APK")]
    public static void BuildApk()
    {
        if (!File.Exists(NativePlugin))
            throw new BuildFailedException("Missing " + NativePlugin + ", build OSLNative first.");

        ApplyIcons();
        Directory.CreateDirectory("Builds");
        EditorUserBuildSettings.buildAppBundle = false;

        // The store build splits its data into an .obb; sideloading needs everything in the APK.
        bool split = PlayerSettings.Android.splitApplicationBinary;
        PlayerSettings.Android.splitApplicationBinary = false;
        BuildReport report;
        try
        {
            report = Build();
        }
        finally
        {
            PlayerSettings.Android.splitApplicationBinary = split;
        }

        if (report.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException("Quest build " + report.summary.result + ", errors: " + report.summary.totalErrors);

        Debug.Log("OpenSoundLab: built " + ApkPath + " in " + report.summary.totalTime);
    }

    static void ApplyIcons()
    {
        const string dir = "Assets/Textures/AppIcon/";
        Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>(dir + "icon.png");
        Texture2D background = AssetDatabase.LoadAssetAtPath<Texture2D>(dir + "icon_background.png");
        Texture2D foreground = AssetDatabase.LoadAssetAtPath<Texture2D>(dir + "icon_foreground.png");
        if (icon == null || background == null || foreground == null)
            throw new BuildFailedException("Missing app icon textures in " + dir);

        foreach (PlatformIconKind kind in PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.Android))
        {
            PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
            foreach (PlatformIcon i in icons)
            {
                if (i.minLayerCount >= 2) i.SetTextures(background, foreground);
                else i.SetTextures(icon);
            }
            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, icons);
        }
        AssetDatabase.SaveAssets();
    }

    static BuildReport Build()
    {
        return BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
            locationPathName = ApkPath,
            target = BuildTarget.Android,
            options = BuildOptions.CompressWithLz4
        });
    }
}

// Meta XR SDK 81 ships several AARs with the namespace com.oculus.Integration, which the
// Android Gradle plugin used by Unity 6.3 rejects by default.
class Editor_QuestGradleProperties : UnityEditor.Android.IPostGenerateGradleAndroidProject
{
    const string Property = "android.uniquePackageNames";

    public int callbackOrder { get { return 1000; } }

    public void OnPostGenerateGradleAndroidProject(string unityLibraryPath)
    {
        string path = Path.Combine(unityLibraryPath, "..", "gradle.properties");
        string text = File.ReadAllText(path);
        if (!text.Contains(Property))
            File.WriteAllText(path, text.TrimEnd() + "\n" + Property + "=false\n");
    }
}
