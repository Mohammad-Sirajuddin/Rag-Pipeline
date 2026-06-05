// Decompiled with JetBrains decompiler
// Type: Inventor.PrintColorModeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants denoting the color mode being used.</summary>
[Guid("534AEA7B-3536-4CE4-AA57-34D3B8D354F4")]
public enum PrintColorModeEnum
{
  /// <summary>Print using color.</summary>
  kPrintColorPalette = 13313, // 0x00003401
  /// <summary>Print using a gray scale.</summary>
  kPrintGrayScale = 13314, // 0x00003402
  /// <summary>Default setting for color mode.</summary>
  kPrintDefaultColorMode = 13315, // 0x00003403
}
