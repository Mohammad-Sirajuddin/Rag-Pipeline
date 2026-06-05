// Decompiled with JetBrains decompiler
// Type: Inventor.PrintScaleModeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants enumerating the methods of specifying teh scale of the print.</summary>
[Guid("3304F696-8B80-4B75-A85F-B12D3958E520")]
public enum PrintScaleModeEnum
{
  /// <summary>Print using full scale of the Drawing.</summary>
  kPrintFullScale = 13825, // 0x00003601
  /// <summary>Print using a best-fit scale for the Drawing.</summary>
  kPrintBestFitScale = 13826, // 0x00003602
  /// <summary>Print usign the custom scale specified elsewhere.</summary>
  kPrintCustomScale = 13827, // 0x00003603
  /// <summary>Print the contents of the window as-is.</summary>
  kPrintCurrentWindow = 13828, // 0x00003604
}
