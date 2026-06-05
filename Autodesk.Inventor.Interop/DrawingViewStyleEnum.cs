// Decompiled with JetBrains decompiler
// Type: Inventor.DrawingViewStyleEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Drawing View Style Type.</summary>
[Guid("F0C26ED1-255D-11D6-8E02-0010B541CAA8")]
public enum DrawingViewStyleEnum
{
  /// <summary>Hidden line style.</summary>
  kHiddenLineDrawingViewStyle = 32257, // 0x00007E01
  /// <summary>Hidden lines removed style.</summary>
  kHiddenLineRemovedDrawingViewStyle = 32258, // 0x00007E02
  /// <summary>Shaded style (with hidden lines removed).</summary>
  kShadedDrawingViewStyle = 32259, // 0x00007E03
  /// <summary>Derive the style from the base drawing view.</summary>
  kFromBaseDrawingViewStyle = 32260, // 0x00007E04
  /// <summary>Shaded style with hidden lines.</summary>
  kShadedHiddenLineDrawingViewStyle = 32261, // 0x00007E05
}
