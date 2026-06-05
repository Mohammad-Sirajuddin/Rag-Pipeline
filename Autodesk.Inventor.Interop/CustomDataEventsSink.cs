// Decompiled with JetBrains decompiler
// Type: Inventor.CustomDataEventsSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("C59649BA-7BE5-42DD-8839-625556A813F0")]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface CustomDataEventsSink
{
  [DispId(50462849)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnRequestCustomData([MarshalAs(UnmanagedType.Interface), In] NameValueMap Context, [MarshalAs(UnmanagedType.Interface)] out NameValueMap CustomData);

  [DispId(50462850)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnExecuteCustomAction([MarshalAs(UnmanagedType.Interface), In] NameValueMap Context, [MarshalAs(UnmanagedType.Interface), In] NameValueMap CustomData);
}
