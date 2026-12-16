using JetBrains.Build;
using JetBrains.ForTea.RiderPlugin.BuildScript;
using JetBrains.Rider.Backend.BuildScript;
using JetBrains.Rider.Backend.Install;

namespace JetBrains.ForTea.RiderPlugin.Install
{
  public static class AdvertiseRiderBundledPlugin
  {
    [BuildStep]
    public static RiderBundledProductArtifact[] ShipForTeaWithRider()
    {
      return
      [
        RiderBundledProductArtifact.CreateCompiledIntoBackendHost(
          ForTeaInRiderProduct.ProductTechnicalName,
          ForTeaInRiderProduct.ThisSubplatformName),
        // The executables that are generated from the templates load these assemblies, the backend does not
        new RiderBundledProductArtifact(
          ForTeaInRiderProduct.TextTemplatingTechnicalName,
          ForTeaInRiderProduct.TextTemplatingSubplatformName,
          RiderLocations.DotFilesFolder)
      ];
    }
  }
}