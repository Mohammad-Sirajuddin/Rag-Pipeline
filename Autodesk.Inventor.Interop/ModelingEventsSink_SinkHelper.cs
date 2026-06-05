// Decompiled with JetBrains decompiler
// Type: Inventor.ModelingEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class ModelingEventsSink_SinkHelper : ModelingEventsSink
{
  public ModelingEventsSink_OnDeleteEventHandler m_OnDeleteDelegate;
  public ModelingEventsSink_OnNewFeatureEventHandler m_OnNewFeatureDelegate;
  public ModelingEventsSink_OnFeatureChangeEventHandler m_OnFeatureChangeDelegate;
  public ModelingEventsSink_OnNewParameterEventHandler m_OnNewParameterDelegate;
  public ModelingEventsSink_OnParameterChangeEventHandler m_OnParameterChangeDelegate;
  public ModelingEventsSink_OnClientFeatureDoubleClickEventHandler m_OnClientFeatureDoubleClickDelegate;
  public ModelingEventsSink_OnClientFeatureSolveEventHandler m_OnClientFeatureSolveDelegate;
  public ModelingEventsSink_OnGenerateMemberEventHandler m_OnGenerateMemberDelegate;
  public ModelingEventsSink_OnPreGenerateMemberEventHandler m_OnPreGenerateMemberDelegate;
  public ModelingEventsSink_OnModelAnnotationsSolveEventHandler m_OnModelAnnotationsSolveDelegate;
  public ModelingEventsSink_OnGeneralSurfaceProfileGDTSolveEventHandler m_OnGeneralSurfaceProfileGDTSolveDelegate;
  public ModelingEventsSink_OnModelAnnotationsScaleChangeEventHandler m_OnModelAnnotationsScaleChangeDelegate;
  public ModelingEventsSink_OnGenerateModelStateMemberEventHandler m_OnGenerateModelStateMemberDelegate;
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

  public virtual void OnNewFeature(
    [In] _Document obj0,
    [In] PartFeature obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnNewFeatureDelegate == null)
      return;
    this.m_OnNewFeatureDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnFeatureChange(
    [In] _Document obj0,
    [In] PartFeature obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnFeatureChangeDelegate == null)
      return;
    this.m_OnFeatureChangeDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnNewParameter(
    [In] _Document obj0,
    [In] Parameter obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnNewParameterDelegate == null)
      return;
    this.m_OnNewParameterDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnParameterChange(
    [In] _Document obj0,
    [In] Parameter obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnParameterChangeDelegate == null)
      return;
    this.m_OnParameterChangeDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnClientFeatureDoubleClick(
    [In] _Document obj0,
    [In] ClientFeature obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnClientFeatureDoubleClickDelegate == null)
      return;
    this.m_OnClientFeatureDoubleClickDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnClientFeatureSolve(
    [In] _Document obj0,
    [In] ClientFeature obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnClientFeatureSolveDelegate == null)
      return;
    this.m_OnClientFeatureSolveDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnGenerateMember(
    [In] _Document obj0,
    [In] string obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnGenerateMemberDelegate == null)
      return;
    this.m_OnGenerateMemberDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnPreGenerateMember(
    [In] _Document obj0,
    [In] string obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnPreGenerateMemberDelegate == null)
      return;
    this.m_OnPreGenerateMemberDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnModelAnnotationsSolve(
    [In] _Document obj0,
    [In] ModelAnnotations obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnModelAnnotationsSolveDelegate == null)
      return;
    this.m_OnModelAnnotationsSolveDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnGeneralSurfaceProfileGDTSolve(
    [In] _Document obj0,
    [In] ModelAnnotation obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnGeneralSurfaceProfileGDTSolveDelegate == null)
      return;
    this.m_OnGeneralSurfaceProfileGDTSolveDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnModelAnnotationsScaleChange(
    [In] _Document obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnModelAnnotationsScaleChangeDelegate == null)
      return;
    this.m_OnModelAnnotationsScaleChangeDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnGenerateModelStateMember(
    [In] _Document obj0,
    [In] string obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnGenerateModelStateMemberDelegate == null)
      return;
    this.m_OnGenerateModelStateMemberDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  internal ModelingEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnDeleteDelegate = (ModelingEventsSink_OnDeleteEventHandler) null;
    this.m_OnNewFeatureDelegate = (ModelingEventsSink_OnNewFeatureEventHandler) null;
    this.m_OnFeatureChangeDelegate = (ModelingEventsSink_OnFeatureChangeEventHandler) null;
    this.m_OnNewParameterDelegate = (ModelingEventsSink_OnNewParameterEventHandler) null;
    this.m_OnParameterChangeDelegate = (ModelingEventsSink_OnParameterChangeEventHandler) null;
    this.m_OnClientFeatureDoubleClickDelegate = (ModelingEventsSink_OnClientFeatureDoubleClickEventHandler) null;
    this.m_OnClientFeatureSolveDelegate = (ModelingEventsSink_OnClientFeatureSolveEventHandler) null;
    this.m_OnGenerateMemberDelegate = (ModelingEventsSink_OnGenerateMemberEventHandler) null;
    this.m_OnPreGenerateMemberDelegate = (ModelingEventsSink_OnPreGenerateMemberEventHandler) null;
    this.m_OnModelAnnotationsSolveDelegate = (ModelingEventsSink_OnModelAnnotationsSolveEventHandler) null;
    this.m_OnGeneralSurfaceProfileGDTSolveDelegate = (ModelingEventsSink_OnGeneralSurfaceProfileGDTSolveEventHandler) null;
    this.m_OnModelAnnotationsScaleChangeDelegate = (ModelingEventsSink_OnModelAnnotationsScaleChangeEventHandler) null;
    this.m_OnGenerateModelStateMemberDelegate = (ModelingEventsSink_OnGenerateModelStateMemberEventHandler) null;
  }
}
