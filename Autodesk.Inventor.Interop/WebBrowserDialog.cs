// Decompiled with JetBrains decompiler
// Type: Inventor.WebBrowserDialog
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>WebBrowserDialog Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("42ACC897-4782-4BB7-9F3F-1C3167372D3D")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface WebBrowserDialog
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  Application Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that deletes this web browser dialog.</summary>
  /// <returns />
  [DispId(50455297)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Read-write property that gets and sets a bit-mask defining the disabled window states of this web browser dialog.</summary>
  [DispId(50455298)]
  WindowsSizeEnum DisabledWindowState { [DispId(50455298), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50455298), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the height of this web browser dialog.</summary>
  [DispId(50455299)]
  int Height { [DispId(50455299), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50455299), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that returns the HWND of this web browser dialog.</summary>
  [DispId(50455300)]
  int HWND { [DispId(50455300), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the internal name of the web browser dialog.</summary>
  [DispId(50455301)]
  string InternalName { [DispId(50455301), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Read-write property that gets and sets the left edge of this web browser dialog.</summary>
  [DispId(50455302)]
  int Left { [DispId(50455302), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50455302), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that returns whether this dialog is modal dialog or not.</summary>
  [DispId(50455303)]
  bool Modal { [DispId(50455303), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that moves this web browser dialog.</summary>
  /// <param name="Top">
  ///     <summary>Input Long that specifies the distance between the top of the screen and top of the dialog.</summary>
  /// </param>
  /// <param name="Left">
  ///     <summary>Input Long that specifies the distance between the left edge of the screen and left edge of the window.</summary>
  /// </param>
  /// <param name="Height">
  ///     <summary>Input Long value that specifies the height of the dialog.</summary>
  /// </param>
  /// <param name="Width">
  ///     <summary>Input Long value that specifies the width of the dialog.</summary>
  /// </param>
  /// <returns />
  [DispId(50455304)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Move([In] int Top, [In] int Left, [In] int Height, [In] int Width);

  /// <summary>Method that navigates to a url in this web browser dialog.</summary>
  /// <param name="Url">
  ///     <summary>Input String value that specifies the url to navigate to.</summary>
  /// </param>
  /// <returns />
  [DispId(50455305)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Navigate([MarshalAs(UnmanagedType.BStr)] string Url);

  /// <summary>Method that refreshes the content in this web browser dialog.</summary>
  /// <returns />
  [DispId(50455306)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Refresh();

  /// <summary>Read-write property that gets and sets the title of this web browser dialog.</summary>
  [DispId(50455307)]
  string Title { [DispId(50455307), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50455307), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Read-write property that gets and sets the top edge of this web browser dialog.</summary>
  [DispId(50455308)]
  int Top { [DispId(50455308), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50455308), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets the visibility of this web browser dialog.</summary>
  [DispId(50455309)]
  bool Visible { [DispId(50455309), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50455309), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that gets the WebBrowserDialogEvents object.</summary>
  [DispId(50455310)]
  WebBrowserDialogEvents WebBrowserDialogEvents { [DispId(50455310), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets the width of this web browser dialog.</summary>
  [DispId(50455311)]
  int Width { [DispId(50455311), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50455311), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the window state of this web browser dialog.</summary>
  [DispId(50455312)]
  WindowsSizeEnum WindowState { [DispId(50455312), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50455312), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
