// Decompiled with JetBrains decompiler
// Type: Inventor.MouseEventsSink_Event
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
[ComEventInterface(typeof (MouseEventsSink), typeof (MouseEventsSink_EventProvider))]
public interface MouseEventsSink_Event
{
  event MouseEventsSink_OnMouseUpEventHandler OnMouseUp;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnMouseUp([In] MouseEventsSink_OnMouseUpEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnMouseUp([In] MouseEventsSink_OnMouseUpEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnMouseDown([In] MouseEventsSink_OnMouseDownEventHandler obj0);

  event MouseEventsSink_OnMouseDownEventHandler OnMouseDown;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnMouseDown([In] MouseEventsSink_OnMouseDownEventHandler obj0);

  event MouseEventsSink_OnMouseClickEventHandler OnMouseClick;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnMouseClick([In] MouseEventsSink_OnMouseClickEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnMouseClick([In] MouseEventsSink_OnMouseClickEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnMouseDoubleClick(
    [In] MouseEventsSink_OnMouseDoubleClickEventHandler obj0);

  event MouseEventsSink_OnMouseDoubleClickEventHandler OnMouseDoubleClick;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnMouseDoubleClick(
    [In] MouseEventsSink_OnMouseDoubleClickEventHandler obj0);

  event MouseEventsSink_OnMouseMoveEventHandler OnMouseMove;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnMouseMove([In] MouseEventsSink_OnMouseMoveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnMouseMove([In] MouseEventsSink_OnMouseMoveEventHandler obj0);

  event MouseEventsSink_OnMouseLeaveEventHandler OnMouseLeave;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnMouseLeave([In] MouseEventsSink_OnMouseLeaveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnMouseLeave([In] MouseEventsSink_OnMouseLeaveEventHandler obj0);
}
