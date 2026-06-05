// Decompiled with JetBrains decompiler
// Type: Inventor.SweepDefinitionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of the sweep definition.</summary>
[Guid("A2E87BA1-D3C8-4BDA-A925-5A6A12A6D56D")]
public enum SweepDefinitionTypeEnum
{
  /// <summary>Sweep defined by path and profile orientation.</summary>
  kPathSweepDef = 59137, // 0x0000E701
  /// <summary>Sweep defined by a path and a guide rail.</summary>
  kPathAndGuideRailSweepDef = 59138, // 0x0000E702
  /// <summary>Sweep defined by a path and a guide surface.</summary>
  kPathAndGuideSurfaceSweepDef = 59139, // 0x0000E703
  /// <summary>Sweep defined by a path and section twists.</summary>
  kPathAndSectionTwistsSweepDef = 59140, // 0x0000E704
}
