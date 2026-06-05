// Decompiled with JetBrains decompiler
// Type: Inventor.MiniToolbarSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("B6B0211A-D77D-4D79-A529-7D8612C9A7A3")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface MiniToolbarSink
{
  [DispId(50441345)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnApply();

  [DispId(50441346)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnCancel();

  [DispId(50441347)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnOK();

  [DispId(50441348)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnStartMove([MarshalAs(UnmanagedType.Interface), In] NameValueMap Context, out HandlingCodeEnum HandlingCode);

  [DispId(50441349)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnMove([MarshalAs(UnmanagedType.Interface), In] NameValueMap Context, out HandlingCodeEnum HandlingCode);

  [DispId(50441350)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnEndMove([MarshalAs(UnmanagedType.Interface), In] NameValueMap Context, out HandlingCodeEnum HandlingCode);

  [DispId(50441351)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnHide(
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50441352)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnShow(
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);
}
