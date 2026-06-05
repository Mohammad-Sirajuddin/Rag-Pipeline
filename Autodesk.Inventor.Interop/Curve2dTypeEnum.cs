// Decompiled with JetBrains decompiler
// Type: Inventor.Curve2dTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Curve2d type enum.</summary>
[Guid("5DF86045-6B16-11D3-B794-0060B0F159EF")]
public enum Curve2dTypeEnum
{
  /// <summary>Curve2d unknown type.</summary>
  kUnknownCurve2d = 5249, // 0x00001481
  /// <summary>Curve2d line type.</summary>
  kLineCurve2d = 5250, // 0x00001482
  /// <summary>Curve2d line segment type.</summary>
  kLineSegmentCurve2d = 5251, // 0x00001483
  /// <summary>Curve2d circle type.</summary>
  kCircleCurve2d = 5252, // 0x00001484
  /// <summary>Curve2d circular arc type.</summary>
  kCircularArcCurve2d = 5253, // 0x00001485
  /// <summary>Curve2d ellipse full type.</summary>
  kEllipseFullCurve2d = 5254, // 0x00001486
  /// <summary>Curve2d elliptical arc type.</summary>
  kEllipticalArcCurve2d = 5255, // 0x00001487
  /// <summary>Curve2d bspline type.</summary>
  kBSplineCurve2d = 5256, // 0x00001488
  /// <summary>Curve2d polyline type.</summary>
  kPolylineCurve2d = 5257, // 0x00001489
}
