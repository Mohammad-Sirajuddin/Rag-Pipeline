// Decompiled with JetBrains decompiler
// Type: Inventor.TransactionEventsSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[Guid("BA8CE4E1-3FC3-414C-A73A-26BDB38ECE70")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface TransactionEventsSink
{
  [DispId(50342273)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnCommit(
    [MarshalAs(UnmanagedType.Interface), In] Transaction TransactionObject,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    [In] EventTimingEnum BeforeOrAfter,
    out HandlingCodeEnum HandlingCode);

  [DispId(50342274)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnUndo(
    [MarshalAs(UnmanagedType.Interface), In] Transaction TransactionObject,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    [In] EventTimingEnum BeforeOrAfter,
    out HandlingCodeEnum HandlingCode);

  [DispId(50342275)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnRedo(
    [MarshalAs(UnmanagedType.Interface), In] Transaction TransactionObject,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    [In] EventTimingEnum BeforeOrAfter,
    out HandlingCodeEnum HandlingCode);

  [DispId(50342276)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnAbort([MarshalAs(UnmanagedType.Interface), In] Transaction TransactionObject, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context, [In] EventTimingEnum BeforeOrAfter);

  [DispId(50342277)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnDelete([MarshalAs(UnmanagedType.Interface), In] Transaction TransactionObject, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context, [In] EventTimingEnum BeforeOrAfter);
}
