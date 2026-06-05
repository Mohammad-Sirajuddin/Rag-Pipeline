// Decompiled with JetBrains decompiler
// Type: Inventor.BendPositionEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Defines the constants used to specify the position of a bend.</summary>
[Guid("350063F8-7822-4389-896B-7EA87E9D0FD5")]
public enum BendPositionEnum
{
  /// <summary>Bend position outside base face.</summary>
  kBendPositionOutsideBaseFace = 75009, // 0x00012501
  /// <summary>Bend position adjacent face.</summary>
  kBendPositionAdjacentFace = 75010, // 0x00012502
  /// <summary>Bend position inside base face.</summary>
  kBendPositionInsideBendFace = 75011, // 0x00012503
  /// <summary>Bend position tangent to side face.</summary>
  kBendPositionTangentToSideFace = 75012, // 0x00012504
  /// <summary>Bend position inner edge offset.</summary>
  kBendPositionInnerEdgeOffset = 75013, // 0x00012505
  /// <summary>Bend position outer edge offset.</summary>
  kBendPositionOuterEdgeOffset = 75014, // 0x00012506
  /// <summary>This bend position type is valid when the flange height extent is either a FlangeHeightDistanceExtent or FlangeHeightToExtent, and the Flange Angle is set By Reference.</summary>
  kBendPositionInsideReferencePlane = 75015, // 0x00012507
  /// <summary>This bend position type is valid when the flange height extent is either a FlangeHeightDistanceExtent or FlangeHeightToExtent, and the Flange Angle is set By Reference.</summary>
  kBendPositionOutsideReferencePlane = 75016, // 0x00012508
}
