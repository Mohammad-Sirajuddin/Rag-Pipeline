// Decompiled with JetBrains decompiler
// Type: Inventor.ManipulatorEventsSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComVisible(false)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComEventInterface(typeof (ManipulatorEventsSink), typeof (ManipulatorEventsSink_EventProvider))]
public interface ManipulatorEventsSink_Event
{
  event ManipulatorEventsSink_OnManipulatorElementSelectionChangeEventHandler OnManipulatorElementSelectionChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnManipulatorElementSelectionChange(
    [In] ManipulatorEventsSink_OnManipulatorElementSelectionChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnManipulatorElementSelectionChange(
    [In] ManipulatorEventsSink_OnManipulatorElementSelectionChangeEventHandler obj0);

  event ManipulatorEventsSink_OnStartDragEventHandler OnStartDrag;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnStartDrag([In] ManipulatorEventsSink_OnStartDragEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnStartDrag([In] ManipulatorEventsSink_OnStartDragEventHandler obj0);

  event ManipulatorEventsSink_OnEndDragEventHandler OnEndDrag;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnEndDrag([In] ManipulatorEventsSink_OnEndDragEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnEndDrag([In] ManipulatorEventsSink_OnEndDragEventHandler obj0);

  event ManipulatorEventsSink_OnDragEventHandler OnDrag;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDrag([In] ManipulatorEventsSink_OnDragEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDrag([In] ManipulatorEventsSink_OnDragEventHandler obj0);
}
