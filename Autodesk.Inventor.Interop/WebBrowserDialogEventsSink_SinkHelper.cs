// Decompiled with JetBrains decompiler
// Type: Inventor.WebBrowserDialogEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class WebBrowserDialogEventsSink_SinkHelper : WebBrowserDialogEventsSink
{
  public WebBrowserDialogEventsSink_OnCloseEventHandler m_OnCloseDelegate;
  public WebBrowserDialogEventsSink_OnHelpEventHandler m_OnHelpDelegate;
  public int m_dwCookie;

  public virtual void OnClose([In] EventTimingEnum obj0, [In] NameValueMap obj1, [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnCloseDelegate == null)
      return;
    this.m_OnCloseDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnHelp([In] NameValueMap obj0, [In] ref HandlingCodeEnum obj1)
  {
    if (this.m_OnHelpDelegate == null)
      return;
    this.m_OnHelpDelegate(obj0, out obj1);
  }

  internal WebBrowserDialogEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnCloseDelegate = (WebBrowserDialogEventsSink_OnCloseEventHandler) null;
    this.m_OnHelpDelegate = (WebBrowserDialogEventsSink_OnHelpEventHandler) null;
  }
}
