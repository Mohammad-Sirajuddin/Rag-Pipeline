// Decompiled with JetBrains decompiler
// Type: Inventor.BrowserPaneSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class BrowserPaneSink_SinkHelper : BrowserPaneSink
{
  public BrowserPaneSink_OnActivateEventHandler m_OnActivateDelegate;
  public BrowserPaneSink_OnDeactivateEventHandler m_OnDeactivateDelegate;
  public BrowserPaneSink_OnHelpEventHandler m_OnHelpDelegate;
  public int m_dwCookie;

  public virtual void OnActivate()
  {
    if (this.m_OnActivateDelegate == null)
      return;
    this.m_OnActivateDelegate();
  }

  public virtual void OnDeactivate()
  {
    if (this.m_OnDeactivateDelegate == null)
      return;
    this.m_OnDeactivateDelegate();
  }

  public virtual void OnHelp([In] EventTimingEnum obj0, [In] NameValueMap obj1, [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnHelpDelegate == null)
      return;
    this.m_OnHelpDelegate(obj0, obj1, out obj2);
  }

  internal BrowserPaneSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnActivateDelegate = (BrowserPaneSink_OnActivateEventHandler) null;
    this.m_OnDeactivateDelegate = (BrowserPaneSink_OnDeactivateEventHandler) null;
    this.m_OnHelpDelegate = (BrowserPaneSink_OnHelpEventHandler) null;
  }
}
