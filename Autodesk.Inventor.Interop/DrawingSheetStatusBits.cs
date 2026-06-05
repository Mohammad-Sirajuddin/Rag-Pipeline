// Decompiled with JetBrains decompiler
// Type: Inventor.DrawingSheetStatusBits
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Bits indicating out-of-date status of Drawing Sheet.</summary>
[Guid("93822436-662D-44EC-ACFB-2D7D0729E9D7")]
public enum DrawingSheetStatusBits
{
  /// <summary>Check for equality with this enum to see if Sheet is fully up-to-date.</summary>
  kUpToDateDrawingSheet = 0,
  /// <summary>Geometric content of a Part on the sheet has changed. And the Sheet rendition is out-of-date.</summary>
  kGeomOutOfDateDrawingSheet = 1,
  /// <summary>Assembly on the Sheet has undergone positional changes. And the Sheet rendition is out-of-date.</summary>
  kAssyPositionOutOfDateDrawingSheet = 2,
  /// <summary>Assembly on the Sheet has undergone some composition changes. And the Sheet rendition is out-of-date.</summary>
  kAssyCompositionOutOfDateDrawingSheet = 4,
  /// <summary>Drafting Standard of the Sheet has changed. And the Sheet rendition is out-of-date.</summary>
  kStandardOutOfDateDrawingSheet = 8,
  /// <summary>Resource Templates used on the Sheet have changed. And the Sheet rendition is out-of-date.</summary>
  kResourceTemplateOutOfDateDrawingSheet = 16, // 0x00000010
  /// <summary>Parameterized Text used on the Sheet has changed. And the Sheet rendition is out-of-date.</summary>
  kParameterizedTextOutOfDateDrawingSheet = 32, // 0x00000020
  /// <summary>Up-to-date status of the rendition of this Sheet could not be fully determined.</summary>
  kUnknownOutOfDateDrawingSheet = 64, // 0x00000040
  /// <summary>Rendition of this Sheet is not available.</summary>
  kNoDataDrawingSheet = 128, // 0x00000080
  /// <summary>Hidden-line display in one or more views is in progress. Sheet may print with incomplete graphical representation.</summary>
  kProcessingPreciseDisplayDrawingSheet = 256, // 0x00000100
}
