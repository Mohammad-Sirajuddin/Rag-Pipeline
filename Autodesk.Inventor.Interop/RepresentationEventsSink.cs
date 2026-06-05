// Decompiled with JetBrains decompiler
// Type: Inventor.RepresentationEventsSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[Guid("AFD8E323-2B44-4657-89F2-4C50233D287A")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface RepresentationEventsSink
{
  [DispId(50411287)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnDelete(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.IDispatch), In] object Entity,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50411281)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnNewDesignViewRepresentation(
    [MarshalAs(UnmanagedType.Interface), In] _AssemblyDocument DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] DesignViewRepresentation Representation,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50411282)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnActivateDesignViewRepresentation(
    [MarshalAs(UnmanagedType.Interface), In] _AssemblyDocument DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] DesignViewRepresentation Representation,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50411288)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnNewDesignView(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] DesignViewRepresentation Representation,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50411289)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnActivateDesignView(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] DesignViewRepresentation Representation,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50411283)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnNewPositionalRepresentation(
    [MarshalAs(UnmanagedType.Interface), In] _AssemblyDocument DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] PositionalRepresentation Representation,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50411284)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnActivatePositionalRepresentation(
    [MarshalAs(UnmanagedType.Interface), In] _AssemblyDocument DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] PositionalRepresentation Representation,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50411285)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnNewLevelOfDetailRepresentation(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] LevelOfDetailRepresentation Representation,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50411286)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnActivateLevelOfDetailRepresentation(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] LevelOfDetailRepresentation Representation,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50411290)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnNewSectionView(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] DesignViewRepresentation Representation,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);
}
