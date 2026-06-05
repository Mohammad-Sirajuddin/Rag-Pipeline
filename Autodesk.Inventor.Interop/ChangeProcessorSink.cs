// Decompiled with JetBrains decompiler
// Type: Inventor.ChangeProcessorSink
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
[Guid("5BAB1E1A-F66B-4021-A008-A16E939CA863")]
[ComImport]
public interface ChangeProcessorSink
{
  [DispId(50389681)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnExecute([MarshalAs(UnmanagedType.Interface), In] _Document Document, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context, [In, Out] ref bool Succeeded);

  [DispId(50389682)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnReadFromScript([MarshalAs(UnmanagedType.Interface), In] _Document Document, [MarshalAs(UnmanagedType.BStr), In] string Inputs, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context);

  [DispId(50389683)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnWriteToScript([MarshalAs(UnmanagedType.Interface), In] _Document Document, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context, [MarshalAs(UnmanagedType.BStr)] out string ResultInputs);

  [DispId(50389684)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnTerminate();
}
