// Decompiled with JetBrains decompiler
// Type: Inventor.ModelingEventsSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComVisible(false)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComEventInterface(typeof (ModelingEventsSink), typeof (ModelingEventsSink_EventProvider))]
public interface ModelingEventsSink_Event
{
  event ModelingEventsSink_OnDeleteEventHandler OnDelete;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDelete([In] ModelingEventsSink_OnDeleteEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDelete([In] ModelingEventsSink_OnDeleteEventHandler obj0);

  event ModelingEventsSink_OnNewFeatureEventHandler OnNewFeature;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewFeature([In] ModelingEventsSink_OnNewFeatureEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewFeature([In] ModelingEventsSink_OnNewFeatureEventHandler obj0);

  event ModelingEventsSink_OnFeatureChangeEventHandler OnFeatureChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnFeatureChange(
    [In] ModelingEventsSink_OnFeatureChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnFeatureChange(
    [In] ModelingEventsSink_OnFeatureChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewParameter([In] ModelingEventsSink_OnNewParameterEventHandler obj0);

  event ModelingEventsSink_OnNewParameterEventHandler OnNewParameter;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewParameter([In] ModelingEventsSink_OnNewParameterEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnParameterChange(
    [In] ModelingEventsSink_OnParameterChangeEventHandler obj0);

  event ModelingEventsSink_OnParameterChangeEventHandler OnParameterChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnParameterChange(
    [In] ModelingEventsSink_OnParameterChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnClientFeatureDoubleClick(
    [In] ModelingEventsSink_OnClientFeatureDoubleClickEventHandler obj0);

  event ModelingEventsSink_OnClientFeatureDoubleClickEventHandler OnClientFeatureDoubleClick;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnClientFeatureDoubleClick(
    [In] ModelingEventsSink_OnClientFeatureDoubleClickEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnClientFeatureSolve(
    [In] ModelingEventsSink_OnClientFeatureSolveEventHandler obj0);

  event ModelingEventsSink_OnClientFeatureSolveEventHandler OnClientFeatureSolve;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnClientFeatureSolve(
    [In] ModelingEventsSink_OnClientFeatureSolveEventHandler obj0);

  event ModelingEventsSink_OnGenerateMemberEventHandler OnGenerateMember;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnGenerateMember(
    [In] ModelingEventsSink_OnGenerateMemberEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnGenerateMember(
    [In] ModelingEventsSink_OnGenerateMemberEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnPreGenerateMember(
    [In] ModelingEventsSink_OnPreGenerateMemberEventHandler obj0);

  event ModelingEventsSink_OnPreGenerateMemberEventHandler OnPreGenerateMember;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnPreGenerateMember(
    [In] ModelingEventsSink_OnPreGenerateMemberEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnModelAnnotationsSolve(
    [In] ModelingEventsSink_OnModelAnnotationsSolveEventHandler obj0);

  event ModelingEventsSink_OnModelAnnotationsSolveEventHandler OnModelAnnotationsSolve;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnModelAnnotationsSolve(
    [In] ModelingEventsSink_OnModelAnnotationsSolveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnGeneralSurfaceProfileGDTSolve(
    [In] ModelingEventsSink_OnGeneralSurfaceProfileGDTSolveEventHandler obj0);

  event ModelingEventsSink_OnGeneralSurfaceProfileGDTSolveEventHandler OnGeneralSurfaceProfileGDTSolve;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnGeneralSurfaceProfileGDTSolve(
    [In] ModelingEventsSink_OnGeneralSurfaceProfileGDTSolveEventHandler obj0);

  event ModelingEventsSink_OnModelAnnotationsScaleChangeEventHandler OnModelAnnotationsScaleChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnModelAnnotationsScaleChange(
    [In] ModelingEventsSink_OnModelAnnotationsScaleChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnModelAnnotationsScaleChange(
    [In] ModelingEventsSink_OnModelAnnotationsScaleChangeEventHandler obj0);

  event ModelingEventsSink_OnGenerateModelStateMemberEventHandler OnGenerateModelStateMember;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnGenerateModelStateMember(
    [In] ModelingEventsSink_OnGenerateModelStateMemberEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnGenerateModelStateMember(
    [In] ModelingEventsSink_OnGenerateModelStateMemberEventHandler obj0);
}
