// Decompiled with JetBrains decompiler
// Type: Inventor.UserInterfaceEventsClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[DefaultMember("Type")]
[ComSourceInterfaces("Inventor.UserInterfaceEventsSink\0\0")]
[Guid("4195A929-D003-467F-ADC6-11FB53A103EA")]
[ComImport]
public class UserInterfaceEventsClass : 
  UserInterfaceEventsObject,
  UserInterfaceEvents,
  UserInterfaceEventsSink_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern UserInterfaceEventsClass();

  [DispId(0)]
  public virtual extern ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern UserInterfaceManager Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern Application Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  public virtual extern event UserInterfaceEventsSink_OnResetEnvironmentsEventHandler OnResetEnvironments;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnResetEnvironments(
    [In] UserInterfaceEventsSink_OnResetEnvironmentsEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnResetEnvironments(
    [In] UserInterfaceEventsSink_OnResetEnvironmentsEventHandler obj0);

  public virtual extern event UserInterfaceEventsSink_OnResetCommandBarsEventHandler OnResetCommandBars;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnResetCommandBars(
    [In] UserInterfaceEventsSink_OnResetCommandBarsEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnResetCommandBars(
    [In] UserInterfaceEventsSink_OnResetCommandBarsEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnEnvironmentChange(
    [In] UserInterfaceEventsSink_OnEnvironmentChangeEventHandler obj0);

  public virtual extern event UserInterfaceEventsSink_OnEnvironmentChangeEventHandler OnEnvironmentChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnEnvironmentChange(
    [In] UserInterfaceEventsSink_OnEnvironmentChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnResetShortcuts(
    [In] UserInterfaceEventsSink_OnResetShortcutsEventHandler obj0);

  public virtual extern event UserInterfaceEventsSink_OnResetShortcutsEventHandler OnResetShortcuts;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnResetShortcuts(
    [In] UserInterfaceEventsSink_OnResetShortcutsEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnResetRibbonInterface(
    [In] UserInterfaceEventsSink_OnResetRibbonInterfaceEventHandler obj0);

  public virtual extern event UserInterfaceEventsSink_OnResetRibbonInterfaceEventHandler OnResetRibbonInterface;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnResetRibbonInterface(
    [In] UserInterfaceEventsSink_OnResetRibbonInterfaceEventHandler obj0);

  public virtual extern event UserInterfaceEventsSink_OnResetMarkingMenuEventHandler OnResetMarkingMenu;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnResetMarkingMenu(
    [In] UserInterfaceEventsSink_OnResetMarkingMenuEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnResetMarkingMenu(
    [In] UserInterfaceEventsSink_OnResetMarkingMenuEventHandler obj0);

  public virtual extern event UserInterfaceEventsSink_OnResetInventorLayoutEventHandler OnResetInventorLayout;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnResetInventorLayout(
    [In] UserInterfaceEventsSink_OnResetInventorLayoutEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnResetInventorLayout(
    [In] UserInterfaceEventsSink_OnResetInventorLayoutEventHandler obj0);
}
