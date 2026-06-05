// Decompiled with JetBrains decompiler
// Type: Inventor.TriangleGraphics
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The TriangleGraphics object defines a set of disconnected triangles. Each set of three coordinates defines a triangle.</summary>
[Guid("B5E1C129-EE0E-4C45-9AC3-FE79794F1EB0")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface TriangleGraphics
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

  /// <summary>Gets and sets the GraphicsCoordinateSet associated with the set.</summary>
  [DispId(50357761)]
  GraphicsCoordinateSet CoordinateSet { [DispId(50357761), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50357761), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Get and sets the GraphicsIndexSet that defines the indices within the coordinate set to use for the triangles of the set.</summary>
  [DispId(50357762)]
  GraphicsIndexSet CoordinateIndexSet { [DispId(50357762), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50357762), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the GraphicsNormalSet associated with the set.</summary>
  [DispId(50357763)]
  GraphicsNormalSet NormalSet { [DispId(50357763), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50357763), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the GraphicsIndexSet that defines the indices within the normal set to use for the triangles of the set.</summary>
  [DispId(50357764)]
  GraphicsIndexSet NormalIndexSet { [DispId(50357764), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50357764), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets how the normals are defined for the triangles.</summary>
  [DispId(50357765)]
  NormalBindingEnum NormalBinding { [DispId(50357765), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50357765), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the GraphicsColorSet associated with the set.</summary>
  [DispId(50357766)]
  GraphicsColorSet ColorSet { [DispId(50357766), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50357766), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the GraphicsIndexSet that defines the indices within the GraphicsColorSet to use.</summary>
  [DispId(50357767)]
  GraphicsIndexSet ColorIndexSet { [DispId(50357767), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50357767), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets how the colors are defined for the triangle.</summary>
  [DispId(50357768)]
  ColorBindingEnum ColorBinding { [DispId(50357768), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50357768), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that allows you to specify a priority to a set.</summary>
  [DispId(50357769)]
  int DepthPriority { [DispId(50357769), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50357769), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that specifies whether or not graphics are always visible even if they are blocked by other object.</summary>
  [DispId(50357770)]
  bool BurnThrough { [DispId(50357770), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50357770), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Sets the view transformation settings (e.g. pixel scaling and front facing).</summary>
  /// <param name="Anchor">
  ///     <summary>Input &lt;link Inventor::Point, Point&gt; that indicates which point is unaffected by the transform behavior.</summary>
  /// </param>
  /// <param name="BehaviorType">
  ///     <summary>Input DisplayTransformBehaviorEnum that specifies which transform behaviors are to be used.</summary>
  /// </param>
  /// <param name="PixelScale">
  ///     <summary>Input Double that indicates how many pixels should be used to draw one model unit when pixel scaling is used.</summary>
  /// </param>
  /// <returns />
  [DispId(50357771)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetTransformBehavior(
    [MarshalAs(UnmanagedType.Interface), In] Point Anchor,
    [In] DisplayTransformBehaviorEnum BehaviorType,
    [In] double PixelScale = 1.0);

  /// <summary>Returns the current view transformation settings (e.g. pixel scaling and front facing).</summary>
  /// <param name="TextAnchor">
  ///     <summary>Output Point that returns the point that is unaffected by the transform behavior.</summary>
  /// </param>
  /// <param name="BehaviorType">
  ///     <summary>Output DisplayTransformBehaviorEnum that returns the transform behaviors currently being used.</summary>
  /// </param>
  /// <param name="PixelScale">
  ///     <summary>Output Double that returns the number of pixels that are used to draw one model unit when pixel scaling is used.</summary>
  /// </param>
  /// <returns />
  [DispId(50357772)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetTransformBehavior(
    [MarshalAs(UnmanagedType.Interface)] out Point TextAnchor,
    out DisplayTransformBehaviorEnum BehaviorType,
    out double PixelScale);

  /// <summary>Read-write property that gets and sets the GraphicsColorMapper object associated with the set.</summary>
  [DispId(50357773)]
  GraphicsColorMapper ColorMapper { [DispId(50357773), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50357773), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the GraphicsCoordinateIndexSet that defines the indices within the texture coordinate set to use for the triangles of the set.</summary>
  [DispId(50357774)]
  GraphicsIndexSet TextureCoordinateIndexSet { [DispId(50357774), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50357774), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the GraphicsCoordinateSet associated with the set.</summary>
  [DispId(50357775)]
  GraphicsTextureCoordinateSet TextureCoordinateSet { [DispId(50357775), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50357775), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets how the back face culling are defined for the triangles.</summary>
  [DispId(50357776)]
  BackFaceCullingEnum BackFaceCulling { [DispId(50357776), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50357776), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets whether a custom image is set for this TriangleGraphics object.</summary>
  [DispId(50357777)]
  bool HasCustomImage { [DispId(50357777), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50357777), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that gets the image used for this TriangleGraphics object.</summary>
  /// <param name="ImageSet">
  ///     <summary>Output GraphicsImageSet that is currently assigned to this TriangleGraphics object.</summary>
  /// </param>
  /// <param name="ImageIndex">
  ///     <summary>Output Long that indicates which image in the GraphicsImageSet is currently being used by this TriangleGraphics object.</summary>
  /// </param>
  /// <returns />
  [DispId(50357778)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetCustomImage([MarshalAs(UnmanagedType.Interface)] out GraphicsImageSet ImageSet, out int ImageIndex);

  /// <summary>Method that sets the custom image to use for this TriangleGraphics object.</summary>
  /// <param name="ImageSet">
  ///     <summary>Input GraphicsImageSet to assign to this TriangleGraphics object.</summary>
  /// </param>
  /// <param name="ImageIndex">
  ///     <summary>Input Long that indicates which image in the GraphicsImageSet to use for this TriangleGraphics object.</summary>
  /// </param>
  /// <returns />
  [DispId(50357779)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetCustomImage([MarshalAs(UnmanagedType.Interface), In] GraphicsImageSet ImageSet, [In] int ImageIndex);
}
