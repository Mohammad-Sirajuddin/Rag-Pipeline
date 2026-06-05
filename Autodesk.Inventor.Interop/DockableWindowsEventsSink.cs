// Decompiled with JetBrains decompiler
// Type: Inventor.DockableWindowsEventsSink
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
[Guid("863F993F-413C-4965-B391-CE4CF47616DB")]
[ComImport]
public interface DockableWindowsEventsSink
{
  [DispId(50442321)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnHelp(
    [MarshalAs(UnmanagedType.Interface), In] DockableWindow DockableWindow,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50442322)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnHide(
    [MarshalAs(UnmanagedType.Interface), In] DockableWindow DockableWindow,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50442323)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnShow(
    [MarshalAs(UnmanagedType.Interface), In] DockableWindow DockableWindow,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);
}
