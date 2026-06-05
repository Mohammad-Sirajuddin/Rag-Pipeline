// Decompiled with JetBrains decompiler
// Type: Inventor.IRxTransactionEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[Guid("AE277671-2FDC-11D3-B78F-0060B0F159EF")]
[ComImport]
public interface IRxTransactionEvents
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnCommit(
    [MarshalAs(UnmanagedType.Interface), In] Transaction TransactionObject,
    [In] EventTimingEnum BeforeOrAfter,
    out HandlingCodeEnum HandlingCode);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnUndo(
    [MarshalAs(UnmanagedType.Interface), In] Transaction TransactionObject,
    [In] EventTimingEnum BeforeOrAfter,
    out HandlingCodeEnum HandlingCode);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnRedo(
    [MarshalAs(UnmanagedType.Interface), In] Transaction TransactionObject,
    [In] EventTimingEnum BeforeOrAfter,
    out HandlingCodeEnum HandlingCode);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnAbort([MarshalAs(UnmanagedType.Interface), In] Transaction TransactionObject, [In] EventTimingEnum BeforeOrAfter);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnDelete([MarshalAs(UnmanagedType.Interface), In] Transaction TransactionObject, [In] EventTimingEnum BeforeOrAfter);
}
