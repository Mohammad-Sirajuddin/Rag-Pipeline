// Decompiled with JetBrains decompiler
// Type: Inventor.DimensionTextOrientationEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the various types of dimension text orientation.</summary>
[Guid("18B3B586-0020-4D2C-890E-3E99D2086C0B")]
public enum DimensionTextOrientationEnum
{
  /// <summary>Parallel dimension text.</summary>
  kParallelDimensionText = 101121, // 0x00018B01
  /// <summary>Inline horizontal dimension text.</summary>
  kInlineHorizontalDimensionText = 101122, // 0x00018B02
  /// <summary>Inline aligned dimension text.</summary>
  kInlineAlignedDimensionText = 101123, // 0x00018B03
  /// <summary>Parallel all above dimension text.</summary>
  kParallelAllAboveDimensionText = 101124, // 0x00018B04
  /// <summary>Parallel first above dimension text.</summary>
  kParallelFirstAboveDimensionText = 101125, // 0x00018B05
  /// <summary>Parallel horizontal dimension text.</summary>
  kParallelHorizontalDimensionText = 101126, // 0x00018B06
}
