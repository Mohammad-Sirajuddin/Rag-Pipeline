// Decompiled with JetBrains decompiler
// Type: Inventor.IntentTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the type of value that the GeometryIntent's Intent property will return.</summary>
[Guid("B921829B-6D3D-482E-9BB7-8051E33488DA")]
public enum IntentTypeEnum
{
  /// <summary>Intent is a PointIntentEnum.</summary>
  kPointEnumIntent = 58113, // 0x0000E301
  /// <summary>Intent is a Point2d object.</summary>
  kPoint2dIntent = 58114, // 0x0000E302
  /// <summary>Intent is a double value.</summary>
  kParameterIntent = 58115, // 0x0000E303
  /// <summary>Intent is a DrawingCurve or a SketchEntity.</summary>
  kGeometryIntent = 58116, // 0x0000E304
  /// <summary>The GeometryIntent is not a point and the Intent property will not return a meaningful value.</summary>
  kNoPointIntent = 58117, // 0x0000E305
  /// <summary>Intent is a Point object.</summary>
  kPointIntent = 58118, // 0x0000E306
}
