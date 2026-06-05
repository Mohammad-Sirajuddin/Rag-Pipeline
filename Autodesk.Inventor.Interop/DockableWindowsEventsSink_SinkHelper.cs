// Decompiled with JetBrains decompiler
// Type: Inventor.DockableWindowsEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class DockableWindowsEventsSink_SinkHelper : DockableWindowsEventsSink
{
  public DockableWindowsEventsSink_OnHelpEventHandler m_OnHelpDelegate;
  public DockableWindowsEventsSink_OnHideEventHandler m_OnHideDelegate;
  public DockableWindowsEventsSink_OnShowEventHandler m_OnShowDelegate;
  public int m_dwCookie;

  public virtual void OnHelp([In] DockableWindow obj0, [In] NameValueMap obj1, [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnHelpDelegate == null)
      return;
    this.m_OnHelpDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnHide(
    [In] DockableWindow obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnHideDelegate == null)
      return;
    this.m_OnHideDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnShow(
    [In] DockableWindow obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnShowDelegate == null)
      return;
    this.m_OnShowDelegate(obj0, obj1, obj2, out obj3);
  }

  internal DockableWindowsEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnHelpDelegate = (DockableWindowsEventsSink_OnHelpEventHandler) null;
    this.m_OnHideDelegate = (DockableWindowsEventsSink_OnHideEventHandler) null;
    this.m_OnShowDelegate = (DockableWindowsEventsSink_OnShowEventHandler) null;
  }
}
