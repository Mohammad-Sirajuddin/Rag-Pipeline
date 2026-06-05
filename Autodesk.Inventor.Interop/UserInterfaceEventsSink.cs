// Decompiled with JetBrains decompiler
// Type: Inventor.UserInterfaceEventsSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[Guid("9BC9A7EC-A0AD-433B-BB3C-9AC30C9030E4")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface UserInterfaceEventsSink
{
  [DispId(50401793)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnResetEnvironments([MarshalAs(UnmanagedType.Interface), In] ObjectsEnumerator Environments, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50401794)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnResetCommandBars([MarshalAs(UnmanagedType.Interface), In] ObjectsEnumerator CommandBars, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context);

  [DispId(50401795)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnEnvironmentChange(
    [MarshalAs(UnmanagedType.Interface), In] Environment Environment,
    [In] EnvironmentStateEnum EnvironmentState,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50401796)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnResetShortcuts([MarshalAs(UnmanagedType.Interface), In] NameValueMap Context);

  [DispId(50401797)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnResetRibbonInterface([MarshalAs(UnmanagedType.Interface), In] NameValueMap Context);

  [DispId(50401798)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnResetMarkingMenu([MarshalAs(UnmanagedType.BStr), In] string MarkingMenuInternalName, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context);

  [DispId(50401799)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnResetInventorLayout([MarshalAs(UnmanagedType.Interface), In] NameValueMap Context);
}
