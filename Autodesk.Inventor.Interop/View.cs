// Decompiled with JetBrains decompiler
// Type: Inventor.View
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The View object represents a view in a document.</summary>
[Guid("70109AA3-63C1-11D2-B78B-0060B0EC020B")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[DefaultMember("Type")]
[ComImport]
public interface View
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent &lt;link Inventor::Document, Document&gt; object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  _Document Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the &lt;link Inventor::Document, Document&gt; the view is associated with.</summary>
  [DispId(50332673 /*0x03000401*/)]
  _Document Document { [DispId(50332673 /*0x03000401*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that causes this view to become the active view (i.e. receive user-focus).</summary>
  /// <returns />
  [DispId(50332674 /*0x03000402*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Activate();

  /// <summary>Method that closes the view. If only one view exists for a document and the Close method is called it will also cause the Document to close.</summary>
  /// <returns />
  [DispId(50332675 /*0x03000403*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Close();

  /// <summary>Method that causes the view to update. In some cases, changes made to a model or to the view will not immediately be shown in the view and the Update method must be called to cause the view to refresh.</summary>
  /// <returns />
  [DispId(50332676 /*0x03000404*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Update();

  /// <summary>Method that fits all of the contents of the document within the view. Can optionally cause the display of the view to be updated.</summary>
  /// <param name="DoUpdate">
  ///     <summary>Input Boolean that specifies whether to update the view after the document contents have been fitted into it. The default is to perform the update.</summary>
  /// </param>
  /// <returns />
  [DispId(50332677 /*0x03000405*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Fit([In] bool DoUpdate = true);

  /// <summary>Property that returns a Camera object which contains the information that defines the current contents of the view.</summary>
  [DispId(50332686 /*0x0300040E*/)]
  Camera Camera { [DispId(50332686 /*0x0300040E*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets/Sets the caption on this View's window.</summary>
  [DispId(50332680 /*0x03000408*/)]
  string Caption { [DispId(50332680 /*0x03000408*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50332680 /*0x03000408*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Method that returns the current size and position of the view's window.</summary>
  /// <param name="Top">
  ///     <summary>Output Long that contains the position of the top edge of the window (including the entire frame of the window). The value returned is in pixels relative to screen space.</summary>
  /// </param>
  /// <param name="Left">
  ///     <summary>Output Long that contains the position of the left edge of the window (including the entire frame of the window). The value returned is in pixels relative to screen space.</summary>
  /// </param>
  /// <param name="Height">
  ///     <summary>Output Long that contains the height of the window (including the entire frame of the window). The value returned is in pixels.</summary>
  /// </param>
  /// <param name="Width">
  ///     <summary>Output Long that contains the width of the window (including the entire frame of the window). The value returned is in pixels.</summary>
  /// </param>
  /// <returns />
  [DispId(50332681 /*0x03000409*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetWindowExtents(out int Top, out int Left, out int Height, out int Width);

  /// <summary>Method that saves the view as a bitmap.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String value that specifies the full filename of the file to which to save the view.</summary>
  /// </param>
  /// <param name="Width">
  ///     <summary>Input Long that specifies the width of the view.</summary>
  /// </param>
  /// <param name="Height">
  ///     <summary>Input Long that specifies the height of the view.</summary>
  /// </param>
  /// <returns />
  [DispId(50332697)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SaveAsBitmap([MarshalAs(UnmanagedType.BStr), In] string FullFileName, [In] int Width, [In] int Height);

  /// <summary>Gets/Sets the visibility of this View.</summary>
  [DispId(50332682 /*0x0300040A*/)]
  bool Visible { [DispId(50332682 /*0x0300040A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332682 /*0x0300040A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the Display Mode on this View's window.</summary>
  [DispId(50332685 /*0x0300040D*/)]
  DisplayModeEnum DisplayMode { [DispId(50332685 /*0x0300040D*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332685 /*0x0300040D*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the hWnd for the window. This provides convenient access to the window's hWnd. Having the hWnd allows you to use various Windows API calls with the window.</summary>
  [DispId(50332687 /*0x0300040F*/)]
  int HWND { [DispId(50332687 /*0x0300040F*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332688 /*0x03000410*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _GraphicsCollectionStart([In] int maxFrames);

  [DispId(50332689)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _GraphicsCollectionEndDump([MarshalAs(UnmanagedType.BStr), In] string action, [MarshalAs(UnmanagedType.BStr), In] string FilePath);

  /// <summary>Gets/Sets the distance between the top of the view window and top of the frame window.</summary>
  [DispId(50332690)]
  int Top { [DispId(50332690), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332690), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the distance between the left edge of the view window and left edge of the frame window.</summary>
  [DispId(50332691)]
  int Left { [DispId(50332691), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332691), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the Height of the view window.</summary>
  [DispId(50332692)]
  int Height { [DispId(50332692), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332692), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the Width of the view window.</summary>
  [DispId(50332694)]
  int Width { [DispId(50332694), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332694), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets this windows state.</summary>
  [DispId(50332696)]
  WindowsSizeEnum WindowState { [DispId(50332696), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332696), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50332698)]
  GroundShadowEnum GroundShadow { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332698), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332698), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50332695)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Move([In] ref int Top, [In] ref int Left, [In] ref int Height, [In] ref int Width);

  [DispId(50332699)]
  bool ViewCubeEnabled { [DispId(50332699), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(50332699), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332700)]
  bool SteeringWheelEnabled { [DispId(50332700), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332700), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332701)]
  bool NavigationBarEnabled { [DispId(50332701), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332701), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display the ground plane.</summary>
  [DispId(50332703)]
  bool ShowGroundPlane { [DispId(50332703), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332703), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display ground reflections.</summary>
  [DispId(50332704 /*0x03000420*/)]
  bool ShowGroundReflections { [DispId(50332704 /*0x03000420*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332704 /*0x03000420*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that sets the view to the default view of the model.</summary>
  /// <returns />
  [DispId(50332705)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GoHome();

  /// <summary>Method that resets the front view to the factory default.</summary>
  /// <returns />
  [DispId(50332706)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ResetFront();

  /// <summary>Method that sets the current view as the front view.</summary>
  /// <returns />
  [DispId(50332707)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetCurrentAsFront();

  /// <summary>Method that sets the current view as the top view.</summary>
  /// <returns />
  [DispId(50332708)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetCurrentAsTop();

  /// <summary>Method that sets the current view as the home view.</summary>
  /// <param name="FitToView">
  ///     <summary>Optional input Boolean that specifies whether to set the view extent as "view all" (fit to view) or to the extent of the model that currently fills the view (fixed distance).</summary>
  /// </param>
  /// <returns />
  [DispId(50332709)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetCurrentAsHome([In] bool FitToView = true);

  /// <summary>Gets and sets whether to display ambient shadows.</summary>
  [DispId(50332710)]
  bool ShowAmbientShadows { [DispId(50332710), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332710), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display ground shadows.</summary>
  [DispId(50332711)]
  bool ShowGroundShadows { [DispId(50332711), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332711), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display object shadows.</summary>
  [DispId(50332712)]
  bool ShowObjectShadows { [DispId(50332712), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332712), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to enable ray tracing for the view.</summary>
  [DispId(50332713)]
  bool RayTracing { [DispId(50332713), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332713), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the quality used when ray tracing is enabled.</summary>
  [DispId(50332714)]
  RayTracingQualityEnum RayTracingQuality { [DispId(50332714), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332714), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to turn textures on.</summary>
  [DispId(50332715)]
  bool AreTexturesOn { [DispId(50332715), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332715), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that saves the view with ray tracing on as a bitmap in one of the following types: bmp, jpg, png, tiff, and gif.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String value that specifies the full filename of the file to which to save the view.  The extension of this filename controls the type of file that’s created.  Valid extensions are bmp, jpg, png, tiff, and gif.</summary>
  /// </param>
  /// <returns />
  [DispId(50332716)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SaveAsBitmapWithRayTracing([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Gets and sets whether the current ray tracing process is paused. If this property returns true then set it to false will continue the current ray tracing.</summary>
  [DispId(50332717)]
  bool IsRayTracingPaused { [DispId(50332717), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332717), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the progress in percentage of the ray tracing process.</summary>
  [DispId(50332718)]
  double RayTracingProgress { [DispId(50332718), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332719)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _GraphicsFrameRate([In] int iteration, [In] int frames, [In] int frameRateType, [MarshalAs(UnmanagedType.BStr), In] string FilePath);

  /// <summary>Method that saves the view as a bitmap with more options. The width and height arguments define the aspect ratio and the number of pixels in the output image. The Options argument allow you to define more effects for the bitmap.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String value that specifies the full filename of the file to which to save the view.  The extension of this filename controls the type of file that’s created.  Valid extensions are bmp, jpg, png, tiff, and gif.</summary>
  /// </param>
  /// <param name="Width">
  ///     <summary>Input Long that specifies the width of the view.  A value of 0 will use the current width of the view.</summary>
  /// </param>
  /// <param name="Height">
  ///     <summary>Input Long that specifies the height of the view.  A value of 0 will use the current height of the view.</summary>
  /// </param>
  /// <param name="Options">
  ///                 <summary>Input NameValueMap that specifies more options to create the bitmap. The valid values for the options are: NameValue TypeDescription
  /// TransparentBackgroundBooleanSpecifies whether the saved bitmap will have transparent background. If not specified this will default to False. </summary>
  ///             </param>
  /// <returns />
  [DispId(50332720 /*0x03000430*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SaveAsBitmapWithOptions([MarshalAs(UnmanagedType.BStr), In] string FullFileName, [In] int Width, [In] int Height, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Options);

  /// <summary>Read-only property that returns the ViewFrame this view is located in.</summary>
  [DispId(50332721)]
  ViewFrame ViewFrame { [DispId(50332721), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the ViewTab of this view.</summary>
  [DispId(50332722)]
  ViewTab ViewTab { [DispId(50332722), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that starts a rendering rate record for the graphics window.</summary>
  /// <returns />
  [DispId(50332723)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void StartRenderingRateRecord();

  /// <summary>Method that stops the rendering rate record for the graphics window and gets the results.</summary>
  /// <param name="frames">
  ///     <summary>Output Long value that indicates the count of the frame increases.</summary>
  /// </param>
  /// <param name="ElapsedTime">
  ///     <summary>Output Double value that indicates the elapsed time for frames change.</summary>
  /// </param>
  /// <returns />
  [DispId(50332724)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void StopRenderingRateRecord(out int frames, out double ElapsedTime);

  /// <summary>Read-write property that gets and sets whether the noise reduction is enabled or not when ray tracing is enabled.</summary>
  [DispId(50332725)]
  bool NoiseReductionEnabled { [DispId(50332725), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332725), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
