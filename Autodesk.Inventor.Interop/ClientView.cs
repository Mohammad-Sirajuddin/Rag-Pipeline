// Decompiled with JetBrains decompiler
// Type: Inventor.ClientView
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The ClientView object represents a view of the document/drawing sheet attached to a user-specified window handle. See the article in the overviews section.</summary>
[Guid("BCD3EFAF-0FEF-4AC1-8303-2A4BF18E96FC")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface ClientView
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ClientViews Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the document object this is a view of.</summary>
  [DispId(50368259)]
  object Document { [DispId(50368259), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the camera for the view.</summary>
  [DispId(50368258)]
  Camera Camera { [DispId(50368258), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Rendering mode of view (shaded, hidden, hidden line).</summary>
  [DispId(50368261)]
  DisplayModeEnum DisplayMode { [DispId(50368261), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50368261), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that closes out the graphics context for the view. The hWnd is not affected.</summary>
  /// <returns />
  [DispId(50368262)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Close();

  /// <summary>Method that redraws the view.</summary>
  /// <param name="Interactive">
  ///     <summary>Input Boolean that specifies the type of update to perform. Interactive update should be used when the user is dynamically modifying the view. During interactive update Autodesk Inventor takes steps to optimize the display in an attempt to achieve a higher frame rate. For example it will create simplified displays of parts and eliminate the display of small parts in assemblies. Setting the Interactive argument to True allows Autodesk Inventor to perform these optimizations. Setting this argument to False causes Autodesk Inventor to perform a complete rendering without any optimizations. Typically you will set the Interactive argument to True while the user is dynamically modifying the view (while the mouse button is down). A final update (When the mouse button is released) is performed with the Interactive argument set to False to get an accurate rendering.</summary>
  /// </param>
  /// <returns />
  [DispId(50368257)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Update([In] bool Interactive);

  /// <summary>Property that returns the hWnd (the handle assigned by Windows to the current window) of the view.</summary>
  [DispId(50368263)]
  int HWND { [DispId(50368263), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50368264)]
  bool BackgroundDisplay { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50368264), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50368264), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50368265)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Animate([MarshalAs(UnmanagedType.Interface), In] Matrix TargetTransform, [In] int NumberOfTransitions);

  /// <summary>Method that returns the extents of the client view within its assigned hWnd.</summary>
  /// <param name="Top">
  ///     <summary>Output Long that specifies the top of the client view.</summary>
  /// </param>
  /// <param name="Left">
  ///     <summary>Output Long that specifies the left position of the client view.</summary>
  /// </param>
  /// <param name="Width">
  ///     <summary>Output Long that specifies the width of the client view.</summary>
  /// </param>
  /// <param name="Height">
  ///     <summary>Output Long that specifies the height of the client view.</summary>
  /// </param>
  /// <returns />
  [DispId(50368266)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetSubsetExtents(out int Top, out int Left, out int Width, out int Height);

  /// <summary>Gets and sets the ground shadow setting on the view!/s window.</summary>
  [DispId(50368267)]
  GroundShadowEnum GroundShadow { [DispId(50368267), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50368267), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50368268)]
  double DisplayScaleFactor { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50368268), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50368268), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
