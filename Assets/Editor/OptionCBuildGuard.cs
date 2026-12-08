using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Compilation;

public sealed class OptionCBuildGuard : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        var options = report.summary.options;
        if ((options & BuildOptions.Development) != 0)
            return;

        if ((options & (BuildOptions.IncludeTestAssemblies | BuildOptions.AllowDebugging)) != 0)
            throw new BuildFailedException("Release players must omit test assemblies and script debugging.");

        var sources = CompilationPipeline.GetAssemblies(AssembliesType.PlayerWithoutTestAssemblies)
            .SelectMany(assembly => assembly.sourceFiles);
        if (sources.Any(IsTestSource))
            throw new BuildFailedException("Release player compilation contains test sources.");

        UnityEngine.Debug.Log("Option C release guard passed. No test sources or script debugging flags.");
    }

    private static bool IsTestSource(string file)
    {
        var path = "/" + file.Replace('\\', '/');
        return path.Contains("/Assets/Tests/", StringComparison.Ordinal) ||
            path.EndsWith("/MockPurchases.cs", StringComparison.Ordinal);
    }
}
