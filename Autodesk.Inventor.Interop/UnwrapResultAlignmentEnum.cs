// Decompiled with JetBrains decompiler
// Type: Inventor.UnwrapResultAlignmentEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Defines the unwrap alignment type.</summary>
[Guid("EB887EE1-15ED-47D8-AB86-B8517B337967")]
public enum UnwrapResultAlignmentEnum
{
  /// <summary>Display Result at selected Origin.</summary>
  kOriginAlignment = 116993, // 0x0001C901
  /// <summary>Display Result in XY PLane.</summary>
  kXYPlaneAlignment = 116994, // 0x0001C902
  /// <summary>Display Result in XZ Plane.</summary>
  kXZPlaneAlignment = 116995, // 0x0001C903
  /// <summary>Display Result in YZ Plane.</summary>
  kYZPlaneAlignment = 116996, // 0x0001C904
}
