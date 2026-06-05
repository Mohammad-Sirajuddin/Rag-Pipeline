// Decompiled with JetBrains decompiler
// Type: Inventor.ContourSymbolTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants that define the contour finish types for the weld.</summary>
[Guid("470D7F3C-09A1-494B-9A25-AC3BB3902E7D")]
public enum ContourSymbolTypeEnum
{
  /// <summary>No contour finish.</summary>
  kNoContourSymbolType = 123649, // 0x0001E301
  /// <summary>Flush or flat contour finish.</summary>
  kFlushOrFlatContourSymbolType = 123650, // 0x0001E302
  /// <summary>Convex contour finish.</summary>
  kConvexContourSymbolType = 123651, // 0x0001E303
  /// <summary>Concave contour finish.</summary>
  kConcaveContourSymbolType = 123652, // 0x0001E304
  /// <summary>Toes shall be blended smooth contour finish.</summary>
  kToesShallBeBlendedSmoothContourSymbolType = 123653, // 0x0001E305
  /// <summary>Flush finished contour finish.</summary>
  kFlushFinishedContourSymbolType = 123654, // 0x0001E306
}
