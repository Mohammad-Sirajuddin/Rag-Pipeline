// Decompiled with JetBrains decompiler
// Type: Inventor.MiniToolbarSink_Event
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
[ComEventInterface(typeof (MiniToolbarSink), typeof (MiniToolbarSink_EventProvider))]
public interface MiniToolbarSink_Event
{
  event MiniToolbarSink_OnApplyEventHandler OnApply;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnApply([In] MiniToolbarSink_OnApplyEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnApply([In] MiniToolbarSink_OnApplyEventHandler obj0);

  event MiniToolbarSink_OnCancelEventHandler OnCancel;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnCancel([In] MiniToolbarSink_OnCancelEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnCancel([In] MiniToolbarSink_OnCancelEventHandler obj0);

  event MiniToolbarSink_OnOKEventHandler OnOK;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnOK([In] MiniToolbarSink_OnOKEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnOK([In] MiniToolbarSink_OnOKEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnStartMove([In] MiniToolbarSink_OnStartMoveEventHandler obj0);

  event MiniToolbarSink_OnStartMoveEventHandler OnStartMove;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnStartMove([In] MiniToolbarSink_OnStartMoveEventHandler obj0);

  event MiniToolbarSink_OnMoveEventHandler OnMove;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnMove([In] MiniToolbarSink_OnMoveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnMove([In] MiniToolbarSink_OnMoveEventHandler obj0);

  event MiniToolbarSink_OnEndMoveEventHandler OnEndMove;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnEndMove([In] MiniToolbarSink_OnEndMoveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnEndMove([In] MiniToolbarSink_OnEndMoveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnHide([In] MiniToolbarSink_OnHideEventHandler obj0);

  event MiniToolbarSink_OnHideEventHandler OnHide;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnHide([In] MiniToolbarSink_OnHideEventHandler obj0);

  event MiniToolbarSink_OnShowEventHandler OnShow;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnShow([In] MiniToolbarSink_OnShowEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnShow([In] MiniToolbarSink_OnShowEventHandler obj0);
}
