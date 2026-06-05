// Decompiled with JetBrains decompiler
// Type: Inventor.TriadSegmentEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Triad segment type enum.</summary>
[Guid("91C273D0-858E-47B8-8173-A002BCF1ABE6")]
public enum TriadSegmentEnum
{
  /// <summary>Toggle all segments.</summary>
  kAllSegments = 0,
  /// <summary>Toggle the origin segment.</summary>
  kOriginSegment = 1,
  /// <summary>Toggle X axis translation segment.</summary>
  kXAxisTranslationSegment = 2,
  /// <summary>Toggle Y axis translation segment.</summary>
  kYAxisTranslationSegment = 4,
  /// <summary>Toggle Z axis translation segment.</summary>
  kZAxisTranslationSegment = 8,
  /// <summary>Toggle X axis Rotation segment.</summary>
  kXAxisRotationSegment = 16, // 0x00000010
  /// <summary>Toggle Y axis Rotation segment.</summary>
  kYAxisRotationSegment = 32, // 0x00000020
  /// <summary>Toggle Z axis Rotation segment.</summary>
  kZAxisRotationSegment = 64, // 0x00000040
  /// <summary>Toggle XY plane translation segment.</summary>
  kXYPlaneTranslationSegment = 128, // 0x00000080
  /// <summary>Toggle XZ plane translation segment.</summary>
  kXZPlaneTranslationSegment = 256, // 0x00000100
  /// <summary>Toggle YZ plane translation segment.</summary>
  kYZPlaneTranslationSegment = 512, // 0x00000200
}
