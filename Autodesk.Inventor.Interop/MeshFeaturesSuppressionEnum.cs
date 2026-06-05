// Decompiled with JetBrains decompiler
// Type: Inventor.MeshFeaturesSuppressionEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Defines the suppression types of the mesh features.</summary>
[Guid("F948AB14-E0A0-49A1-884B-30E791ABCD9E")]
public enum MeshFeaturesSuppressionEnum
{
  /// <summary>All mesh features are suppressed.</summary>
  kAllMeshFeaturesSuppressed = 111617, // 0x0001B401
  /// <summary>No mesh features are suppressed.</summary>
  kNoMeshFeaturesSuppressed = 111618, // 0x0001B402
  /// <summary>Some mesh features are suppressed.</summary>
  kSomeMeshFeaturesSuppressed = 111619, // 0x0001B403
}
