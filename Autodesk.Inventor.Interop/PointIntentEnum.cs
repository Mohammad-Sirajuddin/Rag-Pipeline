// Decompiled with JetBrains decompiler
// Type: Inventor.PointIntentEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating inferred cursor positions.</summary>
[Guid("3F768436-DD91-42A0-9D38-31BACE1B98AB")]
public enum PointIntentEnum
{
  /// <summary>Intent is at the start of the curve.</summary>
  kStartPointIntent = 57857, // 0x0000E201
  /// <summary>Intent is at the end of the curve.</summary>
  kEndPointIntent = 57858, // 0x0000E202
  /// <summary>Intent is at the midpoint of a line.</summary>
  kMidPointIntent = 57859, // 0x0000E203
  /// <summary>Intent is at the center of a circle, arc (circular and elliptical), or ellipse.</summary>
  kCenterPointIntent = 57860, // 0x0000E204
  /// <summary>Intent is at the left side of the circle, arc, or ellipse.</summary>
  kCircularLeftPointIntent = 57861, // 0x0000E205
  /// <summary>Intent is at the right side of the circle, arc, or ellipse.</summary>
  kCircularRightPointIntent = 57862, // 0x0000E206
  /// <summary>Intent is at the top of the circle, arc, or ellipse.</summary>
  kCircularTopPointIntent = 57863, // 0x0000E207
  /// <summary>Intent is at the bottom of the circle, arc, or ellipse.</summary>
  kCircularBottomPointIntent = 57864, // 0x0000E208
  /// <summary>Intent is at the start of a cone, cylinder central axis.</summary>
  kAxisStartPointIntent = 57865, // 0x0000E209
  /// <summary>Intent is at the midpoint of a cone, cylinder central axis.</summary>
  kAxisMidPointIntent = 57866, // 0x0000E20A
  /// <summary>Intent is at the end of a cone, cylinder central axis.</summary>
  kAxisEndPointIntent = 57867, // 0x0000E20B
  /// <summary>Intent is at the center point of a planar face.</summary>
  kPlanarFaceCenterPointIntent = 57868, // 0x0000E20C
  /// <summary>The top left point of the outer rectangular box of Inventor object, like TextBox, DrawingDimension etc..</summary>
  kTopLeftPointIntent = 57869, // 0x0000E20D
  /// <summary>The top middle point of the outer rectangular box of Inventor object, like TextBox, DrawingDimension etc..</summary>
  kTopMiddlePointIntent = 57870, // 0x0000E20E
  /// <summary>The top right point of the outer rectangular box of Inventor object, like TextBox, DrawingDimension etc..</summary>
  kTopRightPointIntent = 57871, // 0x0000E20F
  /// <summary>The bottom left point of the outer rectangular box of Inventor object, like TextBox, DrawingDimension etc..</summary>
  kBottomLeftPointIntent = 57872, // 0x0000E210
  /// <summary>The bottom middle point of the outer rectangular box of Inventor object, like TextBox, DrawingDimension etc..</summary>
  kBottomMiddlePointIntent = 57873, // 0x0000E211
  /// <summary>The bottom right point of the outer rectangular box of Inventor object, like TextBox, DrawingDimension etc..</summary>
  kBottomRightPointIntent = 57874, // 0x0000E212
  /// <summary>The left middle point of the outer rectangular box of Inventor object, like TextBox, DrawingDimension etc..</summary>
  kLeftMiddlePointIntent = 57875, // 0x0000E213
  /// <summary>The right middle point of the outer rectangular box of Inventor object, like TextBox, DrawingDimension etc..</summary>
  kRightMiddlePointIntent = 57876, // 0x0000E214
}
