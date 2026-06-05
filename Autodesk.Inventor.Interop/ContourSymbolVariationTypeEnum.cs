// Decompiled with JetBrains decompiler
// Type: Inventor.ContourSymbolVariationTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Drawing weld symbol contour symbol variation type enum.</summary>
[Guid("EE51F99D-3D5C-4B53-9CA7-32E0A2240ACF")]
public enum ContourSymbolVariationTypeEnum
{
  /// <summary>Flat/flush contour (ANSI/JIS).</summary>
  kFlatFlushContourANSIJIS = 123905, // 0x0001E401
  /// <summary>Flat/flush contour (ISO/BSI/DIN/GB).</summary>
  kFlatFlushContourISOBSIDINGB = 123906, // 0x0001E402
  /// <summary>Convex contour (ANSI/JIS).</summary>
  kConvexContourANSIJIS = 123907, // 0x0001E403
  /// <summary>Convex contour (ISO/BSI/DIN/GB).</summary>
  kConvexContourISOBSIDINGB = 123908, // 0x0001E404
  /// <summary>Concave contour (ANSI/JIS).</summary>
  kConcaveContourANSIJIS = 123909, // 0x0001E405
  /// <summary>Concave contour (ISO/BSI/DIN/GB).</summary>
  kConcaveContourISOBSIDINGB = 123910, // 0x0001E406
}
