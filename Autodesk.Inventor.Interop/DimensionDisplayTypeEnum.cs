// Decompiled with JetBrains decompiler
// Type: Inventor.DimensionDisplayTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Dimension Display Styles.</summary>
[Guid("E7F22274-B6DF-4DD9-8ABD-18ECEC9AC3DF")]
public enum DimensionDisplayTypeEnum
{
  /// <summary>Display Value for all dimensions associated with a parameter.</summary>
  kDimensionDisplayAsValue = 34817, // 0x00008801
  /// <summary>Display Name of the parameter to for all dimensions associated with a parameter.</summary>
  kDimensionDisplayAsName = 34818, // 0x00008802
  /// <summary>Display Expression for the dimension associated with a parameter.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kDimensionDisplayAsExpession = 34819, // 0x00008803
  /// <summary>Display Expression for the dimension associated with a parameter.</summary>
  kDimensionDisplayAsExpression = 34819, // 0x00008803
  /// <summary>Display Tolerance to display for the dimension associated with a parameter.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kDimensionDisplayAsToerance = 34820, // 0x00008804
  /// <summary>Display Tolerance to display for the dimension associated with a parameter.</summary>
  kDimensionDisplayAsTolerance = 34820, // 0x00008804
  /// <summary>Display precise value for the dimension associated with a parameter.</summary>
  kDimensionDisplayAsPreciseValue = 34821, // 0x00008805
}
