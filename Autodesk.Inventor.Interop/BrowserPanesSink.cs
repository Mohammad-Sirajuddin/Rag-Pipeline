// Decompiled with JetBrains decompiler
// Type: Inventor.BrowserPanesSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[Guid("B159D948-7FC9-4D48-B482-FC7FD152AFCA")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface BrowserPanesSink
{
  [DispId(50387713)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnBrowserNodeActivate(
    [MarshalAs(UnmanagedType.IDispatch), In] object BrowserNodeDefinition,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50387714)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnBrowserNodeGetDisplayObjects(
    [MarshalAs(UnmanagedType.IDispatch), In] object BrowserNodeDefinition,
    [MarshalAs(UnmanagedType.Interface)] out ObjectCollection Objects,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50387715)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnBrowserNodeLabelEdit(
    [MarshalAs(UnmanagedType.IDispatch), In] object BrowserNodeDefinition,
    [MarshalAs(UnmanagedType.BStr), In] string NewLabel,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50387716)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnBrowserNodeDeleteEntry(
    [MarshalAs(UnmanagedType.IDispatch), In] object BrowserNodeDefinition,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50387717)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnBrowserNodesReorder(
    [MarshalAs(UnmanagedType.Interface), In] BrowserPane BrowserPane,
    [MarshalAs(UnmanagedType.Interface), In] BrowserNodesEnumerator DragNodes,
    [MarshalAs(UnmanagedType.Interface), In] BrowserNode TargetNode,
    [In] InsertionLocationTypeEnum eInsertionLoactionType,
    [In] EventTimingEnum BeforeOrAfter,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);
}
