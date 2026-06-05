// Decompiled with JetBrains decompiler
// Type: Inventor.SheetMetalPropertyEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the sheet metal properties that are associated with a model will be extracted from the model.</summary>
[Guid("00C651AB-2BC6-4F70-945D-7110506C3EE9")]
public enum SheetMetalPropertyEnum
{
  /// <summary>Length of the flat pattern.</summary>
  kSheetMetalFlatPatternLength = 78849, // 0x00013401
  /// <summary>Width of the flat pattern.</summary>
  kSheetMetalFlatPatternWidth = 78850, // 0x00013402
  /// <summary>Area extents of the flat pattern (Length x Width).</summary>
  kSheetMetalFlatPatternArea = 78851, // 0x00013403
}
