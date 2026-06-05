// Decompiled with JetBrains decompiler
// Type: Inventor.PartFeatureExtentEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the type of Boolean operation to be performed during this feature placement.</summary>
[Guid("23D26A81-F778-42D8-AD7C-E4B8E6AB9576")]
public enum PartFeatureExtentEnum
{
  /// <summary>Extent specified by a distance.</summary>
  kDistanceExtent = 20737, // 0x00005101
  /// <summary>Extent specified by an angle.</summary>
  kAngleExtent = 20738, // 0x00005102
  /// <summary>Extent specified as 360-degree angle.</summary>
  kFullSweepExtent = 20739, // 0x00005103
  /// <summary>Extent specified by extending to the next face encountered.</summary>
  kToNextExtent = 20740, // 0x00005104
  /// <summary>Extent specified by a surface to extend to.</summary>
  kToExtent = 20741, // 0x00005105
  /// <summary>Extent specified on both ends by a surface to extend from and to extend to.</summary>
  kFromToExtent = 20742, // 0x00005106
  /// <summary>Extent specified as going through all faces encountered.</summary>
  kThroughAllExtent = 20743, // 0x00005107
  /// <summary>Coil Extent specified by pitch and revolution.</summary>
  kPitchAndRevolutionCoilExtent = 20744, // 0x00005108
  /// <summary>Coil Extent specified by revolution and height.</summary>
  kRevolutionAndHeightCoilExtent = 20745, // 0x00005109
  /// <summary>Coil Extent specified by pitch and height.</summary>
  kPitchAndHeightCoilExtent = 20746, // 0x0000510A
  /// <summary>Coil Extent specified by a spiral.</summary>
  kSpiralCoilExtent = 20747, // 0x0000510B
  /// <summary>Flange distance extent.</summary>
  kFlangeDistanceExtent = 20748, // 0x0000510C
  /// <summary>Flange to extent.</summary>
  kFlangeToExtent = 20749, // 0x0000510D
  /// <summary>Flange legacy distance extent.</summary>
  kFlangeLegacyDistanceExtent = 20750, // 0x0000510E
  /// <summary>Edge width extent.</summary>
  kEdgeWidthExtent = 20751, // 0x0000510F
  /// <summary>Width offset width extent.</summary>
  kWidthOffsetWidthExtent = 20752, // 0x00005110
  /// <summary>Offset width extent.</summary>
  kOffsetWidthExtent = 20753, // 0x00005111
  /// <summary>From to width extent.</summary>
  kFromToWidthExtent = 20754, // 0x00005112
  /// <summary>Centered width extent.</summary>
  kCenteredWidthExtent = 20755, // 0x00005113
  /// <summary>The extent definition for a sheet metal cut feature that cuts across the bends of the part.</summary>
  kCutAcrossBendsExtent = 20756, // 0x00005114
  /// <summary>Distance from face extent.</summary>
  kDistanceFromFaceExtent = 20757, // 0x00005115
}
