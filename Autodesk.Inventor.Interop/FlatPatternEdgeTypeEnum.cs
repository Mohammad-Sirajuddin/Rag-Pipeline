// Decompiled with JetBrains decompiler
// Type: Inventor.FlatPatternEdgeTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Edge types for flat pattern edges.</summary>
[Guid("EF1B51A8-5812-427F-B887-2A2651D746D5")]
public enum FlatPatternEdgeTypeEnum
{
  /// <summary>Tangent edges.</summary>
  kTangentFlatPatternEdge = 64001, // 0x0000FA01
  /// <summary>Bend up edges.</summary>
  kBendUpFlatPatternEdge = 64004, // 0x0000FA04
  /// <summary>Bend down edges.</summary>
  kBendDownFlatPatternEdge = 64005, // 0x0000FA05
}
