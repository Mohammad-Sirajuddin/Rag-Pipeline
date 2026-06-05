// Decompiled with JetBrains decompiler
// Type: Inventor.PrintRangeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants enumerating the methods of specifyng the range of sheets to be printed.</summary>
[Guid("9725E785-E41E-472F-B24F-2E1D574F78A0")]
public enum PrintRangeEnum
{
  /// <summary>Print the current Sheet in the Drawing.</summary>
  kPrintCurrentSheet = 14081, // 0x00003701
  /// <summary>Print all Sheets of the Drawing.</summary>
  kPrintAllSheets = 14082, // 0x00003702
  /// <summary>Print the Sheets specified in a range elsewhere.</summary>
  kPrintSheetRange = 14083, // 0x00003703
}
