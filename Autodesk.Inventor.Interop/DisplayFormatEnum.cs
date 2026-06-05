// Decompiled with JetBrains decompiler
// Type: Inventor.DisplayFormatEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of display format.</summary>
[Guid("F39FC069-2277-4431-98D3-6EBE0014EF51")]
public enum DisplayFormatEnum
{
  /// <summary>Fractional not stacked format.</summary>
  kFractionalNotStackedFormat = 78337, // 0x00013201
  /// <summary>Fractional horizontal stacked format.</summary>
  kFractionalHorizontalStackedFormat = 78338, // 0x00013202
  /// <summary>Fractional diagonal stacked format.</summary>
  kFractionalDiagonalStackedFormat = 78339, // 0x00013203
  /// <summary>Decimal format.</summary>
  kDecimalFormat = 78340, // 0x00013204
  /// <summary>Decimal degree format.</summary>
  kDecimalDegreeFormat = 78341, // 0x00013205
  /// <summary>Deg Min Sec degree format.</summary>
  kDegMinSecDegreeFormat = 78342, // 0x00013206
}
