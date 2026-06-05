// Decompiled with JetBrains decompiler
// Type: Inventor.DocumentEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class DocumentEventsSink_SinkHelper : DocumentEventsSink
{
  public DocumentEventsSink_OnSaveEventHandler m_OnSaveDelegate;
  public DocumentEventsSink_OnCloseEventHandler m_OnCloseDelegate;
  public DocumentEventsSink_OnActivateEventHandler m_OnActivateDelegate;
  public DocumentEventsSink_OnDeactivateEventHandler m_OnDeactivateDelegate;
  public DocumentEventsSink_OnChangeSelectSetEventHandler m_OnChangeSelectSetDelegate;
  public DocumentEventsSink_OnChangeEventHandler m_OnChangeDelegate;
  public DocumentEventsSink_OnDeleteEventHandler m_OnDeleteDelegate;
  public int m_dwCookie;

  public virtual void OnSave([In] EventTimingEnum obj0, [In] NameValueMap obj1, [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnSaveDelegate == null)
      return;
    this.m_OnSaveDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnClose([In] EventTimingEnum obj0, [In] NameValueMap obj1, [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnCloseDelegate == null)
      return;
    this.m_OnCloseDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnActivate(
    [In] EventTimingEnum obj0,
    [In] NameValueMap obj1,
    [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnActivateDelegate == null)
      return;
    this.m_OnActivateDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnDeactivate(
    [In] EventTimingEnum obj0,
    [In] NameValueMap obj1,
    [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnDeactivateDelegate == null)
      return;
    this.m_OnDeactivateDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnChangeSelectSet(
    [In] EventTimingEnum obj0,
    [In] NameValueMap obj1,
    [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnChangeSelectSetDelegate == null)
      return;
    this.m_OnChangeSelectSetDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnChange(
    [In] CommandTypesEnum obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnChangeDelegate == null)
      return;
    this.m_OnChangeDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnDelete(
    [In] object obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnDeleteDelegate == null)
      return;
    this.m_OnDeleteDelegate(obj0, obj1, obj2, out obj3);
  }

  internal DocumentEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnSaveDelegate = (DocumentEventsSink_OnSaveEventHandler) null;
    this.m_OnCloseDelegate = (DocumentEventsSink_OnCloseEventHandler) null;
    this.m_OnActivateDelegate = (DocumentEventsSink_OnActivateEventHandler) null;
    this.m_OnDeactivateDelegate = (DocumentEventsSink_OnDeactivateEventHandler) null;
    this.m_OnChangeSelectSetDelegate = (DocumentEventsSink_OnChangeSelectSetEventHandler) null;
    this.m_OnChangeDelegate = (DocumentEventsSink_OnChangeEventHandler) null;
    this.m_OnDeleteDelegate = (DocumentEventsSink_OnDeleteEventHandler) null;
  }
}
