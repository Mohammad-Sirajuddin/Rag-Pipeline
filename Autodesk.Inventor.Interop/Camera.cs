// Decompiled with JetBrains decompiler
// Type: Inventor.Camera
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The Camera defines the view of the model shown within the window.</summary>
[Guid("9C88D3AD-C3EB-11D3-B79E-0060B0F159EF")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[DefaultMember("Type")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface Camera
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent object of the camera.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets/Sets the type of orientation of the camera (Top, Iso, etc. or arbitrary).</summary>
  [DispId(50345482)]
  ViewOrientationTypeEnum ViewOrientationType { [DispId(50345482), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50345482), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50345473)]
  Matrix WorldToView { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50345473), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50345473), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  [DispId(50345474)]
  Matrix ViewToWorld { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50345474), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50345474), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the position of the observer's 'Eye' (View's center).</summary>
  [DispId(50345483)]
  Point Eye { [DispId(50345483), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50345483), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Method that fits all the contents of the Document into the view.</summary>
  /// <returns />
  [DispId(50345492)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Fit();

  /// <summary>Specifies the position of the Target point the observer's viewing in the scene (View's Z-axis).</summary>
  [DispId(50345484)]
  Point Target { [DispId(50345484), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50345484), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the vector defining what is 'up' for the observer.</summary>
  [DispId(50345485)]
  UnitVector UpVector { [DispId(50345485), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50345485), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Method that causes the changes made to the Camera object to be applied to the actual camera of the view. This will also cause the view to update.</summary>
  /// <returns />
  [DispId(50345481)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Apply();

  /// <summary>Method that applies the current camera to the View without transition.</summary>
  /// <returns />
  [DispId(50345493)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ApplyWithoutTransition();

  /// <summary>Gets/Sets a boolean flag indicating whether Perpspective viewing is on/off.</summary>
  [DispId(50345486)]
  bool Perspective { [DispId(50345486), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50345486), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that sets the current extents of the camera. The camera extents define the area within the model that is visible in the view. Setting the extents results in the camera zooming in or out. The Apply method of the camera must be called before any changes are shown in the view.</summary>
  /// <param name="Width">
  ///     <summary>Input Double that specifies the new width of the volume of the model to display within the view. For perspective views, the width is specified at the target point. The value is in centimeters.</summary>
  /// </param>
  /// <param name="Height">
  ///     <summary>Input Double that specifies the new height of the volume of the model to display within the view. For perspective views, the height is specified at the target point. The value is in centimeters.</summary>
  /// </param>
  /// <returns />
  [DispId(50345489)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetExtents([In] double Width, [In] double Height);

  /// <summary>Method that gets the current extents of the camera. The camera extents define the area within the model that is visible in the view.</summary>
  /// <param name="Width">
  ///     <summary>Output Double that is the current width of the volume of the model shown within the view. For perspective views, the width is determined at the target point. The value is in centimeters.</summary>
  /// </param>
  /// <param name="Height">
  ///     <summary>Output Double that is the current height of the volume of the model shown within the view. For perspective views, the height is determined at the target point. The value is in centimeters.</summary>
  /// </param>
  /// <returns />
  [DispId(50345490)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetExtents(out double Width, out double Height);

  /// <summary>Gets/Sets the Perspective Angle.</summary>
  [DispId(50345487)]
  double PerspectiveAngle { [DispId(50345487), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50345487), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that changes the view according mouse movement and view operation.</summary>
  /// <param name="FromPoint">
  ///     <summary>Input point that specifies the starting point from which to move the view.</summary>
  /// </param>
  /// <param name="ToPoint">
  ///     <summary>Input point that specifies the destination to which to move the view.</summary>
  /// </param>
  /// <param name="WheelDelta">
  ///     <summary>Input Long that specifies the number of clicks (to zoom in or out) that have been made with the center mouse wheel. The WheelDelta is for the middle button wheel on the mouse. We use that for zoom in/out. The WheelDelta should represent the number of clicks that have been made with the wheel.</summary>
  /// </param>
  /// <param name="ViewOperation">
  ///     <summary>Input constant that specifies the type of view operation (pan, rotate, or zoom).</summary>
  /// </param>
  /// <returns />
  [DispId(50345491)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ComputeWithMouseInput(
    [MarshalAs(UnmanagedType.Interface), In] Point2d FromPoint,
    [MarshalAs(UnmanagedType.Interface), In] Point2d ToPoint,
    [In] int WheelDelta,
    [In] ViewOperationTypeEnum ViewOperation);

  /// <summary>Method that converts a point in model space to the equivalent point on the view.</summary>
  /// <param name="ModelCoordinate">
  ///     <summary>Input model space point to convert to view space.</summary>
  /// </param>
  /// <returns />
  [DispId(50345494)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point2d ModelToViewSpace([MarshalAs(UnmanagedType.Interface), In] Point ModelCoordinate);

  /// <summary>Method that converts a point in view space to the equivalent point in the model.</summary>
  /// <param name="ViewCoordinate">
  ///     <summary>Input view point to convert to model space.</summary>
  /// </param>
  /// <returns />
  [DispId(50345495)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point ViewToModelSpace([MarshalAs(UnmanagedType.Interface), In] Point2d ViewCoordinate);

  /// <summary>Method that saves the current camera view to the specified file. The width and height arguments define the aspect ratio and the number of pixels in the output image.
  /// The CreateImage method is similar to this but instead of writing the image to a file it creates it in memory, which is more efficient than writing and reading if from disk if you need to use the image immediately.</summary>
  /// <param name="FullFileName">
  ///     <summary>The full filename (path and filename) of the bitmap to create.  The type of image file to create is implied based on the extension of the filename.  Valid extensions are bmp, jpg, png, tiff, and gif.</summary>
  /// </param>
  /// <param name="Width">
  ///     <summary>Specifies the number of horizontal pixels in the output image.</summary>
  /// </param>
  /// <param name="Height">
  ///     <summary>Specifies the number of vertical pixels in the output image.</summary>
  /// </param>
  /// <param name="topColor">
  ///     <summary>Optional argument that specifies the background color at the top of the image.  If a bottom background color is supplied, then the background will be a gradient between the top and bottom colors.  If only a top background color is supplied, the background will be a solid color using this color.  If no color is defined a default color will be used.</summary>
  /// </param>
  /// <param name="bottomColor">
  ///     <summary>Optional argument that specified the background color at the bottom of the image.  This argument is only valid when the TopBackgroundColor argument has been supplied.  This argument defines the color of the background at the bottom of the image and a gradient background is created that varies from the top color to the bottom color.</summary>
  /// </param>
  /// <returns />
  [DispId(50345496)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SaveAsBitmap(
    [MarshalAs(UnmanagedType.BStr), In] string FullFileName,
    [In] int Width,
    [In] int Height,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object topColor,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object bottomColor);

  /// <summary>Creates an image based on the current camera view.</summary>
  /// <param name="Width">
  ///     <summary>Specifies the number of horizontal pixels in the output image.</summary>
  /// </param>
  /// <param name="Height">
  ///     <summary>Specifies the number of vertical pixels in the output image.</summary>
  /// </param>
  /// <param name="topColor">
  ///     <summary>Optional argument that specifies the background color at the top of the image.  If a bottom background color is supplied, then the background will be a gradient between the top and bottom colors.  If only a top background color is supplied, the background will be a solid color using this color.  If no color is defined a default color will be used.</summary>
  /// </param>
  /// <param name="bottomColor">
  ///     <summary>Optional argument that specified the background color at the bottom of the image.  This argument is only valid when the TopBackgroundColor argument has been supplied.  This argument defines the color of the background at the bottom of the image and a gradient background is created that varies from the top color to the bottom color.</summary>
  /// </param>
  /// <returns />
  [DispId(50345497)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: ComAliasName("stdole.IPictureDisp")]
  [return: MarshalAs(UnmanagedType.Interface)]
  stdole.IPictureDisp CreateImage([In] int Width, [In] int Height, [MarshalAs(UnmanagedType.Struct), In, Optional] object topColor, [MarshalAs(UnmanagedType.Struct), In, Optional] object bottomColor);

  /// <summary>Creates an image based on the current camera view with options.</summary>
  /// <param name="Width">
  ///     <summary>Specifies the number of horizontal pixels in the output image.</summary>
  /// </param>
  /// <param name="Height">
  ///     <summary>Specifies the number of vertical pixels in the output image.</summary>
  /// </param>
  /// <param name="Options">
  ///                 <summary>Optional input NameValueMap that specifies more options to create the image. The valid values for the options are: NameValue TypeDescription
  /// TopBackgroundColorColorSpecifies the background color at the top of the image. If a bottom background color is supplied, then the background will be a gradient between the top and bottom colors. If only a top background color is supplied, the background will be a solid color using this color. If no color is defined a default color will be used.
  /// BottomBackgroundColorColorSpecified the background color at the bottom of the image. This argument is only valid when the TopBackgroundColor argument has been supplied. This argument defines the color of the background at the bottom of the image and a gradient background is created that varies from the top color to the bottom color.
  /// AntiAliasingBooleanSpecifies whether apply the anti-aliasing effect for the image. If not specified this will default to False.
  /// IncludeEditsBooleanSpecifies whether the saved image will include the edits to current camera even the edits are not applied yet. If not specified this will default to False.
  /// TransparentBackgroundBooleanSpecifies whether the saved image will have transparent background. If not specified this will default to False.</summary>
  ///             </param>
  /// <returns />
  [DispId(50345499)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: ComAliasName("stdole.IPictureDisp")]
  [return: MarshalAs(UnmanagedType.Interface)]
  stdole.IPictureDisp CreateImageWithOptions([In] int Width, [In] int Height, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Options);

  /// <summary>Get/Set the contents of the scene for a camera. This is applicable only when the Camera is created from the TransientObjects.CreateCamera. Valid objects that can be set to this property are: ComponentDefinition, Sheet, and PresentationScene.</summary>
  [DispId(50345498)]
  object SceneObject { [DispId(50345498), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(50345498), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  /// <summary>Read-only property that returns the transformation matrix from model space to view space.</summary>
  [DispId(50345500)]
  Matrix ModelToViewTransformation { [DispId(50345500), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50345501)]
  bool Animating { [DispId(50345501), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50345502)]
  bool DumpingNodeCount { [DispId(50345502), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
