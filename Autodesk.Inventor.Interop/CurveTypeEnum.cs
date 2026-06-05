// Decompiled with JetBrains decompiler
// Type: Inventor.CurveTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Curve type enum.</summary>
[Guid("5DF86044-6B16-11D3-B794-0060B0F159EF")]
public enum CurveTypeEnum
{
  /// <summary>Curve unknown type.</summary>
  kUnknownCurve = 5121, // 0x00001401
  /// <summary>Curve line type.</summary>
  kLineCurve = 5122, // 0x00001402
  /// <summary>Curve line segment type.</summary>
  kLineSegmentCurve = 5123, // 0x00001403
  /// <summary>Curve circle type.</summary>
  kCircleCurve = 5124, // 0x00001404
  /// <summary>Curve circular arc type.</summary>
  kCircularArcCurve = 5125, // 0x00001405
  /// <summary>Curve ellipse full type.</summary>
  kEllipseFullCurve = 5126, // 0x00001406
  /// <summary>Curve elliptical arc type.</summary>
  kEllipticalArcCurve = 5127, // 0x00001407
  /// <summary>Curve bspline type.</summary>
  kBSplineCurve = 5128, // 0x00001408
  /// <summary>Curve polyline type.</summary>
  kPolylineCurve = 5129, // 0x00001409
}
