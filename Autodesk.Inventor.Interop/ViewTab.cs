// Decompiled with JetBrains decompiler
// Type: Inventor.ViewTab
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>ViewTab Object.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("BB8BE6D3-9EFE-4CCD-8217-865907BA0545")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface ViewTab
{
  /// <summary>Read-only property that returns the root Application object.</summary>
  [DispId(50468097)]
  object Application { [DispId(50468097), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that closes this ViewTab.</summary>
  /// <returns />
  [DispId(50468098)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Close();

  /// <summary>Read-only property that returns the View or WebView this view tab is associated with.</summary>
  [DispId(50468099)]
  object View { [DispId(50468099), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Read-only property that returns the ViewFrame this view tab is located in.</summary>
  [DispId(50468100)]
  ViewFrame ViewFrame { [DispId(50468100), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the ViewTabGroup this view tab is located in. This returns Nothing if the ViewTab is not grouped.</summary>
  [DispId(50468101)]
  ViewTabGroup ViewTabGroup { [DispId(50468101), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that moves the current view tab to a ViewTabGroup. The ViewTabGroup the current ViewTab moves into will be returned.</summary>
  /// <param name="CreateNewGroup">
  ///     <summary>Input Boolean value that specifies whether to move  the current ViewTab to a newly created ViewTabGroup or an existing ViewTabGroup. If set this as True then a new ViewTabGroup containing this ViewTab will be created. If this is set to False current ViewTab will be moved to an existing ViewTabGroup that contains the TargetViewTab.</summary>
  /// </param>
  /// <param name="TargetViewTab">
  ///     <summary>Input ViewTab object that specifies the target ViewTab.</summary>
  /// </param>
  /// <param name="DockingState">
  ///     <summary>Input DockingStateEnum value that specifies the docking state of the current ViewTab. If the CreateNewGroup is set to True then the current ViewTab will be docked to the location against the TargetViewTab’s group, valid values for this argument are: kDockBottom, kDockTop, kDockLeft and kDockRight. If the CreateNewGroup is set to False, then the current ViewTab will be moved to the left or right side of the TargetViewTab, so valid values for this argument are: kDockLeft and kDockRight.</summary>
  /// </param>
  /// <param name="AdditionalViewTabs">
  ///     <summary>Optional  input ObjectCollection object containing ViewTab objects as additional view tabs to move to the group with current ViewTab.</summary>
  /// </param>
  /// <returns />
  [DispId(50468102)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ViewTabGroup MoveToGroup(
    [In] bool CreateNewGroup,
    [MarshalAs(UnmanagedType.Interface), In] ViewTab TargetViewTab,
    [In] DockingStateEnum DockingState,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object AdditionalViewTabs);

  /// <summary>Method that moves current ViewTab to a new ViewFrame.</summary>
  /// <param name="ViewFrameWidth">
  ///     <summary>Optioanl input Long value that specifies the width of the new ViewFrame.</summary>
  /// </param>
  /// <param name="ViewFrameHeight">
  ///     <summary>Optioanl input Long value that specifies the height of the new ViewFrame.</summary>
  /// </param>
  /// <param name="ViewFrameLeft">
  ///     <summary>Optioanl input Long value that specifies the left of the new ViewFrame.</summary>
  /// </param>
  /// <param name="ViewFrameTop">
  ///     <summary>Optioanl input Long value that specifies the top of the new ViewFrame.</summary>
  /// </param>
  /// <param name="AdditionalViewTabs">
  ///     <summary>Optional  input ObjectCollection object containing ViewTab objects as additional view tabs to move to the ViewFrame with current ViewTab.</summary>
  /// </param>
  /// <returns />
  [DispId(50468103)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ViewFrame MoveToNewViewFrame(
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ViewFrameWidth,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ViewFrameHeight,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ViewFrameLeft,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ViewFrameTop,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object AdditionalViewTabs);

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
