// Decompiled with JetBrains decompiler
// Type: Inventor.ManipulatorEventsSink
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
[Guid("4DF6BEBE-5642-49CC-B365-BCC424F9C2F6")]
[ComImport]
public interface ManipulatorEventsSink
{
  [DispId(50454913)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnManipulatorElementSelectionChange(
    [In] ManipulatorElementEnum SelectedManipulatorElement,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50454914)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnStartDrag(
    [In] ManipulatorElementEnum SelectedManipulatorElement,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50454915)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnEndDrag(
    [In] ManipulatorElementEnum SelectedManipulatorElement,
    [MarshalAs(UnmanagedType.Struct), In] object DragValue,
    [MarshalAs(UnmanagedType.Interface), In] Matrix ManipulatorTransform,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50454916)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnDrag(
    [In] ManipulatorElementEnum SelectedManipulatorElement,
    [MarshalAs(UnmanagedType.Struct), In] object DragValue,
    [MarshalAs(UnmanagedType.Interface), In] Matrix ManipulatorTransform,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);
}
