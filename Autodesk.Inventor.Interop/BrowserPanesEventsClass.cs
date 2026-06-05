// Decompiled with JetBrains decompiler
// Type: Inventor.BrowserPanesEventsClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComSourceInterfaces("Inventor.BrowserPanesSink\0\0")]
[Guid("F1B96719-11ED-44A6-9AAB-34BC6D05F8EF")]
[ClassInterface(ClassInterfaceType.None)]
[ComImport]
public class BrowserPanesEventsClass : 
  BrowserPanesEventsObject,
  BrowserPanesEvents,
  BrowserPanesSink_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern BrowserPanesEventsClass();

  public virtual extern event BrowserPanesSink_OnBrowserNodeActivateEventHandler OnBrowserNodeActivate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnBrowserNodeActivate(
    [In] BrowserPanesSink_OnBrowserNodeActivateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnBrowserNodeActivate(
    [In] BrowserPanesSink_OnBrowserNodeActivateEventHandler obj0);

  public virtual extern event BrowserPanesSink_OnBrowserNodeGetDisplayObjectsEventHandler OnBrowserNodeGetDisplayObjects;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnBrowserNodeGetDisplayObjects(
    [In] BrowserPanesSink_OnBrowserNodeGetDisplayObjectsEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnBrowserNodeGetDisplayObjects(
    [In] BrowserPanesSink_OnBrowserNodeGetDisplayObjectsEventHandler obj0);

  public virtual extern event BrowserPanesSink_OnBrowserNodeLabelEditEventHandler OnBrowserNodeLabelEdit;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnBrowserNodeLabelEdit(
    [In] BrowserPanesSink_OnBrowserNodeLabelEditEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnBrowserNodeLabelEdit(
    [In] BrowserPanesSink_OnBrowserNodeLabelEditEventHandler obj0);

  public virtual extern event BrowserPanesSink_OnBrowserNodeDeleteEntryEventHandler OnBrowserNodeDeleteEntry;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnBrowserNodeDeleteEntry(
    [In] BrowserPanesSink_OnBrowserNodeDeleteEntryEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnBrowserNodeDeleteEntry(
    [In] BrowserPanesSink_OnBrowserNodeDeleteEntryEventHandler obj0);

  public virtual extern event BrowserPanesSink_OnBrowserNodesReorderEventHandler OnBrowserNodesReorder;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnBrowserNodesReorder(
    [In] BrowserPanesSink_OnBrowserNodesReorderEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnBrowserNodesReorder(
    [In] BrowserPanesSink_OnBrowserNodesReorderEventHandler obj0);
}
