// Decompiled with JetBrains decompiler
// Type: Inventor.LevelOfDetailEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the level of detail representation.</summary>
[Guid("4F3F1B37-4207-4890-A873-95F0616EB85D")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public enum LevelOfDetailEnum
{
  /// <summary>The master or default level of detail.</summary>
  kMasterLevelOfDetail = 56065, // 0x0000DB01
  /// <summary>All components suppressed level of detail.</summary>
  kAllComponentsSuppressedLevelOfDetail = 56066, // 0x0000DB02
  /// <summary>All parts suppressed level of detail.</summary>
  kAllPartsSuppressedLevelOfDetail = 56067, // 0x0000DB03
  /// <summary>All content components suppressed level of detail.</summary>
  kAllContentSuppressedLevelOfDetail = 56068, // 0x0000DB04
  /// <summary>A temporary editing sandbox level of detail.</summary>
  kSandboxLevelOfDetail = 56069, // 0x0000DB05
  /// <summary>A temporary transit level of detail.</summary>
  kTransientLevelOfDetail = 56070, // 0x0000DB06
  /// <summary>A component substitute level of detail.</summary>
  kSubstituteLevelOfDetail = 56071, // 0x0000DB07
  /// <summary>A user defined explicit named custom level of detail.</summary>
  kCustomLevelOfDetail = 56072, // 0x0000DB08
  /// <summary>Last Active level of detail.</summary>
  kLastActiveLevelOfDetail = 56073, // 0x0000DB09
}
