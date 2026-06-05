// Decompiled with JetBrains decompiler
// Type: Inventor.DockableWindowsEventsSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComEventInterface(typeof (DockableWindowsEventsSink), typeof (DockableWindowsEventsSink_EventProvider))]
[ComVisible(false)]
public interface DockableWindowsEventsSink_Event
{
  event DockableWindowsEventsSink_OnHelpEventHandler OnHelp;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnHelp([In] DockableWindowsEventsSink_OnHelpEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnHelp([In] DockableWindowsEventsSink_OnHelpEventHandler obj0);

  event DockableWindowsEventsSink_OnHideEventHandler OnHide;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnHide([In] DockableWindowsEventsSink_OnHideEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnHide([In] DockableWindowsEventsSink_OnHideEventHandler obj0);

  event DockableWindowsEventsSink_OnShowEventHandler OnShow;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnShow([In] DockableWindowsEventsSink_OnShowEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnShow([In] DockableWindowsEventsSink_OnShowEventHandler obj0);
}
