// Decompiled with JetBrains decompiler
// Type: Inventor.UserInputEventsClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[Guid("9235396D-0350-11D3-B787-0060B0F159EF")]
[ComSourceInterfaces("Inventor.UserInputEventsSink\0Inventor.IRxUserInputEvents\0\0")]
[DefaultMember("Type")]
[ClassInterface(ClassInterfaceType.None)]
[ComImport]
public class UserInputEventsClass : 
  UserInputEventsObject,
  UserInputEvents,
  UserInputEventsSink_Event,
  IRxUserInputEvents_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern UserInputEventsClass();

  [DispId(0)]
  public virtual extern ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern CommandManager Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern Application Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  public virtual extern event UserInputEventsSink_OnStartCommandEventHandler OnStartCommand;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnStartCommand(
    [In] UserInputEventsSink_OnStartCommandEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnStartCommand(
    [In] UserInputEventsSink_OnStartCommandEventHandler obj0);

  public virtual extern event UserInputEventsSink_OnActivateCommandEventHandler OnActivateCommand;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnActivateCommand(
    [In] UserInputEventsSink_OnActivateCommandEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnActivateCommand(
    [In] UserInputEventsSink_OnActivateCommandEventHandler obj0);

  public virtual extern event UserInputEventsSink_OnTerminateCommandEventHandler OnTerminateCommand;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnTerminateCommand(
    [In] UserInputEventsSink_OnTerminateCommandEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnTerminateCommand(
    [In] UserInputEventsSink_OnTerminateCommandEventHandler obj0);

  public virtual extern event UserInputEventsSink_OnStopCommandEventHandler OnStopCommand;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnStopCommand([In] UserInputEventsSink_OnStopCommandEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnStopCommand([In] UserInputEventsSink_OnStopCommandEventHandler obj0);

  public virtual extern event UserInputEventsSink_OnContextMenuOldEventHandler OnContextMenuOld;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnContextMenuOld(
    [In] UserInputEventsSink_OnContextMenuOldEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnContextMenuOld(
    [In] UserInputEventsSink_OnContextMenuOldEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnDrag([In] UserInputEventsSink_OnDragEventHandler obj0);

  public virtual extern event UserInputEventsSink_OnDragEventHandler OnDrag;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnDrag([In] UserInputEventsSink_OnDragEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnContextMenu([In] UserInputEventsSink_OnContextMenuEventHandler obj0);

  public virtual extern event UserInputEventsSink_OnContextMenuEventHandler OnContextMenu;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnContextMenu([In] UserInputEventsSink_OnContextMenuEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnDoubleClick([In] UserInputEventsSink_OnDoubleClickEventHandler obj0);

  public virtual extern event UserInputEventsSink_OnDoubleClickEventHandler OnDoubleClick;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnDoubleClick([In] UserInputEventsSink_OnDoubleClickEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnDeleteKeyUp([In] UserInputEventsSink_OnDeleteKeyUpEventHandler obj0);

  public virtual extern event UserInputEventsSink_OnDeleteKeyUpEventHandler OnDeleteKeyUp;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnDeleteKeyUp([In] UserInputEventsSink_OnDeleteKeyUpEventHandler obj0);

  public virtual extern event UserInputEventsSink_OnPreSelectEventHandler OnPreSelect;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnPreSelect([In] UserInputEventsSink_OnPreSelectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnPreSelect([In] UserInputEventsSink_OnPreSelectEventHandler obj0);

  public virtual extern event UserInputEventsSink_OnStopPreSelectEventHandler OnStopPreSelect;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnStopPreSelect(
    [In] UserInputEventsSink_OnStopPreSelectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnStopPreSelect(
    [In] UserInputEventsSink_OnStopPreSelectEventHandler obj0);

  public virtual extern event UserInputEventsSink_OnSelectEventHandler OnSelect;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnSelect([In] UserInputEventsSink_OnSelectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnSelect([In] UserInputEventsSink_OnSelectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnUnSelect([In] UserInputEventsSink_OnUnSelectEventHandler obj0);

  public virtual extern event UserInputEventsSink_OnUnSelectEventHandler OnUnSelect;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnUnSelect([In] UserInputEventsSink_OnUnSelectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnRadialMarkingMenu(
    [In] UserInputEventsSink_OnRadialMarkingMenuEventHandler obj0);

  public virtual extern event UserInputEventsSink_OnRadialMarkingMenuEventHandler OnRadialMarkingMenu;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnRadialMarkingMenu(
    [In] UserInputEventsSink_OnRadialMarkingMenuEventHandler obj0);

  public virtual extern event UserInputEventsSink_OnLinearMarkingMenuEventHandler OnLinearMarkingMenu;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnLinearMarkingMenu(
    [In] UserInputEventsSink_OnLinearMarkingMenuEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnLinearMarkingMenu(
    [In] UserInputEventsSink_OnLinearMarkingMenuEventHandler obj0);

  public virtual extern event UserInputEventsSink_OnContextualMiniToolbarEventHandler OnContextualMiniToolbar;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnContextualMiniToolbar(
    [In] UserInputEventsSink_OnContextualMiniToolbarEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnContextualMiniToolbar(
    [In] UserInputEventsSink_OnContextualMiniToolbarEventHandler obj0);

  public virtual extern event UserInputEventsSink_OnMarkTutorialCommandEventHandler OnMarkTutorialCommand;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnMarkTutorialCommand(
    [In] UserInputEventsSink_OnMarkTutorialCommandEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnMarkTutorialCommand(
    [In] UserInputEventsSink_OnMarkTutorialCommandEventHandler obj0);

  public virtual extern event IRxUserInputEvents_OnStartCommandEventHandler IRxUserInputEvents_Event_OnStartCommand;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxUserInputEvents_Event_add_OnStartCommand(
    [In] IRxUserInputEvents_OnStartCommandEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxUserInputEvents_Event_remove_OnStartCommand(
    [In] IRxUserInputEvents_OnStartCommandEventHandler obj0);

  public virtual extern event IRxUserInputEvents_OnStopCommandEventHandler IRxUserInputEvents_Event_OnStopCommand;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxUserInputEvents_Event_add_OnStopCommand(
    [In] IRxUserInputEvents_OnStopCommandEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxUserInputEvents_Event_remove_OnStopCommand(
    [In] IRxUserInputEvents_OnStopCommandEventHandler obj0);
}
