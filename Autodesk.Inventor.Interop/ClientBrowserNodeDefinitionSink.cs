// Decompiled with JetBrains decompiler
// Type: Inventor.ClientBrowserNodeDefinitionSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("B142CBF7-AE52-4AC4-ADAB-7A36A2A9A834")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface ClientBrowserNodeDefinitionSink
{
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50385409)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnActivate([MarshalAs(UnmanagedType.Interface), In] NameValueMap Context);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50385410)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnGetDisplayObjects([MarshalAs(UnmanagedType.Interface)] out ObjectCollection Objects, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context);

  [DispId(50385411)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnLabelEdit(
    [MarshalAs(UnmanagedType.BStr), In] string NewLabel,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);
}
