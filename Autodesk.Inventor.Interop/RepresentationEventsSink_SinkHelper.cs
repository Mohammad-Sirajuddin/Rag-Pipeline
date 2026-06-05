// Decompiled with JetBrains decompiler
// Type: Inventor.RepresentationEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class RepresentationEventsSink_SinkHelper : RepresentationEventsSink
{
  public RepresentationEventsSink_OnDeleteEventHandler m_OnDeleteDelegate;
  public RepresentationEventsSink_OnNewDesignViewRepresentationEventHandler m_OnNewDesignViewRepresentationDelegate;
  public RepresentationEventsSink_OnActivateDesignViewRepresentationEventHandler m_OnActivateDesignViewRepresentationDelegate;
  public RepresentationEventsSink_OnNewDesignViewEventHandler m_OnNewDesignViewDelegate;
  public RepresentationEventsSink_OnActivateDesignViewEventHandler m_OnActivateDesignViewDelegate;
  public RepresentationEventsSink_OnNewPositionalRepresentationEventHandler m_OnNewPositionalRepresentationDelegate;
  public RepresentationEventsSink_OnActivatePositionalRepresentationEventHandler m_OnActivatePositionalRepresentationDelegate;
  public RepresentationEventsSink_OnNewLevelOfDetailRepresentationEventHandler m_OnNewLevelOfDetailRepresentationDelegate;
  public RepresentationEventsSink_OnActivateLevelOfDetailRepresentationEventHandler m_OnActivateLevelOfDetailRepresentationDelegate;
  public RepresentationEventsSink_OnNewSectionViewEventHandler m_OnNewSectionViewDelegate;
  public int m_dwCookie;

  public virtual void OnDelete(
    [In] _Document obj0,
    [In] object obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnDeleteDelegate == null)
      return;
    this.m_OnDeleteDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnNewDesignViewRepresentation(
    [In] _AssemblyDocument obj0,
    [In] DesignViewRepresentation obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnNewDesignViewRepresentationDelegate == null)
      return;
    this.m_OnNewDesignViewRepresentationDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnActivateDesignViewRepresentation(
    [In] _AssemblyDocument obj0,
    [In] DesignViewRepresentation obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnActivateDesignViewRepresentationDelegate == null)
      return;
    this.m_OnActivateDesignViewRepresentationDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnNewDesignView(
    [In] _Document obj0,
    [In] DesignViewRepresentation obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnNewDesignViewDelegate == null)
      return;
    this.m_OnNewDesignViewDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnActivateDesignView(
    [In] _Document obj0,
    [In] DesignViewRepresentation obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnActivateDesignViewDelegate == null)
      return;
    this.m_OnActivateDesignViewDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnNewPositionalRepresentation(
    [In] _AssemblyDocument obj0,
    [In] PositionalRepresentation obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnNewPositionalRepresentationDelegate == null)
      return;
    this.m_OnNewPositionalRepresentationDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnActivatePositionalRepresentation(
    [In] _AssemblyDocument obj0,
    [In] PositionalRepresentation obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnActivatePositionalRepresentationDelegate == null)
      return;
    this.m_OnActivatePositionalRepresentationDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnNewLevelOfDetailRepresentation(
    [In] _Document obj0,
    [In] LevelOfDetailRepresentation obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnNewLevelOfDetailRepresentationDelegate == null)
      return;
    this.m_OnNewLevelOfDetailRepresentationDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnActivateLevelOfDetailRepresentation(
    [In] _Document obj0,
    [In] LevelOfDetailRepresentation obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnActivateLevelOfDetailRepresentationDelegate == null)
      return;
    this.m_OnActivateLevelOfDetailRepresentationDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnNewSectionView(
    [In] _Document obj0,
    [In] DesignViewRepresentation obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnNewSectionViewDelegate == null)
      return;
    this.m_OnNewSectionViewDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  internal RepresentationEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnDeleteDelegate = (RepresentationEventsSink_OnDeleteEventHandler) null;
    this.m_OnNewDesignViewRepresentationDelegate = (RepresentationEventsSink_OnNewDesignViewRepresentationEventHandler) null;
    this.m_OnActivateDesignViewRepresentationDelegate = (RepresentationEventsSink_OnActivateDesignViewRepresentationEventHandler) null;
    this.m_OnNewDesignViewDelegate = (RepresentationEventsSink_OnNewDesignViewEventHandler) null;
    this.m_OnActivateDesignViewDelegate = (RepresentationEventsSink_OnActivateDesignViewEventHandler) null;
    this.m_OnNewPositionalRepresentationDelegate = (RepresentationEventsSink_OnNewPositionalRepresentationEventHandler) null;
    this.m_OnActivatePositionalRepresentationDelegate = (RepresentationEventsSink_OnActivatePositionalRepresentationEventHandler) null;
    this.m_OnNewLevelOfDetailRepresentationDelegate = (RepresentationEventsSink_OnNewLevelOfDetailRepresentationEventHandler) null;
    this.m_OnActivateLevelOfDetailRepresentationDelegate = (RepresentationEventsSink_OnActivateLevelOfDetailRepresentationEventHandler) null;
    this.m_OnNewSectionViewDelegate = (RepresentationEventsSink_OnNewSectionViewEventHandler) null;
  }
}
