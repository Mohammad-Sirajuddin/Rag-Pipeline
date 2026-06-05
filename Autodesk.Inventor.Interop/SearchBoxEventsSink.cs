// Decompiled with JetBrains decompiler
// Type: Inventor.SearchBoxEventsSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[Guid("E35E9F66-6F21-467A-A44B-D3CBD0920E8B")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface SearchBoxEventsSink
{
  [DispId(50462337)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnStartSearch(out HandlingCodeEnum HandlingCode);

  [DispId(50462338)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnEndSearch([MarshalAs(UnmanagedType.Interface), In] NameValueMap SearchResult, out HandlingCodeEnum HandlingCode);

  [DispId(50462339)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnStopSearch([MarshalAs(UnmanagedType.Interface), In] NameValueMap SearchResult, out HandlingCodeEnum HandlingCode);

  [DispId(50462340)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnClearSearch(out HandlingCodeEnum HandlingCode);
}
