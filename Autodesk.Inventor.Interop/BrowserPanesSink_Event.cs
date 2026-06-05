// Decompiled with JetBrains decompiler
// Type: Inventor.BrowserPanesSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComEventInterface(typeof (BrowserPanesSink), typeof (BrowserPanesSink_EventProvider))]
[ComVisible(false)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public interface BrowserPanesSink_Event
{
  event BrowserPanesSink_OnBrowserNodeActivateEventHandler OnBrowserNodeActivate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnBrowserNodeActivate(
    [In] BrowserPanesSink_OnBrowserNodeActivateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnBrowserNodeActivate(
    [In] BrowserPanesSink_OnBrowserNodeActivateEventHandler obj0);

  event BrowserPanesSink_OnBrowserNodeGetDisplayObjectsEventHandler OnBrowserNodeGetDisplayObjects;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnBrowserNodeGetDisplayObjects(
    [In] BrowserPanesSink_OnBrowserNodeGetDisplayObjectsEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnBrowserNodeGetDisplayObjects(
    [In] BrowserPanesSink_OnBrowserNodeGetDisplayObjectsEventHandler obj0);

  event BrowserPanesSink_OnBrowserNodeLabelEditEventHandler OnBrowserNodeLabelEdit;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnBrowserNodeLabelEdit(
    [In] BrowserPanesSink_OnBrowserNodeLabelEditEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnBrowserNodeLabelEdit(
    [In] BrowserPanesSink_OnBrowserNodeLabelEditEventHandler obj0);

  event BrowserPanesSink_OnBrowserNodeDeleteEntryEventHandler OnBrowserNodeDeleteEntry;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnBrowserNodeDeleteEntry(
    [In] BrowserPanesSink_OnBrowserNodeDeleteEntryEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnBrowserNodeDeleteEntry(
    [In] BrowserPanesSink_OnBrowserNodeDeleteEntryEventHandler obj0);

  event BrowserPanesSink_OnBrowserNodesReorderEventHandler OnBrowserNodesReorder;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnBrowserNodesReorder(
    [In] BrowserPanesSink_OnBrowserNodesReorderEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnBrowserNodesReorder(
    [In] BrowserPanesSink_OnBrowserNodesReorderEventHandler obj0);
}
