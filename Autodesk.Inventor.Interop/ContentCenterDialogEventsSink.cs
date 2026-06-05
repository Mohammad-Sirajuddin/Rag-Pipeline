// Decompiled with JetBrains decompiler
// Type: Inventor.ContentCenterDialogEventsSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[Guid("26F03E86-7DA4-4789-AACC-DE231C4C35E5")]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface ContentCenterDialogEventsSink
{
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50409473)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnSelect([MarshalAs(UnmanagedType.Interface), In] NameValueMap Context, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Options, [MarshalAs(UnmanagedType.BStr)] out string ResultXML);

  [DispId(50409474)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnSelectionCommit([MarshalAs(UnmanagedType.Interface), In] NameValueMap Context, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Options, [MarshalAs(UnmanagedType.BStr)] out string ResultXML);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50409475)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnTerminate([In] bool Cancelled, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context);
}
