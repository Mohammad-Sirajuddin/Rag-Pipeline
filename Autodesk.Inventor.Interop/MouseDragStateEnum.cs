// Decompiled with JetBrains decompiler
// Type: Inventor.MouseDragStateEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enumeration of the conditions of the mouse drag.</summary>
[Guid("83E184C1-2BE4-4216-93E4-DA2BB4BC6DF3")]
public enum MouseDragStateEnum
{
  /// <summary>Drag occurring while entering this window.</summary>
  kDragEnter = 15617, // 0x00003D01
  /// <summary>Drag occurring while leaving this window.</summary>
  kDragLeave = 15618, // 0x00003D02
  /// <summary>Drag occurring while within this window.</summary>
  kDragOver = 15619, // 0x00003D03
  /// <summary>Drag occurring in an unknown state.</summary>
  kDragUnknown = 15620, // 0x00003D04
}
