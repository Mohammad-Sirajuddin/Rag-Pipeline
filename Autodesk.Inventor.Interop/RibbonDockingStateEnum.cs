// Decompiled with JetBrains decompiler
// Type: Inventor.RibbonDockingStateEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Ribbon Docking State Enum.</summary>
[Guid("DDCFA4A5-799E-4663-A498-CAA53AB2D490")]
public enum RibbonDockingStateEnum
{
  /// <summary>Ribbon floating.</summary>
  kFloating = 85761, // 0x00014F01
  /// <summary>Ribbon docking to top.</summary>
  kDockToTop = 85762, // 0x00014F02
  /// <summary>Ribbon docking to left.</summary>
  kDockToLeft = 85763, // 0x00014F03
  /// <summary>Ribbon docking to right.</summary>
  kDockToRight = 85764, // 0x00014F04
}
