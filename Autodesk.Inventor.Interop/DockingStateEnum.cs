// Decompiled with JetBrains decompiler
// Type: Inventor.DockingStateEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Docking State Enum.</summary>
[Guid("3BE5D668-F4FC-4624-922B-B73B056B311D")]
public enum DockingStateEnum
{
  /// <summary>Dock to bottom.</summary>
  kDockBottom = 1,
  /// <summary>Docking to left.</summary>
  kDockLeft = 2,
  /// <summary>Docking to right.</summary>
  kDockRight = 4,
  /// <summary>Docking to top.</summary>
  kDockTop = 8,
  /// <summary>floating.</summary>
  kFloat = 16, // 0x00000010
  /// <summary>Docking to the last know state.</summary>
  kDockLastKnown = 32, // 0x00000020
}
