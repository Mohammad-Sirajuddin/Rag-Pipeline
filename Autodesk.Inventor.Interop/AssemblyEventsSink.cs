// Decompiled with JetBrains decompiler
// Type: Inventor.AssemblyEventsSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[Guid("BABF5BBF-9878-11D4-8DE2-0010B541CAA8")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface AssemblyEventsSink
{
  [DispId(100667393 /*0x06001001*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnAssemblyChanged(
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    [In] EventTimingEnum BeforeOrAfter,
    out HandlingCodeEnum HandlingCode);

  [DispId(100667394 /*0x06001002*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnAssemblySolve([MarshalAs(UnmanagedType.Interface), In] _AssemblySolver Solver, [In] EventTimingEnum BeforeOrAfter, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context);

  [DispId(100667395 /*0x06001003*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnAssemblyChange(
    [MarshalAs(UnmanagedType.Interface), In] _AssemblyDocument DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    [In] EventTimingEnum BeforeOrAfter,
    out HandlingCodeEnum HandlingCode);

  [DispId(100667396 /*0x06001004*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnNewOccurrence(
    [MarshalAs(UnmanagedType.Interface), In] _AssemblyDocument DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(100667397 /*0x06001005*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnOccurrenceChange(
    [MarshalAs(UnmanagedType.Interface), In] _AssemblyDocument DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(100667398 /*0x06001006*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnNewConstraint(
    [MarshalAs(UnmanagedType.Interface), In] _AssemblyDocument DocumentObject,
    [MarshalAs(UnmanagedType.IDispatch), In] object Constraint,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(100667408 /*0x06001010*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnNewRelationship(
    [MarshalAs(UnmanagedType.Interface), In] _AssemblyDocument DocumentObject,
    [MarshalAs(UnmanagedType.IDispatch), In] object Relationship,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(100667400 /*0x06001008*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnDelete(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.IDispatch), In] object Entity,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(100667401 /*0x06001009*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnLoadStateChange(
    [MarshalAs(UnmanagedType.Interface), In] _AssemblyDocument DocumentObject,
    [In] DocumentLoadStateEnum NewLoadState,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);
}
