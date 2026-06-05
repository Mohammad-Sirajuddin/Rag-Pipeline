// Decompiled with JetBrains decompiler
// Type: Inventor.DimensionStyleFormatEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum specifying the dimension style format.</summary>
[Guid("F74317AD-77BC-4CE9-AF31-ACF89C8E0039")]
public enum DimensionStyleFormatEnum
{
  /// <summary>Adjancent Dimension style format.</summary>
  kAdjacentFormat = 41985, // 0x0000A401
  /// <summary>Adjacent with brackets for Primary dimension style format.</summary>
  kAdjacentWithBracketsForPrimaryFormat = 41986, // 0x0000A402
  /// <summary>Adjacent with brackets for Alternate dimension style format.</summary>
  kAdjacentWithBracketsForAlternateFormat = 41987, // 0x0000A403
  /// <summary>Below dimension style format.</summary>
  kBelowFormat = 41988, // 0x0000A404
  /// <summary>Below with brackets for Primary dimension style format.</summary>
  kBelowWithBracketsForPrimaryFormat = 41989, // 0x0000A405
  /// <summary>Below with brackets for Alternate dimension style format.</summary>
  kBelowWithBracketsForAlternateFormat = 41990, // 0x0000A406
  /// <summary>No Alternate Units.</summary>
  kNoAlternateUnits = 41991, // 0x0000A407
}
