// Decompiled with JetBrains decompiler
// Type: Inventor.UserInterfaceEventsSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComVisible(false)]
[ComEventInterface(typeof (UserInterfaceEventsSink), typeof (UserInterfaceEventsSink_EventProvider))]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public interface UserInterfaceEventsSink_Event
{
  event UserInterfaceEventsSink_OnResetEnvironmentsEventHandler OnResetEnvironments;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnResetEnvironments(
    [In] UserInterfaceEventsSink_OnResetEnvironmentsEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnResetEnvironments(
    [In] UserInterfaceEventsSink_OnResetEnvironmentsEventHandler obj0);

  event UserInterfaceEventsSink_OnResetCommandBarsEventHandler OnResetCommandBars;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnResetCommandBars(
    [In] UserInterfaceEventsSink_OnResetCommandBarsEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnResetCommandBars(
    [In] UserInterfaceEventsSink_OnResetCommandBarsEventHandler obj0);

  event UserInterfaceEventsSink_OnEnvironmentChangeEventHandler OnEnvironmentChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnEnvironmentChange(
    [In] UserInterfaceEventsSink_OnEnvironmentChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnEnvironmentChange(
    [In] UserInterfaceEventsSink_OnEnvironmentChangeEventHandler obj0);

  event UserInterfaceEventsSink_OnResetShortcutsEventHandler OnResetShortcuts;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnResetShortcuts(
    [In] UserInterfaceEventsSink_OnResetShortcutsEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnResetShortcuts(
    [In] UserInterfaceEventsSink_OnResetShortcutsEventHandler obj0);

  event UserInterfaceEventsSink_OnResetRibbonInterfaceEventHandler OnResetRibbonInterface;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnResetRibbonInterface(
    [In] UserInterfaceEventsSink_OnResetRibbonInterfaceEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnResetRibbonInterface(
    [In] UserInterfaceEventsSink_OnResetRibbonInterfaceEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnResetMarkingMenu(
    [In] UserInterfaceEventsSink_OnResetMarkingMenuEventHandler obj0);

  event UserInterfaceEventsSink_OnResetMarkingMenuEventHandler OnResetMarkingMenu;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnResetMarkingMenu(
    [In] UserInterfaceEventsSink_OnResetMarkingMenuEventHandler obj0);

  event UserInterfaceEventsSink_OnResetInventorLayoutEventHandler OnResetInventorLayout;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnResetInventorLayout(
    [In] UserInterfaceEventsSink_OnResetInventorLayoutEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnResetInventorLayout(
    [In] UserInterfaceEventsSink_OnResetInventorLayoutEventHandler obj0);
}
