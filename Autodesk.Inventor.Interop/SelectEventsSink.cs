// Decompiled with JetBrains decompiler
// Type: Inventor.SelectEventsSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("2E19A8EE-1E70-4AE4-8C1E-06DAE3BBABB2")]
[ComImport]
public interface SelectEventsSink
{
  [DispId(50353537)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnPreSelect(
    [MarshalAs(UnmanagedType.IDispatch), In, Out] ref object PreSelectEntity,
    out bool DoHighlight,
    [MarshalAs(UnmanagedType.Interface), In, Out] ref ObjectCollection MorePreSelectEntities,
    [In] SelectionDeviceEnum SelectionDevice,
    [MarshalAs(UnmanagedType.Interface), In] Point ModelPosition,
    [MarshalAs(UnmanagedType.Interface), In] Point2d ViewPosition,
    [MarshalAs(UnmanagedType.Interface), In] View View);

  [DispId(50353538)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnPreSelectMouseMove(
    [MarshalAs(UnmanagedType.IDispatch), In] object PreSelectEntity,
    [MarshalAs(UnmanagedType.Interface), In] Point ModelPosition,
    [MarshalAs(UnmanagedType.Interface), In] Point2d ViewPosition,
    [MarshalAs(UnmanagedType.Interface), In] View View);

  [DispId(50353539)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnStopPreSelect([MarshalAs(UnmanagedType.Interface), In] Point ModelPosition, [MarshalAs(UnmanagedType.Interface), In] Point2d ViewPosition, [MarshalAs(UnmanagedType.Interface), In] View View);

  [DispId(50353540)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnSelect(
    [MarshalAs(UnmanagedType.Interface), In] ObjectsEnumerator JustSelectedEntities,
    [In] SelectionDeviceEnum SelectionDevice,
    [MarshalAs(UnmanagedType.Interface), In] Point ModelPosition,
    [MarshalAs(UnmanagedType.Interface), In] Point2d ViewPosition,
    [MarshalAs(UnmanagedType.Interface), In] View View);

  [DispId(50353541)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnUnSelect(
    [MarshalAs(UnmanagedType.Interface), In] ObjectsEnumerator UnSelectedEntities,
    [In] SelectionDeviceEnum SelectionDevice,
    [MarshalAs(UnmanagedType.Interface), In] Point ModelPosition,
    [MarshalAs(UnmanagedType.Interface), In] Point2d ViewPosition,
    [MarshalAs(UnmanagedType.Interface), In] View View);
}
