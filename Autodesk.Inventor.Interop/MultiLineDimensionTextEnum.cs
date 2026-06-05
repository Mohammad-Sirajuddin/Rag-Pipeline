// Decompiled with JetBrains decompiler
// Type: Inventor.MultiLineDimensionTextEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the various types of multiline dimension text.</summary>
[Guid("311311F4-269B-4F89-A85A-37BD3EAE6336")]
public enum MultiLineDimensionTextEnum
{
  /// <summary>First line centered on landing line.</summary>
  kFirstLineCenteredOnLandingLine = 101633, // 0x00018D01
  /// <summary>All above landing line.</summary>
  kAllAboveLandingLine = 101634, // 0x00018D02
  /// <summary>All above landing line with underline.</summary>
  kAllAboveLandingLineWithUnderline = 101635, // 0x00018D03
  /// <summary>First line above landing line.</summary>
  kFirstLineAboveLandingLine = 101636, // 0x00018D04
  /// <summary>JIS alignment.</summary>
  kJISAlignment = 101637, // 0x00018D05
}
