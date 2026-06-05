// Decompiled with JetBrains decompiler
// Type: Inventor.PresentationEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class PresentationEventsSink_SinkHelper : PresentationEventsSink
{
  public PresentationEventsSink_OnNewPublicationMarkedViewEventHandler m_OnNewPublicationMarkedViewDelegate;
  public PresentationEventsSink_OnDeleteEventHandler m_OnDeleteDelegate;
  public PresentationEventsSink_OnStoryboardChangeEventHandler m_OnStoryboardChangeDelegate;
  public PresentationEventsSink_OnPublicationDesignViewChangeEventHandler m_OnPublicationDesignViewChangeDelegate;
  public PresentationEventsSink_OnPublicationComponentChangeEventHandler m_OnPublicationComponentChangeDelegate;
  public PresentationEventsSink_OnNewPublicationEventHandler m_OnNewPublicationDelegate;
  public PresentationEventsSink_OnPublicationModelingDataUpdateEventHandler m_OnPublicationModelingDataUpdateDelegate;
  public PresentationEventsSink_OnPublicationNameChangeEventHandler m_OnPublicationNameChangeDelegate;
  public int m_dwCookie;

  public virtual void OnNewPublicationMarkedView(
    [In] _PresentationDocument obj0,
    [In] Publication obj1,
    [In] PublicationMarkedView obj2,
    [In] EventTimingEnum obj3,
    [In] NameValueMap obj4,
    [In] ref HandlingCodeEnum obj5)
  {
    if (this.m_OnNewPublicationMarkedViewDelegate == null)
      return;
    this.m_OnNewPublicationMarkedViewDelegate(obj0, obj1, obj2, obj3, obj4, out obj5);
  }

  public virtual void OnDelete(
    [In] _PresentationDocument obj0,
    [In] Publication obj1,
    [In] object obj2,
    [In] EventTimingEnum obj3,
    [In] NameValueMap obj4,
    [In] ref HandlingCodeEnum obj5)
  {
    if (this.m_OnDeleteDelegate == null)
      return;
    this.m_OnDeleteDelegate(obj0, obj1, obj2, obj3, obj4, out obj5);
  }

  public virtual void OnStoryboardChange(
    [In] Publication obj0,
    [In] Storyboard obj1,
    [In] CommandTypesEnum obj2,
    [In] EventTimingEnum obj3,
    [In] NameValueMap obj4,
    [In] ref HandlingCodeEnum obj5)
  {
    if (this.m_OnStoryboardChangeDelegate == null)
      return;
    this.m_OnStoryboardChangeDelegate(obj0, obj1, obj2, obj3, obj4, out obj5);
  }

  public virtual void OnPublicationDesignViewChange(
    [In] _PresentationDocument obj0,
    [In] Publication obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnPublicationDesignViewChangeDelegate == null)
      return;
    this.m_OnPublicationDesignViewChangeDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnPublicationComponentChange(
    [In] _PresentationDocument obj0,
    [In] PublicationComponent obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnPublicationComponentChangeDelegate == null)
      return;
    this.m_OnPublicationComponentChangeDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnNewPublication(
    [In] _PresentationDocument obj0,
    [In] Publication obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnNewPublicationDelegate == null)
      return;
    this.m_OnNewPublicationDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnPublicationModelingDataUpdate(
    [In] Publication obj0,
    [In] CommandTypesEnum obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnPublicationModelingDataUpdateDelegate == null)
      return;
    this.m_OnPublicationModelingDataUpdateDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnPublicationNameChange(
    [In] _PresentationDocument obj0,
    [In] Publication obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnPublicationNameChangeDelegate == null)
      return;
    this.m_OnPublicationNameChangeDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  internal PresentationEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnNewPublicationMarkedViewDelegate = (PresentationEventsSink_OnNewPublicationMarkedViewEventHandler) null;
    this.m_OnDeleteDelegate = (PresentationEventsSink_OnDeleteEventHandler) null;
    this.m_OnStoryboardChangeDelegate = (PresentationEventsSink_OnStoryboardChangeEventHandler) null;
    this.m_OnPublicationDesignViewChangeDelegate = (PresentationEventsSink_OnPublicationDesignViewChangeEventHandler) null;
    this.m_OnPublicationComponentChangeDelegate = (PresentationEventsSink_OnPublicationComponentChangeEventHandler) null;
    this.m_OnNewPublicationDelegate = (PresentationEventsSink_OnNewPublicationEventHandler) null;
    this.m_OnPublicationModelingDataUpdateDelegate = (PresentationEventsSink_OnPublicationModelingDataUpdateEventHandler) null;
    this.m_OnPublicationNameChangeDelegate = (PresentationEventsSink_OnPublicationNameChangeEventHandler) null;
  }
}
