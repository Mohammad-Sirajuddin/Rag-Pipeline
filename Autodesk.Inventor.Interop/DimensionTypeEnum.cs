// Decompiled with JetBrains decompiler
// Type: Inventor.DimensionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating inferred cursor positions.</summary>
[Guid("6E592AB4-F710-4F8F-BD5C-4DC475FC78A0")]
public enum DimensionTypeEnum
{
  /// <summary>Dimension type is a aligned.</summary>
  kAlignedDimensionType = 60161, // 0x0000EB01
  /// <summary>Dimension type is horizontal.</summary>
  kHorizontalDimensionType = 60162, // 0x0000EB02
  /// <summary>Dimension type is vertical.</summary>
  kVerticalDimensionType = 60163, // 0x0000EB03
  /// <summary>Dimension type is arc length.</summary>
  kArcLengthDimensionType = 60164, // 0x0000EB04
  /// <summary>Dimension type is symmetric.</summary>
  kSymmetricDimensionType = 60165, // 0x0000EB05
  /// <summary>Dimension type is diametric.</summary>
  kDiametricDimensionType = 60166, // 0x0000EB06
  /// <summary>Dimension type is linear foreshortened.</summary>
  kLinearForeshortenedDimensionType = 60167, // 0x0000EB07
  /// <summary>Dimension type is arc length foreshortened.</summary>
  kArcLengthForeshortenedDimensionType = 60168, // 0x0000EB08
  /// <summary>Dimension type is angular.</summary>
  kAngularDimensionType = 60169, // 0x0000EB09
  /// <summary>Dimension type is angular foreshortened.</summary>
  kAngularForeshortenedDimensionType = 60170, // 0x0000EB0A
  /// <summary>Dimension type is parallel diametric.</summary>
  kParallelDiametricDimensionType = 60171, // 0x0000EB0B
  /// <summary>Dimension type is aligned to curve.</summary>
  kAlignedToCurveDimensionType = 60172, // 0x0000EB0C
  /// <summary>Dimension type is normal to curve.</summary>
  kNormalToCurveDimensionType = 60173, // 0x0000EB0D
}
