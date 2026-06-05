// Decompiled with JetBrains decompiler
// Type: Inventor.WebView
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>WebView Object.</summary>
[Guid("CCEBC8A5-7171-47B6-B9DC-067DAC0C79E7")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface WebView
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  Application Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that makes this web view the active one.</summary>
  /// <returns />
  [DispId(50455041)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Activate();

  /// <summary>Read-write property that gets and set the caption of web view.</summary>
  [DispId(50455042)]
  string Caption { [DispId(50455042), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50455042), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Method that close the web view.</summary>
  /// <returns />
  [DispId(50455046)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Close();

  /// <summary>Gets either control identifier or the internal identifier depending on whether this browser pane is a ActiveX control identifier or an Inventor tree browser.</summary>
  [DispId(50455052)]
  string InternalName { [DispId(50455052), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Read-write property that gets and sets the height of the web view.</summary>
  [DispId(50455043)]
  int Height { [DispId(50455043), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50455043), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the width of the web view.</summary>
  [DispId(50455048)]
  int Width { [DispId(50455048), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50455048), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Returns the HWND.</summary>
  [DispId(50455044)]
  int HWND { [DispId(50455044), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets the left edge of the web view window.</summary>
  [DispId(50455045)]
  int Left { [DispId(50455045), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50455045), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the top of the web view window.</summary>
  [DispId(50455049)]
  int Top { [DispId(50455049), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50455049), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that moves this web view window.</summary>
  /// <param name="Top">
  ///     <summary />
  /// </param>
  /// <param name="Left">
  ///     <summary />
  /// </param>
  /// <param name="Height">
  ///     <summary />
  /// </param>
  /// <param name="Width">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50455050)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Move([In] int Top, [In] int Left, [In] int Height, [In] int Width);

  /// <summary>Method that start an action onto the web view.</summary>
  /// <param name="ActionType">
  ///     <summary />
  /// </param>
  /// <param name="ActionData">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50455054)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void StartAction([MarshalAs(UnmanagedType.BStr), In] string ActionType, [MarshalAs(UnmanagedType.Struct), In, Optional] object ActionData);

  /// <summary>Method that navigates to the url in the web view.</summary>
  /// <param name="Url">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50455047)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Navigate([MarshalAs(UnmanagedType.BStr)] string Url);

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Read-write property that gets and sets the web view window state.</summary>
  [DispId(50455051)]
  WindowsSizeEnum WindowState { [DispId(50455051), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50455051), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets the visibility of this web view.</summary>
  [DispId(50455053)]
  bool Visible { [DispId(50455053), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50455053), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the icon of the web view.</summary>
  [ComAliasName("stdole.IPictureDisp")]
  [DispId(50455055)]
  stdole.IPictureDisp Icon { [DispId(50455055), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: ComAliasName("stdole.IPictureDisp"), MarshalAs(UnmanagedType.Interface)] get; [DispId(50455055), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: ComAliasName("stdole.IPictureDisp"), MarshalAs(UnmanagedType.Interface), In] set; }

  [DispId(50455056)]
  ViewTab ViewTab { [DispId(50455056), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
