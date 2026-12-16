using JetBrains.Application.BuildScript.Compile;
using JetBrains.Application.BuildScript.Solution;
using JetBrains.Build;
using JetBrains.Rider.Backend.BuildScript;
using JetBrains.Util;

namespace JetBrains.ForTea.RiderPlugin.BuildScript
{
  /// <summary>
  ///   Defines a bundled plugin which drives adding the referenced packages as a plugin for Rider.
  /// </summary>
  public class ForTeaInRiderProduct
  {
    public static readonly SubplatformName ThisSubplatformName = new((RelativePath)"Plugins" / "ForTea" / "Backend" / "RiderPlugin" / "ForTea.RiderPlugin");

    public const string PluginId = "org.jetbrains.fortea";

    public const string ProductTechnicalName = "ForTea";

    public static readonly SubplatformName TextTemplatingSubplatformName = new((RelativePath)"Plugins" / "ForTea" / "Backend" / "RiderPlugin" / "JetBrains.TextTemplating");

    public const string TextTemplatingTechnicalName = "ForTeaTextTemplating";

    [BuildStep]
    public static SubplatformComponentForPackagingFast[] ProductMetaDependency(AllAssembliesOnSources allassSrc) =>
      RiderProductComponents.CreateIfOnSources(allassSrc, ThisSubplatformName, TextTemplatingSubplatformName);
  }
}