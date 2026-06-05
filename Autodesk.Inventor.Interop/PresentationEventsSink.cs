// Decompiled with JetBrains decompiler
// Type: Inventor.PresentationEventsSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[Guid("4C1CBCCC-487C-48ED-9AB6-7411B020A58E")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface PresentationEventsSink
{
  [DispId(134226705)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnNewPublicationMarkedView(
    [MarshalAs(UnmanagedType.Interface), In] _PresentationDocument DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] Publication PublicationObj,
    [MarshalAs(UnmanagedType.Interface), In] PublicationMarkedView PublicationMarkedViewObj,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(134226706)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnDelete(
    [MarshalAs(UnmanagedType.Interface), In] _PresentationDocument DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] Publication PublicationObj,
    [MarshalAs(UnmanagedType.IDispatch), In] object pEntity,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(134226708)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnStoryboardChange(
    [MarshalAs(UnmanagedType.Interface), In] Publication PublicationObj,
    [MarshalAs(UnmanagedType.Interface), In] Storyboard StoryboardObj,
    [In] CommandTypesEnum ReasonsForChange,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(134226709)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnPublicationDesignViewChange(
    [MarshalAs(UnmanagedType.Interface), In] _PresentationDocument DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] Publication PublicationObj,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(134226710)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnPublicationComponentChange(
    [MarshalAs(UnmanagedType.Interface), In] _PresentationDocument DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] PublicationComponent PublicationComponent,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(134226711)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnNewPublication(
    [MarshalAs(UnmanagedType.Interface), In] _PresentationDocument DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] Publication PublicationObject,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(134226712)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnPublicationModelingDataUpdate(
    [MarshalAs(UnmanagedType.Interface), In] Publication Publication,
    [In] CommandTypesEnum ReasonsForChange,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(134226713)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnPublicationNameChange(
    [MarshalAs(UnmanagedType.Interface), In] _PresentationDocument DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] Publication PublicationObj,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);
}
