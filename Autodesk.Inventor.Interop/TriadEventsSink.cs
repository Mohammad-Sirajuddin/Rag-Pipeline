// Decompiled with JetBrains decompiler
// Type: Inventor.TriadEventsSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("5401A856-D03A-4418-AAA2-F1B677FA410D")]
[ComImport]
public interface TriadEventsSink
{
  [DispId(50392193)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnActivate([MarshalAs(UnmanagedType.Interface), In] NameValueMap Context, out HandlingCodeEnum HandlingCode);

  [DispId(50392199)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnEndMove(
    [In] TriadSegmentEnum SelectedTriadSegment,
    [In] ShiftStateEnum ShiftKeys,
    [MarshalAs(UnmanagedType.Interface), In] Matrix CoordinateSystem,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50392194)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnMove(
    [In] TriadSegmentEnum SelectedTriadSegment,
    [In] ShiftStateEnum ShiftKeys,
    [MarshalAs(UnmanagedType.Interface), In] Matrix CoordinateSystem,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50392201)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnEndSequence(
    [In] bool Cancelled,
    [MarshalAs(UnmanagedType.Interface), In] Matrix CoordinateSystem,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50392200)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnStartSequence(
    [MarshalAs(UnmanagedType.Interface), In] Matrix CoordinateSystem,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50392195)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnMoveTriadOnlyToggle(
    [In] bool MoveTriadOnly,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50392196)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnStartMove(
    [In] TriadSegmentEnum SelectedTriadSegment,
    [In] ShiftStateEnum ShiftKeys,
    [MarshalAs(UnmanagedType.Interface), In] Matrix CoordinateSystem,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50392197)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnTerminate([In] bool Cancelled, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context, out HandlingCodeEnum HandlingCode);

  [DispId(50392198)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnSegmentSelectionChange(
    [In] TriadSegmentEnum SelectedTriadSegment,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50392204)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnEndSequence2(
    [In] ref bool Cancelled,
    [MarshalAs(UnmanagedType.Interface), In] Matrix CoordinateSystem,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50392203)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnTerminate2([In] ref bool Cancelled, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context, out HandlingCodeEnum HandlingCode);

  [DispId(50392202)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnMoveTriadOnlyToggle2(
    [In] ref bool MoveTriadOnly,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);
}
