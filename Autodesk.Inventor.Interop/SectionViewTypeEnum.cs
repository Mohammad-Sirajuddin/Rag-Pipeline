// Decompiled with JetBrains decompiler
// Type: Inventor.SectionViewTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Defines the types of the section views in part or assembly.</summary>
[Guid("A6AB587F-EF91-4772-87D7-8C222F00C8A7")]
public enum SectionViewTypeEnum
{
  /// <summary>Quarter section view type.</summary>
  kQuarterSectionViewType = 110849, // 0x0001B101
  /// <summary>Half section view type.</summary>
  kHalfSectionViewType = 110850, // 0x0001B102
  /// <summary>Three quarter section view type.</summary>
  kThreeQuarterSectionViewType = 110851, // 0x0001B103
  /// <summary>No section view type.</summary>
  kNoSectionViewType = 110852, // 0x0001B104
}
