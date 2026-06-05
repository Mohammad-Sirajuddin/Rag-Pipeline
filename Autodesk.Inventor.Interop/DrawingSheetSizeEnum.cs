// Decompiled with JetBrains decompiler
// Type: Inventor.DrawingSheetSizeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Drawing Sheet Sizes supported by Inventor.</summary>
[Guid("206B59B3-22A6-11D4-B7A8-0060B0F159EF")]
public enum DrawingSheetSizeEnum
{
  /// <summary>Specifies the default setting. The more strongly typed value is the one returned in a query.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kDefaultDrawingSheetSize = 9985, // 0x00002701
  /// <summary>Custom size. Does (may) not fit one of the standard sizes.</summary>
  kCustomDrawingSheetSize = 9986, // 0x00002702
  /// <summary>A size (typically for inch units).</summary>
  kADrawingSheetSize = 9987, // 0x00002703
  /// <summary>B size (typically for inch units).</summary>
  kBDrawingSheetSize = 9988, // 0x00002704
  /// <summary>C size (typically for inch units).</summary>
  kCDrawingSheetSize = 9989, // 0x00002705
  /// <summary>D size (typically for inch units).</summary>
  kDDrawingSheetSize = 9990, // 0x00002706
  /// <summary>E size (typically for inch units).</summary>
  kEDrawingSheetSize = 9991, // 0x00002707
  /// <summary>F size (typically for inch units).</summary>
  kFDrawingSheetSize = 9992, // 0x00002708
  /// <summary>A0 size (typically for metric units).</summary>
  kA0DrawingSheetSize = 9993, // 0x00002709
  /// <summary>A1 size (typically for metric units).</summary>
  kA1DrawingSheetSize = 9994, // 0x0000270A
  /// <summary>A2 size (typically for metric units).</summary>
  kA2DrawingSheetSize = 9995, // 0x0000270B
  /// <summary>A3 size (typically for metric units).</summary>
  kA3DrawingSheetSize = 9996, // 0x0000270C
  /// <summary>A4 size (typically for metric units).</summary>
  kA4DrawingSheetSize = 9997, // 0x0000270D
  /// <summary>9 in x 12 in (typically for architectural drawings). Default page orientation is Portrait.</summary>
  k9x12InDrawingSheetSize = 9998, // 0x0000270E
  /// <summary>12 in x 18 in (typically for architectural drawings).</summary>
  k12x18InDrawingSheetSize = 9999, // 0x0000270F
  /// <summary>18 in x 24 in (typically for architectural drawings).</summary>
  k18x24InDrawingSheetSize = 10000, // 0x00002710
  /// <summary>24 in x 36 in (typically for architectural drawings).</summary>
  k24x36InDrawingSheetSize = 10001, // 0x00002711
  /// <summary>36 in x 48 in (typically for architectural drawings).</summary>
  k36x48InDrawingSheetSize = 10002, // 0x00002712
  /// <summary>30 in x 42 in (typically for architectural drawings).</summary>
  k30x42InDrawingSheetSize = 10003, // 0x00002713
}
