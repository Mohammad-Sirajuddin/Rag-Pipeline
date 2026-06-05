// Decompiled with JetBrains decompiler
// Type: Inventor.DockableWindow
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>A DockableWindow object represents a window that can be docked on to the Inventor application window by the user.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("3A32960B-A64E-4257-B24F-240C7E68C065")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface DockableWindow
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the string that uniquely identifies the client. This is the CLSID of the AddIn in a string form, e.g. '{C9A6C580-3817-11D0-BE4E-080036E87B02}'.</summary>
  [DispId(50433281)]
  string ClientId { [DispId(50433281), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the control associated with the pane. This property returns Nothing if the pane contains a dialog and not a control.</summary>
  [DispId(50433282)]
  object Control { [DispId(50433282), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Read-write property that gets and sets the bit-mask that specifies the docking positions to disallow.</summary>
  [DispId(50433283)]
  DockingStateEnum DisabledDockingStates { [DispId(50433283), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50433283), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50433284)]
  DockingStateEnum DockingState { [DispId(50433284), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50433284), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the current height of the window.</summary>
  [DispId(50433285)]
  int Height { [DispId(50433285), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50433285), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the handle of the dockable window.</summary>
  [DispId(50433286)]
  int HWND { [DispId(50433286), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the unique internal name of the window.</summary>
  [DispId(50433287)]
  string InternalName { [DispId(50433287), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the distance between the left edge of the screen and left edge of the window.</summary>
  [DispId(50433288)]
  int Left { [DispId(50433288), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent UserInterfaceManager object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  UserInterfaceManager Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50433289)]
  string Title { [DispId(50433289), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50433289), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets and sets the caption of the window.</summary>
  [DispId(50433300)]
  string Caption { [DispId(50433300), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50433300), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(50433301)]
  bool ShowTitleBar { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50433301), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50433301), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the distance between the top of the screen and top of the window.</summary>
  [DispId(50433290)]
  int Top { [DispId(50433290), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets whether the window is currently visible.</summary>
  [DispId(50433291)]
  bool Visible { [DispId(50433291), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50433291), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50433307)]
  bool UserClosed { [DispId(50433307), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the current width of the window.</summary>
  [DispId(50433292)]
  int Width { [DispId(50433292), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50433292), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that adds a dialog or a control to the dockable window. Currently, you can only add a single child to a dockable window. So this method returns a failure if the dockable window already has a child. It is the responsibility of the client to destroy the dialog/control as and when appropriate.</summary>
  /// <param name="Identifier">
  ///     <summary>Input Variant that specifies the dialog or control. This can either be the HWND of a dialog/window, or the ProgID of a control or the GUID of the control as a string (including the braces "{ }"). The ProgID/GUID can be that of an ActiveX or a .NET user control.</summary>
  /// </param>
  /// <returns />
  [DispId(50433293)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AddChild([MarshalAs(UnmanagedType.Struct), In] object Identifier);

  /// <summary>Method that empties the contents of the dockable window (i.e. removes any children of the window). This does not destroy the child dialog/controls; it is the responsibility of the client to destroy them.</summary>
  /// <returns />
  [DispId(50433294)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Clear();

  /// <summary>Method that deletes the DockableWindow. This does not destroy the child dialog/controls; it is the responsibility of the client to destroy them.</summary>
  /// <returns />
  [DispId(50433295)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  [DispId(50433303)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete2([In] bool SaveCurrentStates = false);

  /// <summary>Method that repositions and resizes the window. If the window is docked, calling this method automatically undocks the window and honors the input values.</summary>
  /// <param name="Top">
  ///     <summary>Input Long that specifies the distance between the top of the screen and top of the window.</summary>
  /// </param>
  /// <param name="Left">
  ///     <summary>Input Long that specifies the distance between the left edge of the screen and left edge of the window.</summary>
  /// </param>
  /// <param name="Height">
  ///     <summary>Input Long that specifies the height of the window.</summary>
  /// </param>
  /// <param name="Width">
  ///     <summary>Input Long that specifies the width of the window.</summary>
  /// </param>
  /// <returns />
  [DispId(50433296)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Move([In] int Top, [In] int Left, [In] int Height, [In] int Width);

  /// <summary>Method that sets the minimum size that the user can resize the window to.</summary>
  /// <param name="Height">
  ///     <summary>Input Long that specifies the minimum height for the window.</summary>
  /// </param>
  /// <param name="Width">
  ///     <summary>Input Long that specifies the minimum width for the window.</summary>
  /// </param>
  /// <returns />
  [DispId(50433297)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetMinimumSize([In] int Height, [In] int Width);

  /// <summary>Property that returns whether size, position and docking states of this window have previously been customized and remembered by Inventor. If this property returns True, the size, position and docking states should not be initialized by the creating application so that the last known values are re-applied.</summary>
  [DispId(50433298)]
  bool IsCustomized { [DispId(50433298), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the button control automatically created by Inventor to control the visibility of the dockable window.</summary>
  [DispId(50433299)]
  ControlDefinition VisibilityControl { [DispId(50433299), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets whether to display the visibility check box in the User Interface dropdown in the View tab | Windows panel.</summary>
  [DispId(50433302)]
  bool ShowVisibilityCheckBox { [DispId(50433302), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50433302), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to disable close button.</summary>
  [DispId(50433304)]
  bool DisableCloseButton { [DispId(50433304), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50433304), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that gets the docking state of the dockable window.</summary>
  /// <param name="DockingState">
  ///     <summary>Output DockingStateEnum value that indicates the docking state.</summary>
  /// </param>
  /// <param name="DockToObject">
  ///     <summary>Output object to indicate where the browser pane docks to. This returns Nothing if the DockingState returns  kFloat.</summary>
  /// </param>
  /// <returns />
  [DispId(50433305)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetDockingState(out DockingStateEnum DockingState, [MarshalAs(UnmanagedType.IDispatch)] out object DockToObject);

  /// <summary>Method that set the docking state of&amp;nbsp;the window.</summary>
  /// <param name="DockingState">
  ///     <summary>Input DockingStateEnum value that specifies the docking state.</summary>
  /// </param>
  /// <param name="DockToObject">
  ///     <summary>Optional input object to specify where the dockable window docks to. If the DockingState is specified as  kFloat  then this argument is ignored.</summary>
  /// </param>
  /// <returns />
  [DispId(50433306)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetDockingState([In] DockingStateEnum DockingState, [MarshalAs(UnmanagedType.Struct), In, Optional] object DockToObject);
}
