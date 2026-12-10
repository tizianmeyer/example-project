using System.Reflection;

namespace HelloWorld.Web;

/// <summary>Reads the version that the pipeline stamped into the assembly (-p:Version=...).</summary>
public static class AppVersion
{
    public static string Current { get; } =
        typeof(AppVersion).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion
        ?? "unknown";
}
