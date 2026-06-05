// Decompiled with JetBrains decompiler
// Type: Inventor.ModelingEventsSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("124B76C3-CB79-4414-9CB9-DDA2F8C5C90A")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface ModelingEventsSink
{
  [DispId(50408721)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnDelete(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.IDispatch), In] object Entity,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50408722)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnNewFeature(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] PartFeature Feature,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50408723)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnFeatureChange(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] PartFeature Feature,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50408724)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnNewParameter(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] Parameter Parameter,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50408725)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnParameterChange(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] Parameter Parameter,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50408732)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnClientFeatureDoubleClick(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] ClientFeature Feature,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50408733)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnClientFeatureSolve(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] ClientFeature Feature,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50408734)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnGenerateMember(
    [MarshalAs(UnmanagedType.Interface), In] _Document FactoryDocumentObject,
    [MarshalAs(UnmanagedType.BStr), In] string MemberName,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50408738)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnPreGenerateMember(
    [MarshalAs(UnmanagedType.Interface), In] _Document FactoryDocumentObject,
    [MarshalAs(UnmanagedType.BStr), In] string MemberName,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50408735)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnModelAnnotationsSolve(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] ModelAnnotations Annotations,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50408736)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnGeneralSurfaceProfileGDTSolve(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] ModelAnnotation Annotation,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50408737)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnModelAnnotationsScaleChange(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50408739)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnGenerateModelStateMember(
    [MarshalAs(UnmanagedType.Interface), In] _Document FactoryDocumentObject,
    [MarshalAs(UnmanagedType.BStr), In] string MemberName,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);
}
