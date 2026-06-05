// Decompiled with JetBrains decompiler
// Type: Inventor.ComparisonTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants enumerating the comparison type.</summary>
[Guid("6E8DD732-59FE-495D-9DA8-0B9A29F1A43F")]
public enum ComparisonTypeEnum
{
  /// <summary>Equal to comparison.</summary>
  kEqualToComparisonType = 60417, // 0x0000EC01
  /// <summary>Not equal to comparison.</summary>
  kNotEqualToComparisonType = 60418, // 0x0000EC02
  /// <summary>Less than comparison.</summary>
  kLessThanComparisonType = 60419, // 0x0000EC03
  /// <summary>Greater than comparison.</summary>
  kGreaterThanComparisonType = 60420, // 0x0000EC04
  /// <summary>Less than or equal to comparison.</summary>
  kLessThanOrEqualToComparisonType = 60421, // 0x0000EC05
  /// <summary>Greater than or equal to comparison.</summary>
  kGreaterThanOrEqualToComparisonType = 60422, // 0x0000EC06
}
