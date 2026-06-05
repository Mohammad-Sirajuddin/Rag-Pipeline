// Decompiled with JetBrains decompiler
// Type: Inventor.ViewTabGroup
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>ViewTabGroup object.</summary>
[Guid("31DCD4B7-0F5C-41B9-B51A-0337BC25BC79")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ViewTabGroup
{
  /// <summary>Read-only property that returns the root Application object.</summary>
  [DispId(50468353)]
  object Application { [DispId(50468353), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that closes this ViewTabGroup.</summary>
  /// <returns />
  [DispId(50468354)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Close();

  /// <summary>Read-only property that returns the number of view tabs in this view tab group.</summary>
  [DispId(50468355)]
  int Count { [DispId(50468355), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the ViewFrame this view tab Group is located in.</summary>
  [DispId(50468356)]
  ViewFrame ViewFrame { [DispId(50468356), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50468357)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ViewTab get_Item([In] int Index);

  /// <summary>Method that moves the current ViewTabGroup to another ViewTabGroup. The ViewTabGroup the current ViewTabGroup moves into will be returned.</summary>
  /// <param name="TargetViewTab">
  ///     <summary>Input ViewTab object that specifies the target ViewTab.</summary>
  /// </param>
  /// <param name="DockingState">
  ///     <summary>Input DockingStateEnum value that specifies the docking state of the current ViewTabGroup. Valid values for this argument are: kDockLeft and kDockRight.</summary>
  /// </param>
  /// <returns />
  [DispId(50468358)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ViewTabGroup MoveToGroup([MarshalAs(UnmanagedType.Interface), In] ViewTab TargetViewTab, [In] DockingStateEnum DockingState);

  /// <summary>Method that moves current ViewTabGroup to a new ViewFrame.</summary>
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
  /// <returns />
  [DispId(50468359)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ViewFrame MoveToNewViewFrame(
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ViewFrameWidth,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ViewFrameHeight,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ViewFrameLeft,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ViewFrameTop);

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
