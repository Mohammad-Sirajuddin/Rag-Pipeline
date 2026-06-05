// Decompiled with JetBrains decompiler
// Type: Inventor.DragStateEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enumeration of the conditions of the drag.</summary>
[Guid("D4A488A4-CEC0-49ED-828A-E75D6F671F0A")]
public enum DragStateEnum
{
  /// <summary>Inventor is seeking a handler for dragging the selected objects.</summary>
  kDragStateDragHandlerSelection = 37889, // 0x00009401
  /// <summary>Drag is starting.</summary>
  kDragStateStartDrag = 37890, // 0x00009402
  /// <summary>Drag is occurring right now.</summary>
  kDragStateOnDrag = 37891, // 0x00009403
  /// <summary>Drag is ending.</summary>
  kDragStateEndDrag = 37892, // 0x00009404
  /// <summary>Drag is being suspended.</summary>
  kDragStateSuspendDrag = 37893, // 0x00009405
  /// <summary>Drag is being resumed.</summary>
  kDragStateResumeDrag = 37894, // 0x00009406
  /// <summary>Drag is cancelled.</summary>
  kDragStateCancelDrag = 37895, // 0x00009407
}
