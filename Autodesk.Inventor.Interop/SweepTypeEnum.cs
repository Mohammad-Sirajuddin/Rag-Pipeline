// Decompiled with JetBrains decompiler
// Type: Inventor.SweepTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum describes the sweep type.</summary>
[Guid("F2AAA202-7B46-45B9-963D-3DAFAB862AF5")]
public enum SweepTypeEnum
{
  /// <summary>Sweep type that indicates the feature is defined with a path.</summary>
  kPathSweepType = 104449, // 0x00019801
  /// <summary>Sweep type that indicates the feature is defined with a path and guide rail.</summary>
  kPathAndGuidRailSweepType = 104450, // 0x00019802
  /// <summary>Sweep type that indicates the feature is defined with a path and guide surface.</summary>
  kPathAndGuidSurfaceSweepType = 104451, // 0x00019803
  /// <summary>Sweep type that indicates the feature is defined with a path and section twist.</summary>
  kPathAndSectionTwistSweepType = 104452, // 0x00019804
}
