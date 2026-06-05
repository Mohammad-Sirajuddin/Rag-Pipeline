// Decompiled with JetBrains decompiler
// Type: Inventor.DerivedComponentOptionEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying inclusion for derived components.</summary>
[Guid("39C2657B-E059-4AE4-8789-FA028951ADCB")]
public enum DerivedComponentOptionEnum
{
  /// <summary>Constants identifying that all occurrences in the assembly will be used and will add material to the solid body.</summary>
  kDerivedIncludeAll = 27137, // 0x00006A01
  /// <summary>Constants identifying that all occurrences in the assembly will be ignored.</summary>
  kDerivedExcludeAll = 27138, // 0x00006A02
  /// <summary>Constants identifying that all occurrences in the assembly will be used and will remove material from the solid body.</summary>
  kDerivedSubtractAll = 27139, // 0x00006A03
  /// <summary>Constants identifying that the suboccurrences define their behavior.</summary>
  kDerivedIndividualDefined = 27140, // 0x00006A04
  /// <summary>Constants identifying that the bounding box of the component will be used for the derivation.</summary>
  kDerivedBoundingBox = 27141, // 0x00006A05
  /// <summary>Constants identifying that the intersection of the component will be used for the derivation.</summary>
  kDerivedIntersect = 27142, // 0x00006A06
}
