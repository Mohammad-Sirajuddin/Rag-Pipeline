// Decompiled with JetBrains decompiler
// Type: Inventor.ModelingEventsClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComSourceInterfaces("Inventor.ModelingEventsSink\0\0")]
[DefaultMember("Type")]
[Guid("B0128AFD-14AE-4FD6-AED0-314D1F79F3EB")]
[ClassInterface(ClassInterfaceType.None)]
[ComImport]
public class ModelingEventsClass : ModelingEventsObject, ModelingEvents, ModelingEventsSink_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern ModelingEventsClass();

  [DispId(0)]
  public virtual extern ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  public virtual extern event ModelingEventsSink_OnDeleteEventHandler OnDelete;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnDelete([In] ModelingEventsSink_OnDeleteEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnDelete([In] ModelingEventsSink_OnDeleteEventHandler obj0);

  public virtual extern event ModelingEventsSink_OnNewFeatureEventHandler OnNewFeature;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnNewFeature([In] ModelingEventsSink_OnNewFeatureEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnNewFeature([In] ModelingEventsSink_OnNewFeatureEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnFeatureChange(
    [In] ModelingEventsSink_OnFeatureChangeEventHandler obj0);

  public virtual extern event ModelingEventsSink_OnFeatureChangeEventHandler OnFeatureChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnFeatureChange(
    [In] ModelingEventsSink_OnFeatureChangeEventHandler obj0);

  public virtual extern event ModelingEventsSink_OnNewParameterEventHandler OnNewParameter;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnNewParameter([In] ModelingEventsSink_OnNewParameterEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnNewParameter(
    [In] ModelingEventsSink_OnNewParameterEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnParameterChange(
    [In] ModelingEventsSink_OnParameterChangeEventHandler obj0);

  public virtual extern event ModelingEventsSink_OnParameterChangeEventHandler OnParameterChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnParameterChange(
    [In] ModelingEventsSink_OnParameterChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnClientFeatureDoubleClick(
    [In] ModelingEventsSink_OnClientFeatureDoubleClickEventHandler obj0);

  public virtual extern event ModelingEventsSink_OnClientFeatureDoubleClickEventHandler OnClientFeatureDoubleClick;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnClientFeatureDoubleClick(
    [In] ModelingEventsSink_OnClientFeatureDoubleClickEventHandler obj0);

  public virtual extern event ModelingEventsSink_OnClientFeatureSolveEventHandler OnClientFeatureSolve;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnClientFeatureSolve(
    [In] ModelingEventsSink_OnClientFeatureSolveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnClientFeatureSolve(
    [In] ModelingEventsSink_OnClientFeatureSolveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnGenerateMember(
    [In] ModelingEventsSink_OnGenerateMemberEventHandler obj0);

  public virtual extern event ModelingEventsSink_OnGenerateMemberEventHandler OnGenerateMember;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnGenerateMember(
    [In] ModelingEventsSink_OnGenerateMemberEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnPreGenerateMember(
    [In] ModelingEventsSink_OnPreGenerateMemberEventHandler obj0);

  public virtual extern event ModelingEventsSink_OnPreGenerateMemberEventHandler OnPreGenerateMember;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnPreGenerateMember(
    [In] ModelingEventsSink_OnPreGenerateMemberEventHandler obj0);

  public virtual extern event ModelingEventsSink_OnModelAnnotationsSolveEventHandler OnModelAnnotationsSolve;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnModelAnnotationsSolve(
    [In] ModelingEventsSink_OnModelAnnotationsSolveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnModelAnnotationsSolve(
    [In] ModelingEventsSink_OnModelAnnotationsSolveEventHandler obj0);

  public virtual extern event ModelingEventsSink_OnGeneralSurfaceProfileGDTSolveEventHandler OnGeneralSurfaceProfileGDTSolve;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnGeneralSurfaceProfileGDTSolve(
    [In] ModelingEventsSink_OnGeneralSurfaceProfileGDTSolveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnGeneralSurfaceProfileGDTSolve(
    [In] ModelingEventsSink_OnGeneralSurfaceProfileGDTSolveEventHandler obj0);

  public virtual extern event ModelingEventsSink_OnModelAnnotationsScaleChangeEventHandler OnModelAnnotationsScaleChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnModelAnnotationsScaleChange(
    [In] ModelingEventsSink_OnModelAnnotationsScaleChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnModelAnnotationsScaleChange(
    [In] ModelingEventsSink_OnModelAnnotationsScaleChangeEventHandler obj0);

  public virtual extern event ModelingEventsSink_OnGenerateModelStateMemberEventHandler OnGenerateModelStateMember;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnGenerateModelStateMember(
    [In] ModelingEventsSink_OnGenerateModelStateMemberEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnGenerateModelStateMember(
    [In] ModelingEventsSink_OnGenerateModelStateMemberEventHandler obj0);
}
