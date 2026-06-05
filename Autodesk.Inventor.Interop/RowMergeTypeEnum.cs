// Decompiled with JetBrains decompiler
// Type: Inventor.RowMergeTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the settings for merging hole table rows.</summary>
[Guid("E915B193-EED5-4786-A18C-7F685EF8C4E6")]
public enum RowMergeTypeEnum
{
  /// <summary>No Row Merge preserves legacy hole table formatting.</summary>
  kNoRowMerge = 77313, // 0x00012E01
  /// <summary>Rollup Row Merge combines all rows of the same hole type into one row in the hole table.</summary>
  kRollupRowMerge = 77314, // 0x00012E02
  /// <summary>Combine Notes Row Merge combines the Description cells for the holes with the same hole note in the hole table.</summary>
  kCombineNotesRowMerge = 77315, // 0x00012E03
}
