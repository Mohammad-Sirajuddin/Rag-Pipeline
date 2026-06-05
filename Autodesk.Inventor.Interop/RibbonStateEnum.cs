// Decompiled with JetBrains decompiler
// Type: Inventor.RibbonStateEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Ribbon State Enum.</summary>
[Guid("CABC4640-F059-406E-88A5-0F2CA6E88AE4")]
public enum RibbonStateEnum
{
  /// <summary>Full Ribbon state.</summary>
  kFullRibbon = 83201, // 0x00014501
  /// <summary>Ribbon minimized to tabs state.</summary>
  kMinimizeToTabs = 83202, // 0x00014502
  /// <summary>Ribbon minimized to panel titles state.</summary>
  kMinimizeToPanelTitles = 83203, // 0x00014503
  /// <summary>Ribbon minimized to panel buttons state.</summary>
  kMinimizeToPanelButtons = 83204, // 0x00014504
}
