// Decompiled with JetBrains decompiler
// Type: Inventor.LayDirectionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Bit field describing the various direction.</summary>
[Guid("E10A058E-0B40-40FB-8019-6565A272CF38")]
public enum LayDirectionTypeEnum
{
  /// <summary>Parallel to plane projection.</summary>
  kParallelToPlaneOfProjection = 1,
  /// <summary>Perpendicular to plane projection.</summary>
  kPerpendicularToPlaneOfProjection = 2,
  /// <summary>Angular in both directions.</summary>
  kAngularInBothDirections = 4,
  /// <summary>Multiple directional.</summary>
  kMultidirectional = 8,
  /// <summary>Circular relative to center.</summary>
  kCircularRelativeToCenter = 16, // 0x00000010
  /// <summary>Radial relative to center.</summary>
  kRadialRelativeToCenter = 32, // 0x00000020
  /// <summary>Particulate nondirectional.</summary>
  kParticulateNondirectional = 64, // 0x00000040
}
