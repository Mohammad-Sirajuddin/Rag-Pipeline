// Decompiled with JetBrains decompiler
// Type: Inventor.UserInputEventsSink_Event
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
[ComEventInterface(typeof (UserInputEventsSink), typeof (UserInputEventsSink_EventProvider))]
public interface UserInputEventsSink_Event
{
  event UserInputEventsSink_OnStartCommandEventHandler OnStartCommand;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnStartCommand(
    [In] UserInputEventsSink_OnStartCommandEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnStartCommand(
    [In] UserInputEventsSink_OnStartCommandEventHandler obj0);

  event UserInputEventsSink_OnActivateCommandEventHandler OnActivateCommand;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnActivateCommand(
    [In] UserInputEventsSink_OnActivateCommandEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnActivateCommand(
    [In] UserInputEventsSink_OnActivateCommandEventHandler obj0);

  event UserInputEventsSink_OnTerminateCommandEventHandler OnTerminateCommand;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnTerminateCommand(
    [In] UserInputEventsSink_OnTerminateCommandEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnTerminateCommand(
    [In] UserInputEventsSink_OnTerminateCommandEventHandler obj0);

  event UserInputEventsSink_OnStopCommandEventHandler OnStopCommand;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnStopCommand([In] UserInputEventsSink_OnStopCommandEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnStopCommand([In] UserInputEventsSink_OnStopCommandEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnContextMenuOld(
    [In] UserInputEventsSink_OnContextMenuOldEventHandler obj0);

  event UserInputEventsSink_OnContextMenuOldEventHandler OnContextMenuOld;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnContextMenuOld(
    [In] UserInputEventsSink_OnContextMenuOldEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDrag([In] UserInputEventsSink_OnDragEventHandler obj0);

  event UserInputEventsSink_OnDragEventHandler OnDrag;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDrag([In] UserInputEventsSink_OnDragEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnContextMenu([In] UserInputEventsSink_OnContextMenuEventHandler obj0);

  event UserInputEventsSink_OnContextMenuEventHandler OnContextMenu;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnContextMenu([In] UserInputEventsSink_OnContextMenuEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDoubleClick([In] UserInputEventsSink_OnDoubleClickEventHandler obj0);

  event UserInputEventsSink_OnDoubleClickEventHandler OnDoubleClick;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDoubleClick([In] UserInputEventsSink_OnDoubleClickEventHandler obj0);

  event UserInputEventsSink_OnDeleteKeyUpEventHandler OnDeleteKeyUp;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDeleteKeyUp([In] UserInputEventsSink_OnDeleteKeyUpEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDeleteKeyUp([In] UserInputEventsSink_OnDeleteKeyUpEventHandler obj0);

  event UserInputEventsSink_OnPreSelectEventHandler OnPreSelect;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnPreSelect([In] UserInputEventsSink_OnPreSelectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnPreSelect([In] UserInputEventsSink_OnPreSelectEventHandler obj0);

  event UserInputEventsSink_OnStopPreSelectEventHandler OnStopPreSelect;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnStopPreSelect(
    [In] UserInputEventsSink_OnStopPreSelectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnStopPreSelect(
    [In] UserInputEventsSink_OnStopPreSelectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnSelect([In] UserInputEventsSink_OnSelectEventHandler obj0);

  event UserInputEventsSink_OnSelectEventHandler OnSelect;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnSelect([In] UserInputEventsSink_OnSelectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnUnSelect([In] UserInputEventsSink_OnUnSelectEventHandler obj0);

  event UserInputEventsSink_OnUnSelectEventHandler OnUnSelect;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnUnSelect([In] UserInputEventsSink_OnUnSelectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnRadialMarkingMenu(
    [In] UserInputEventsSink_OnRadialMarkingMenuEventHandler obj0);

  event UserInputEventsSink_OnRadialMarkingMenuEventHandler OnRadialMarkingMenu;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnRadialMarkingMenu(
    [In] UserInputEventsSink_OnRadialMarkingMenuEventHandler obj0);

  event UserInputEventsSink_OnLinearMarkingMenuEventHandler OnLinearMarkingMenu;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnLinearMarkingMenu(
    [In] UserInputEventsSink_OnLinearMarkingMenuEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnLinearMarkingMenu(
    [In] UserInputEventsSink_OnLinearMarkingMenuEventHandler obj0);

  event UserInputEventsSink_OnContextualMiniToolbarEventHandler OnContextualMiniToolbar;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnContextualMiniToolbar(
    [In] UserInputEventsSink_OnContextualMiniToolbarEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnContextualMiniToolbar(
    [In] UserInputEventsSink_OnContextualMiniToolbarEventHandler obj0);

  event UserInputEventsSink_OnMarkTutorialCommandEventHandler OnMarkTutorialCommand;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnMarkTutorialCommand(
    [In] UserInputEventsSink_OnMarkTutorialCommandEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnMarkTutorialCommand(
    [In] UserInputEventsSink_OnMarkTutorialCommandEventHandler obj0);
}
