// Decompiled with JetBrains decompiler
// Type: Inventor.ClientBrowserNodeDefinitionSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class ClientBrowserNodeDefinitionSink_SinkHelper : ClientBrowserNodeDefinitionSink
{
  public ClientBrowserNodeDefinitionSink_OnActivateEventHandler m_OnActivateDelegate;
  public ClientBrowserNodeDefinitionSink_OnGetDisplayObjectsEventHandler m_OnGetDisplayObjectsDelegate;
  public ClientBrowserNodeDefinitionSink_OnLabelEditEventHandler m_OnLabelEditDelegate;
  public int m_dwCookie;

  public virtual void OnActivate([In] NameValueMap obj0)
  {
    if (this.m_OnActivateDelegate == null)
      return;
    this.m_OnActivateDelegate(obj0);
  }

  public virtual void OnGetDisplayObjects([In] ref ObjectCollection obj0, [In] NameValueMap obj1)
  {
    if (this.m_OnGetDisplayObjectsDelegate == null)
      return;
    this.m_OnGetDisplayObjectsDelegate(out obj0, obj1);
  }

  public virtual void OnLabelEdit(
    [In] string obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnLabelEditDelegate == null)
      return;
    this.m_OnLabelEditDelegate(obj0, obj1, obj2, out obj3);
  }

  internal ClientBrowserNodeDefinitionSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnActivateDelegate = (ClientBrowserNodeDefinitionSink_OnActivateEventHandler) null;
    this.m_OnGetDisplayObjectsDelegate = (ClientBrowserNodeDefinitionSink_OnGetDisplayObjectsEventHandler) null;
    this.m_OnLabelEditDelegate = (ClientBrowserNodeDefinitionSink_OnLabelEditEventHandler) null;
  }
}
