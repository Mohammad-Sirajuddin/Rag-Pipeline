// Decompiled with JetBrains decompiler
// Type: Inventor.ViewFrame
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>ViewFrame Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("8FF3C443-5B60-466B-A537-2B867F01A09A")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ViewFrame
{
  /// <summary>Read-only property that returns the root Application object.</summary>
  [DispId(50466817)]
  Application Application { [DispId(50466817), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  Application Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property returning kViewFrameObject indicating this object’s type.</summary>
  [DispId(50465038)]
  ObjectTypeEnum Type { [DispId(50465038), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that tiles the views in the view frame window.</summary>
  /// <param name="Value">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50465025)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Arrange([In] ViewTileTypeEnum Value = ViewTileTypeEnum.kArrangeViewTileType);

  /// <summary>Method that restores the previous layout for this view frame window.</summary>
  /// <returns />
  [DispId(50465036)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RestorePreviousLayout();

  /// <summary>Method that closes this view frame.</summary>
  /// <returns />
  [DispId(50465026)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Close();

  /// <summary>Method that closes this view frame. Close a ViewFrame may cause documents to close, use the argument to specify the documents to save if necessary. This does nothing if try to close the default ViewFrame.</summary>
  /// <param name="SaveDocuments">
  ///     <summary>Optional input Boolean value to specify whether to save the documents.</summary>
  /// </param>
  /// <param name="DocumentsToSave">
  ///     <summary>Optional input ObjectCollection including the documents to save.  This is ignored if the SaveDocuments is specified as False. If the SaveDocuments is set to True and this is not specified then all the documents being closed in this ViewFrame will be saved.</summary>
  /// </param>
  /// <returns />
  [DispId(50465039)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Close2([In] bool SaveDocuments = false, [MarshalAs(UnmanagedType.Struct), In, Optional] object DocumentsToSave);

  /// <summary>Read-only property that returns the view tabs that are located in this view frame.</summary>
  [DispId(50465027)]
  ViewTabsEnumerator ViewTabs { [DispId(50465027), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the ViewTabGroupsEnumerator collection object.</summary>
  [DispId(50465028)]
  ViewTabGroupsEnumerator ViewTabGroups { [DispId(50465028), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns whether this view frame is the default one.</summary>
  [DispId(50465029)]
  bool IsDefault { [DispId(50465029), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the caption of this view frame.</summary>
  [DispId(50465030)]
  string Caption { [DispId(50465030), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Read-only property that returns the distance between the top edge of the screen and top edge of the view frame.</summary>
  [DispId(50465031)]
  int Top { [DispId(50465031), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the distance between the left edge of the screen and left edge of the view frame.</summary>
  [DispId(50465032)]
  int Left { [DispId(50465032), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets the height of the view frame.</summary>
  [DispId(50465033)]
  int Height { [DispId(50465033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50465033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the width of the view frame.</summary>
  [DispId(50465034)]
  int Width { [DispId(50465034), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50465034), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50465035)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Move([In] ref int Top, [In] ref int Left, [In] ref int Height, [In] ref int Width);

  /// <summary>Read-write property that gets and sets the window state of this view frame.</summary>
  [DispId(50465037)]
  WindowsSizeEnum WindowState { [DispId(50465037), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50465037), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
