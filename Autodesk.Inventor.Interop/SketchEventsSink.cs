// Decompiled with JetBrains decompiler
// Type: Inventor.SketchEventsSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("3B71CB69-62FB-40D1-BEF9-3B0C255C8DD4")]
[ComImport]
public interface SketchEventsSink
{
  [DispId(50408726)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnNewSketch(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] Sketch Sketch,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50408727)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnSketchChange(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] Sketch Sketch,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50408728)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnNewSketch3D(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] Sketch3D Sketch3D,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50408729)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnSketch3DChange(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] Sketch3D Sketch3D,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50408730)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnSketch3DSolve(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.IDispatch), In] object Sketch,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50408731)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnDelete(
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [MarshalAs(UnmanagedType.IDispatch), In] object Entity,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);
}
