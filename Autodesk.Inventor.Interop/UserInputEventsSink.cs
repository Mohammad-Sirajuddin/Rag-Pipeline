// Decompiled with JetBrains decompiler
// Type: Inventor.UserInputEventsSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[Guid("711F30CD-A00B-4015-93A8-397EC8F5A284")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface UserInputEventsSink
{
  [DispId(50340354)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnStartCommand([In] CommandIDEnum CommandID);

  [DispId(50340359)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnActivateCommand([MarshalAs(UnmanagedType.BStr), In] string CommandName, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context);

  [DispId(50340360)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnTerminateCommand([MarshalAs(UnmanagedType.BStr), In] string CommandName, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50340355)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnStopCommand([In] CommandIDEnum CommandID);

  [DispId(50340356)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnContextMenuOld(
    [In] SelectionDeviceEnum SelectionDevice,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap AdditionalInfo,
    [MarshalAs(UnmanagedType.Interface), In] CommandBar CommandBar);

  [DispId(50340357)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnDrag(
    [In] DragStateEnum DragState,
    [In] ShiftStateEnum ShiftKeys,
    [MarshalAs(UnmanagedType.Interface), In] Point ModelPosition,
    [MarshalAs(UnmanagedType.Interface), In] Point2d ViewPosition,
    [MarshalAs(UnmanagedType.Interface), In] View View,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap AdditionalInfo,
    out HandlingCodeEnum HandlingCode);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50340358)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnContextMenu(
    [In] SelectionDeviceEnum SelectionDevice,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap AdditionalInfo,
    [MarshalAs(UnmanagedType.Interface), In] CommandBar CommandBar);

  [DispId(50340361)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnDoubleClick(
    [MarshalAs(UnmanagedType.Interface), In] ObjectsEnumerator SelectedEntities,
    [In] SelectionDeviceEnum SelectionDevice,
    [In] MouseButtonEnum Button,
    [In] ShiftStateEnum ShiftKeys,
    [MarshalAs(UnmanagedType.Interface), In] Point ModelPosition,
    [MarshalAs(UnmanagedType.Interface), In] Point2d ViewPosition,
    [MarshalAs(UnmanagedType.Interface), In] View View,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap AdditionalInfo,
    out HandlingCodeEnum HandlingCode);

  [DispId(50340369)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnDeleteKeyUp(
    [MarshalAs(UnmanagedType.Interface), In] ObjectsEnumerator SelectedEntities,
    [In] SelectionDeviceEnum SelectionDevice,
    [MarshalAs(UnmanagedType.Interface), In] View View,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap AdditionalInfo,
    out HandlingCodeEnum HandlingCode);

  [DispId(50340362)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnPreSelect(
    [MarshalAs(UnmanagedType.IDispatch), In, Out] ref object PreSelectEntity,
    out bool DoHighlight,
    [MarshalAs(UnmanagedType.Interface), In, Out] ref ObjectCollection MorePreSelectEntities,
    [In] SelectionDeviceEnum SelectionDevice,
    [MarshalAs(UnmanagedType.Interface), In] Point ModelPosition,
    [MarshalAs(UnmanagedType.Interface), In] Point2d ViewPosition,
    [MarshalAs(UnmanagedType.Interface), In] View View);

  [DispId(50340363)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnStopPreSelect([MarshalAs(UnmanagedType.Interface), In] Point ModelPosition, [MarshalAs(UnmanagedType.Interface), In] Point2d ViewPosition, [MarshalAs(UnmanagedType.Interface), In] View View);

  [DispId(50340364)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnSelect(
    [MarshalAs(UnmanagedType.Interface), In] ObjectsEnumerator JustSelectedEntities,
    [MarshalAs(UnmanagedType.Interface), In, Out] ref ObjectCollection MoreSelectedEntities,
    [In] SelectionDeviceEnum SelectionDevice,
    [MarshalAs(UnmanagedType.Interface), In] Point ModelPosition,
    [MarshalAs(UnmanagedType.Interface), In] Point2d ViewPosition,
    [MarshalAs(UnmanagedType.Interface), In] View View);

  [DispId(50340365)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnUnSelect(
    [MarshalAs(UnmanagedType.Interface), In] ObjectsEnumerator UnSelectedEntities,
    [In] SelectionDeviceEnum SelectionDevice,
    [MarshalAs(UnmanagedType.Interface), In] Point ModelPosition,
    [MarshalAs(UnmanagedType.Interface), In] Point2d ViewPosition,
    [MarshalAs(UnmanagedType.Interface), In] View View);

  [DispId(50340366)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnRadialMarkingMenu(
    [MarshalAs(UnmanagedType.Interface), In] ObjectsEnumerator SelectedEntities,
    [In] SelectionDeviceEnum SelectionDevice,
    [MarshalAs(UnmanagedType.Interface), In] RadialMarkingMenu RadialMenu,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap AdditionalInfo);

  [DispId(50340367)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnLinearMarkingMenu(
    [MarshalAs(UnmanagedType.Interface), In] ObjectsEnumerator SelectedEntities,
    [In] SelectionDeviceEnum SelectionDevice,
    [MarshalAs(UnmanagedType.Interface), In] CommandControls LinearMenu,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap AdditionalInfo);

  [DispId(50340368)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnContextualMiniToolbar(
    [MarshalAs(UnmanagedType.Interface), In] ObjectsEnumerator SelectedEntities,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap DisplayedCommands,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap AdditionalInfo);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50340370)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnMarkTutorialCommand(
    [MarshalAs(UnmanagedType.BStr), In] string CommandID,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);
}
