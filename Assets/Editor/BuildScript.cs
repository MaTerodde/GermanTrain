using UnityEditor;
using UnityEditor.Build.Reporting;
using System.Linq;

public class BuildScript
{
    public static void BuildWindows()
    {
        var result = BuildPipeline.BuildPlayer(
            EditorBuildSettings.scenes.Select(s => s.path).ToArray(),
            "build/windows/weichengame.exe",
            BuildTarget.StandaloneWindows64,
            BuildOptions.None
        ).summary.result;

        if (result != BuildResult.Succeeded)
            throw new System.Exception("Build failed");
    }
}
