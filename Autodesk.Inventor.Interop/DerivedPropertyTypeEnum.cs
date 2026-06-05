// Decompiled with JetBrains decompiler
// Type: Inventor.DerivedPropertyTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the type of derived property specified in formatted text objects.</summary>
[Guid("A907AEDF-A78F-11D5-8DF8-0010B541CAA8")]
public enum DerivedPropertyTypeEnum
{
  /// <summary>Filename of the model.</summary>
  kDerivedModelFilename = 29697, // 0x00007401
  /// <summary>Full path of the model.</summary>
  kDerivedModelFilenameAndPath = 29698, // 0x00007402
  /// <summary>Internal version number of the model.</summary>
  kDerivedModelVersion = 29699, // 0x00007403
  /// <summary>Filename of the drawing.</summary>
  kDerivedDrawingFilename = 29700, // 0x00007404
  /// <summary>Full path of the drawing.</summary>
  kDerivedDrawingFilenameAndPath = 29701, // 0x00007405
  /// <summary>Internal version number of the drawing.</summary>
  kDerivedDrawingVersion = 29702, // 0x00007406
  /// <summary>The number of sheets in the drawing.</summary>
  kDerivedNumberOfSheets = 29703, // 0x00007407
  /// <summary>The number of this sheet.</summary>
  kDerivedSheetNumber = 29704, // 0x00007408
  /// <summary>The size of this sheet.</summary>
  kDerivedSheetSize = 29705, // 0x00007409
  /// <summary>The revision of this sheet.</summary>
  kDerivedSheetRevision = 29706, // 0x0000740A
  /// <summary>Initial view scale.</summary>
  kDerivedInitialViewScale = 29707, // 0x0000740B
  /// <summary>The name of this sheet.</summary>
  kDerivedSheetName = 29708, // 0x0000740C
}
