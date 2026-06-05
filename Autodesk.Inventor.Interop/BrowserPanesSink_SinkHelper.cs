// Decompiled with JetBrains decompiler
// Type: Inventor.BrowserPanesSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class BrowserPanesSink_SinkHelper : BrowserPanesSink
{
  public BrowserPanesSink_OnBrowserNodeActivateEventHandler m_OnBrowserNodeActivateDelegate;
  public BrowserPanesSink_OnBrowserNodeGetDisplayObjectsEventHandler m_OnBrowserNodeGetDisplayObjectsDelegate;
  public BrowserPanesSink_OnBrowserNodeLabelEditEventHandler m_OnBrowserNodeLabelEditDelegate;
  public BrowserPanesSink_OnBrowserNodeDeleteEntryEventHandler m_OnBrowserNodeDeleteEntryDelegate;
  public BrowserPanesSink_OnBrowserNodesReorderEventHandler m_OnBrowserNodesReorderDelegate;
  public int m_dwCookie;

  public virtual void OnBrowserNodeActivate(
    [In] object obj0,
    [In] NameValueMap obj1,
    [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnBrowserNodeActivateDelegate == null)
      return;
    this.m_OnBrowserNodeActivateDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnBrowserNodeGetDisplayObjects(
    [In] object obj0,
    [In] ref ObjectCollection obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnBrowserNodeGetDisplayObjectsDelegate == null)
      return;
    this.m_OnBrowserNodeGetDisplayObjectsDelegate(obj0, out obj1, obj2, out obj3);
  }

  public virtual void OnBrowserNodeLabelEdit(
    [In] object obj0,
    [In] string obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnBrowserNodeLabelEditDelegate == null)
      return;
    this.m_OnBrowserNodeLabelEditDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnBrowserNodeDeleteEntry(
    [In] object obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnBrowserNodeDeleteEntryDelegate == null)
      return;
    this.m_OnBrowserNodeDeleteEntryDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnBrowserNodesReorder(
    [In] BrowserPane obj0,
    [In] BrowserNodesEnumerator obj1,
    [In] BrowserNode obj2,
    [In] InsertionLocationTypeEnum obj3,
    [In] EventTimingEnum obj4,
    [In] NameValueMap obj5,
    [In] ref HandlingCodeEnum obj6)
  {
    if (this.m_OnBrowserNodesReorderDelegate == null)
      return;
    this.m_OnBrowserNodesReorderDelegate(obj0, obj1, obj2, obj3, obj4, obj5, out obj6);
  }

  internal BrowserPanesSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnBrowserNodeActivateDelegate = (BrowserPanesSink_OnBrowserNodeActivateEventHandler) null;
    this.m_OnBrowserNodeGetDisplayObjectsDelegate = (BrowserPanesSink_OnBrowserNodeGetDisplayObjectsEventHandler) null;
    this.m_OnBrowserNodeLabelEditDelegate = (BrowserPanesSink_OnBrowserNodeLabelEditEventHandler) null;
    this.m_OnBrowserNodeDeleteEntryDelegate = (BrowserPanesSink_OnBrowserNodeDeleteEntryEventHandler) null;
    this.m_OnBrowserNodesReorderDelegate = (BrowserPanesSink_OnBrowserNodesReorderEventHandler) null;
  }
}
