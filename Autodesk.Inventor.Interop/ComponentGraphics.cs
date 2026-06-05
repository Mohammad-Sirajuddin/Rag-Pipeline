// Decompiled with JetBrains decompiler
// Type: Inventor.ComponentGraphics
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>ComponentGraphics Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("C958801B-73D0-4031-B9F6-5CDBCE975ABC")]
[ComImport]
public interface ComponentGraphics
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  GraphicsNode Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns a Box object which contains the opposing points of a rectangular box that is guaranteed to enclose this object.</summary>
  [DispId(50356993)]
  Box RangeBox { [DispId(50356993), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that deletes the graphics primitive.</summary>
  /// <returns />
  [DispId(50356994)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Method that gets the anchor information of the graphics object. This method returns an error if the 'Anchored' property returns False.</summary>
  /// <param name="Origin">
  ///     <summary>Output that specifies the origin of the coordinate system.</summary>
  /// </param>
  /// <param name="Anchor">
  ///     <summary>Output that indicates which point is unaffected by the transform behavior.</summary>
  /// </param>
  /// <param name="AnchorRelativeTo">
  ///     <summary>Output constant indicating which corner of the view the anchor is relative to.</summary>
  /// </param>
  /// <returns />
  [DispId(50356995)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetViewSpaceAnchor(
    [MarshalAs(UnmanagedType.Interface)] out Point Origin,
    [MarshalAs(UnmanagedType.Interface)] out Point2d Anchor,
    out ViewLayoutEnum AnchorRelativeTo);

  /// <summary>Method that anchors the graphics object at the specified point in view space. The Anchored property is set to True.</summary>
  /// <param name="Origin">
  ///     <summary>Input that specifies the origin of the coordinate system.</summary>
  /// </param>
  /// <param name="Anchor">
  ///     <summary>Input that indicates which point is unaffected by the transform behavior.</summary>
  /// </param>
  /// <param name="AnchorRelativeTo">
  ///     <summary>Input constant indicating which corner of the view the anchor is relative to.</summary>
  /// </param>
  /// <returns />
  [DispId(50356996)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetViewSpaceAnchor([MarshalAs(UnmanagedType.Interface), In] Point Origin, [MarshalAs(UnmanagedType.Interface), In] Point2d Anchor, [In] ViewLayoutEnum AnchorRelativeTo);

  /// <summary>Property that indicates whether this graphics primitive is anchored in view space. This property can only be set to False. The Anchored property is automatically set to True by the SetViewSpaceAnchor method.</summary>
  [DispId(50356997)]
  bool Anchored { [DispId(50356997), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>The RemoveViewSpaceAnchor method removes the view space anchor from the object, and sets the Anchored property to false.</summary>
  /// <returns />
  [DispId(50356998)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemoveViewSpaceAnchor();

  /// <summary>Read-only property that returns the Id of the object.</summary>
  [DispId(50356999)]
  int Id { [DispId(50356999), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the SurfaceBody object associated with the SurfaceGraphics.</summary>
  [DispId(50436609)]
  SurfaceBody Body { [DispId(50436609), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that specifies whether or not graphics are always visible even if they are blocked by other objects.</summary>
  [DispId(50436610)]
  bool BurnThrough { [DispId(50436610), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50436610), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the color associated with the primitive.</summary>
  [DispId(50436611)]
  Color Color { [DispId(50436611), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50436611), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that allows you to specify a display priority to the graphics.&amp;nbsp;This is used in the cases where entities are coincident.&amp;nbsp;The entities with the higher priority will render on top of lower priority entities.</summary>
  [DispId(50436612)]
  int DepthPriority { [DispId(50436612), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50436612), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that specifies whether or not to display the silhouette edges of bodies.&amp;nbsp;The property defaults to True when the ComponentGraphics object is created.</summary>
  [DispId(50436613)]
  bool DisplaySilhouettes { [DispId(50436613), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50436613), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that returns a SurfaceGraphicsEdgeList object. This list provides access to all edges that are currently displayed.</summary>
  [DispId(50436614)]
  SurfaceGraphicsEdgeList DisplayedEdges { [DispId(50436614), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns a SurfaceGraphicsFaceList object. This list provides access to all faces that are currently displayed.</summary>
  [DispId(50436615)]
  SurfaceGraphicsFaceList DisplayedFaces { [DispId(50436615), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets the line type associated with the primitive.</summary>
  [DispId(50436616)]
  LineTypeEnum LineType { [DispId(50436616), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50436616), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the line scale applied to this primitive.</summary>
  [DispId(50436617)]
  double LineScale { [DispId(50436617), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50436617), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the line definition space for this primitive. This affects how the line weight and line scale are applied to the primitive. This defaults to kScreenSpace.</summary>
  [DispId(50436618)]
  LineDefinitionSpaceEnum LineDefinitionSpace { [DispId(50436618), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50436618), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the thickness of this primitive. If LineDefinitionSpace is set to kScreenSpace, this value is defined in pixels. If LineDefinitionSpace is set to kModelSpace, this value is defined in model units (centimeters).</summary>
  [DispId(50436619)]
  double LineWeight { [DispId(50436619), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50436619), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that gets the current transform behavior of the graphic object. Graphic objects have two special transform behaviors: front facing and pixel scaling. A front facing object does not rotate as the view is rotated but maintains the same orientation on the screen. It is positioned at a specified location within model and its position on the screen will change as the view is zoomed in and out and scrolled, but its orientation will not change.
  /// A graphic object that has pixel scaling behavior maintains the same size relative to the screen. As the user zooms in and out the graphic objects visible size on the screen will remain the same.
  /// By default an object has no transform behavior, which means its size, position, and orientation are relative to model space.  Text always has front facing behavior regardless of the behavior type returned through this method. </summary>
  /// <param name="TextAnchor">
  ///     <summary>Output Point object that returns the anchor point of the graphic object in model space.  The coordinates of this point are always defined in model space.  The value of this argument is irrelevant when the behavior type to kNoTransformBehaviors.</summary>
  /// </param>
  /// <param name="BehaviorType">
  ///     <summary>Output value from DisplayTransformBehaviorEnum that returns the type of transform behavior the text has.  Valid values are kFrontFacing, kFrontFacingAndPixelScaling, kNoTransformBehaviors, and kPixelScaling.  TextGraphics objects are always front facing regardless of the defined behavior type.</summary>
  /// </param>
  /// <param name="PixelScale">
  ///     <summary>Output Double that returns the scale factor to apply to all coordinates associated with this graphics object.  The scale factor is only relevant when the object has pixel scaling behavior.</summary>
  /// </param>
  /// <returns />
  [DispId(50436620)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetTransformBehavior(
    [MarshalAs(UnmanagedType.Interface)] out Point TextAnchor,
    out DisplayTransformBehaviorEnum BehaviorType,
    out double PixelScale);

  /// <summary>Method that sets the transform behavior of the graphic object. Graphic objects have two special transform behaviors: front facing and pixel scaling. A front facing object does not rotate as the view is rotated but maintains the same orientation on the screen. It is positioned at a specified location within model and its position on the screen will change as the view is zoomed in and out and scrolled, but its orientation will not change.
  /// 
  /// A graphic object that has pixel scaling behavior maintains the same size relative to the screen. As the user zooms in and out the graphic objects visible size on the screen will remain the same.
  /// Any graphic object can have no transform behavior which means it’s size, position, and orientation are relative to model space, front facing behavior, pixel scaling behavior, or front facing and pixel scaling behavior. By default an object has not transform behavior, with the exception of text. Text always has front facing behavior regardless of the behavior type set through this method.</summary>
  /// <param name="Anchor">
  ///     <summary>Input Point object that specifies the anchor point of the graphic object in model space.  The coordinates of this point are always defined in model space.  The value of this argument is ignored when setting the behavior type to kNoTransformBehaviors.</summary>
  /// </param>
  /// <param name="BehaviorType">
  ///     <summary>Input value from DisplayTransformBehaviorEnum that specifies the type of transform behavior the text has.  Valid values are kFrontFacing, kFrontFacingAndPixelScaling, kNoTransformBehaviors, and kPixelScaling.  TextGraphics objects are always front facing regardless of the defined behavior type.</summary>
  /// </param>
  /// <param name="PixelScale">
  ///     <summary>Input Double that defines the scale factor to apply to all coordinates associated with this graphics object.  This scale factor is only used when the behavior type is kFrontFacingAndPixelScaling or kPixelScaling.</summary>
  /// </param>
  /// <returns />
  [DispId(50436621)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetTransformBehavior(
    [MarshalAs(UnmanagedType.Interface), In] Point Anchor,
    [In] DisplayTransformBehaviorEnum BehaviorType,
    [In] double PixelScale = 1.0);

  /// <summary>Method that returns information regarding the custom line type in use. The method returns a failure if the return value of the LineType property is not kCustomLineType.</summary>
  /// <param name="LineTypeName">
  ///     <summary>Output string that returns the name of the line type.</summary>
  /// </param>
  /// <param name="LineTypeDescription">
  ///     <summary>Output string that returns the description of the line type.</summary>
  /// </param>
  /// <returns />
  [DispId(50436622)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetCustomLineType([MarshalAs(UnmanagedType.BStr)] out string LineTypeName, [MarshalAs(UnmanagedType.BStr)] out string LineTypeDescription);

  /// <summary>Method that sets a custom line type to the curve from the specified .lin file. The method automatically changes the value of LineType property to kCustomLineType.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input string that specifies the full file name of the *.lin file containing the custom line types.</summary>
  /// </param>
  /// <param name="LineTypeName">
  ///     <summary>OInput string that specifies the name of the line type.</summary>
  /// </param>
  /// <param name="ReplaceExisting">
  ///     <summary>Input Boolean that specifies whether to replace the existing line type if a line type of the same name exists.  If set to False, and a line type of the same name exists, this method returns an error.</summary>
  /// </param>
  /// <returns />
  [DispId(50436623)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetCustomLineType([MarshalAs(UnmanagedType.BStr), In] string FullFileName, [MarshalAs(UnmanagedType.BStr), In] string LineTypeName, [In] bool ReplaceExisting);
}
