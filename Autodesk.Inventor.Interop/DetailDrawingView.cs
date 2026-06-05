// Decompiled with JetBrains decompiler
// Type: Inventor.DetailDrawingView
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>For information on this object, please refer to DrawingView, which provides identical or very similar functionality.</summary>
[Guid("3B39A185-9BED-4494-993C-26762D8A2D5F")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[DefaultMember("Type")]
[ComImport]
public interface DetailDrawingView
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property returning the parent Sheet object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  Sheet Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property returning an DrawingViewTypeEnum constant indicating the type of view.</summary>
  [DispId(117441537 /*0x07000401*/)]
  DrawingViewTypeEnum ViewType { [DispId(117441537 /*0x07000401*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets or sets the name of this View.</summary>
  [DispId(117441550 /*0x0700040E*/)]
  string Name { [DispId(117441550 /*0x0700040E*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(117441550 /*0x0700040E*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets and sets the drawing view style.</summary>
  [DispId(117441584 /*0x07000430*/)]
  DrawingViewStyleEnum ViewStyle { [DispId(117441584 /*0x07000430*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441584 /*0x07000430*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets or sets the Model-to-PaperSpace scale of this particular Drawing View.</summary>
  [DispId(117441541 /*0x07000405*/)]
  double Scale { [DispId(117441541 /*0x07000405*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441541 /*0x07000405*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the display center point of the drawing view on the owning sheet.</summary>
  [DispId(117441602)]
  Point2d Center { [DispId(117441602), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117441602), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the point used to position the drawing view on the sheet.</summary>
  [DispId(117441603)]
  Point2d Position { [DispId(117441603), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117441603), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that specifies the position of the top edge of the drawing view.</summary>
  [DispId(117441542 /*0x07000406*/)]
  double Top { [DispId(117441542 /*0x07000406*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the position of the left edge of the drawing view.</summary>
  [DispId(117441543 /*0x07000407*/)]
  double Left { [DispId(117441543 /*0x07000407*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that specifies the height of the drawing view. The view height cannot be set but is defined by the contents of the view</summary>
  [DispId(117441544 /*0x07000408*/)]
  double Height { [DispId(117441544 /*0x07000408*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that specifies the width of the drawing view. The view width cannot be set but is defined by the contents of the view.</summary>
  [DispId(117441545 /*0x07000409*/)]
  double Width { [DispId(117441545 /*0x07000409*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the associated DataIO object. This can be used in Apprentice to obtain an associated bitmap, if it exists.</summary>
  [DispId(117441549 /*0x0700040D*/)]
  DataIO DataIO { [DispId(117441549 /*0x0700040D*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns if this view's graphics are also available as a bitmap as well. If a bitmap exists it can be retrieved using the DataIO object. This is only applicable within Apprentice.</summary>
  [DispId(117441548 /*0x0700040C*/)]
  bool BitmapAvailable { [DispId(117441548 /*0x0700040C*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns a Camera object that defines the orientation of the model within the view.</summary>
  [DispId(117441546 /*0x0700040A*/)]
  Camera Camera { [DispId(117441546 /*0x0700040A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the DrawingSketches collection object for the sheet. This object provides access to all of the sketches that have been created on the sheet and provides functionality to create new sketches.</summary>
  [DispId(117441551 /*0x0700040F*/)]
  DrawingSketches Sketches { [DispId(117441551 /*0x0700040F*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the model document referenced by this view.</summary>
  [DispId(117441586)]
  DocumentDescriptor ReferencedDocumentDescriptor { [DispId(117441586), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that deletes the DrawingView.</summary>
  /// <returns />
  [DispId(117441554)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Method that moves this drawing view into the specified sheet. The moved object is returned.</summary>
  /// <param name="TargetSheet">
  ///     <summary>Input Sheet object that specifies the sheet that this drawing view is to be moved into. An error occurs if the input sheet is the parent sheet object.</summary>
  /// </param>
  /// <returns />
  [DispId(117441555)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DrawingView MoveTo([MarshalAs(UnmanagedType.Interface), In] Sheet TargetSheet);

  /// <summary>Method that copies this drawing view into the specified sheet. The new object is returned.</summary>
  /// <param name="TargetSheet">
  ///     <summary>Input Sheet object that specifies the sheet that this drawing view is to be copied into. An error occurs if the input sheet is the parent sheet object.</summary>
  /// </param>
  /// <returns />
  [DispId(117441556)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DrawingView CopyTo([MarshalAs(UnmanagedType.Interface), In] Sheet TargetSheet);

  /// <summary>Method that takes a 2d coordinate in drawing view space, and returns a Line in model space. Since this method transforms from 2D space to 3D space, there is insufficient information to obtain a 3D model point. Hence, this method returns a Line in the view direction on which the point lies. You may then use the FindUsingRay method to find the point(s) of interest.</summary>
  /// <param name="ViewCoordinate">
  ///     <summary>Input Point2d object of a point within drawing view space.</summary>
  /// </param>
  /// <returns />
  [DispId(117441558)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Line DrawingViewToModelSpace([MarshalAs(UnmanagedType.Interface), In] Point2d ViewCoordinate);

  /// <summary>Property that returns the transformation from drawing view coordinate space to the model space.</summary>
  [DispId(117441559)]
  Matrix DrawingViewToModelTransform { [DispId(117441559), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that takes a 2d coordinate in drawing view space, and returns a Point2d containing the coordinates of the point in sheet space.</summary>
  /// <param name="ViewCoordinate">
  ///     <summary>Input Point2d object of a point within drawing view space.</summary>
  /// </param>
  /// <returns />
  [DispId(117441560)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point2d DrawingViewToSheetSpace([MarshalAs(UnmanagedType.Interface), In] Point2d ViewCoordinate);

  /// <summary>Property that returns the transformation from drawing view coordinate space to the sheet space.</summary>
  [DispId(117441561)]
  Matrix DrawingViewToSheetTransform { [DispId(117441561), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that takes a 3d coordinate in model space, and returns a Point2d object containing the coordinate point in drawing view space.</summary>
  /// <param name="ModelCoordinate">
  ///     <summary>Input Point object of a point within model space.</summary>
  /// </param>
  /// <returns />
  [DispId(117441562)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point2d ModelToDrawingViewSpace([MarshalAs(UnmanagedType.Interface), In] Point ModelCoordinate);

  /// <summary>Property that returns the transformation from model space to the drawing view coordinate space.</summary>
  [DispId(117441563)]
  Matrix ModelToDrawingViewTransform { [DispId(117441563), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that takes a 3d coordinate in model space, and returns a Point2d object containing the coordinate point in sheet space.</summary>
  /// <param name="ModelCoordinate">
  ///     <summary>Point object of a point within model space.</summary>
  /// </param>
  /// <returns />
  [DispId(117441564)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point2d ModelToSheetSpace([MarshalAs(UnmanagedType.Interface), In] Point ModelCoordinate);

  /// <summary>Property that returns the transformation from model space to the sheet coordinate space.</summary>
  [DispId(117441565)]
  Matrix ModelToSheetTransform { [DispId(117441565), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the parent . This property returns Nothing in the case where no parent view exists.</summary>
  [DispId(117441566)]
  DrawingView ParentView { [DispId(117441566), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that takes a 2d coordinate in sheet space, and returns a Line in model space. Since this method transforms from 2D space to 3D space, there is insufficient information to obtain a 3D model point. Hence, this method returns a Line in the view direction on which the point lies. You may then use the FindUsingRay method to find the point(s) of interest.</summary>
  /// <param name="SheetCoordinate">
  ///     <summary>Input Point2d object of a point within sheet space.</summary>
  /// </param>
  /// <returns />
  [DispId(117441567)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Line SheetToModelSpace([MarshalAs(UnmanagedType.Interface), In] Point2d SheetCoordinate);

  /// <summary>Property that returns the transformation from sheet coordinate space to the model space.</summary>
  [DispId(117441568 /*0x07000420*/)]
  Matrix SheetToModelTransform { [DispId(117441568 /*0x07000420*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that takes a 2d coordinate in sheet space, and returns a Point2d object containing the coordinate point in drawing view space.</summary>
  /// <param name="SheetCoordinate">
  ///     <summary>Input Point2d object of a point within sheet space.</summary>
  /// </param>
  /// <returns />
  [DispId(117441569)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point2d SheetToDrawingViewSpace([MarshalAs(UnmanagedType.Interface), In] Point2d SheetCoordinate);

  /// <summary>Method that rotates the drawing view by the specified angle.</summary>
  /// <param name="Angle">
  ///     <summary>Input double that specifies the angle by which to rotate the view.</summary>
  /// </param>
  /// <param name="Clockwise">
  ///     <summary>Optional input Boolean that specifies whether to rotate the view clockwise or counter-clockwise. The default value is True indicating that the view will be rotated clockwise.</summary>
  /// </param>
  /// <returns />
  [DispId(117441585)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RotateByAngle([In] double Angle, [In] bool Clockwise = true);

  /// <summary>Property that returns the transformation from sheet space to the drawing view coordinate space.</summary>
  [DispId(117441570)]
  Matrix SheetToDrawingViewTransform { [DispId(117441570), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ClientGraphicsCollection object.</summary>
  [DispId(117441571)]
  ClientGraphicsCollection ClientGraphicsCollection { [DispId(117441571), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the object for the drawing view.</summary>
  [DispId(117441572)]
  GraphicsDataSetsCollection GraphicsDataSetsCollection { [DispId(117441572), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that gets the visibility of the input object in the drawing view.</summary>
  /// <param name="Object">
  ///     <summary>Input object to get the visibility state of. Valid objects are 2d and 3d sketches, work features, surface features, occurrences and proxies for all of these. The object needs to be supplied in the context of the document referenced by the drawing view. For instance, to set the visibility state of a 3D sketch within a part instanced in an assembly (and the drawing view is of the assembly), the input should be a Sketch3DProxy object created in context of the assembly. An error will occur if no corresponding object exists in the drawing view.</summary>
  /// </param>
  /// <returns />
  [DispId(117441575)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool GetVisibility([MarshalAs(UnmanagedType.IDispatch), In] object Object);

  /// <summary>Method that sets the visibility of the input object in the drawing view.</summary>
  /// <param name="Object">
  ///     <summary>Input object to set the visibility state of. Valid objects are 2d and 3d sketches, work features, surface features, occurrences and proxies for all of these. The object needs to be supplied in the context of the document referenced by the drawing view. For instance, to set the visibility state of a 3D sketch within a part instanced in an assembly (and the drawing view is of the assembly), the input should be a Sketch3DProxy object created in context of the assembly. An error will occur if no corresponding object exists in the drawing view.</summary>
  /// </param>
  /// <param name="Visible">
  ///     <summary>Input Boolean that specifies whether the input object is visible in the drawing view.</summary>
  /// </param>
  /// <returns />
  [DispId(117441576)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetVisibility([MarshalAs(UnmanagedType.IDispatch), In] object Object, [In] bool Visible);

  /// <summary>Method that gets the include status of the input object in the drawing view.</summary>
  /// <param name="Object">
  ///     <summary>Input object to get the include status of. Valid objects are 2d and 3d sketches, work features, surface features, and proxies for all of these. The object needs to be supplied in the context of the document referenced by the drawing view. For instance, to set the include status of a 3D sketch within a part instanced in an assembly (and the drawing view is of the assembly), the input should be a Sketch3DProxy object created in context of the assembly. An error will occur if no corresponding object exists in the drawing view.</summary>
  /// </param>
  /// <returns />
  [DispId(117441604)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool GetIncludeStatus([MarshalAs(UnmanagedType.IDispatch), In] object Object);

  /// <summary>Method that sets the include status of the input object in the drawing view. This method automatically makes the object visible as well. After an object has been included, its visibility can be controlled using the GetVisibility and SetVisibility methods.</summary>
  /// <param name="Object">
  ///     <summary>Input object to set the include status of. Valid objects are 2d and 3d sketches, work features, surface features, and proxies for all of these. The object needs to be supplied in the context of the document referenced by the drawing view. For instance, to set the include status of a 3D sketch within a part instanced in an assembly (and the drawing view is of the assembly), the input should be a Sketch3DProxy object created in context of the assembly. An error will occur if no corresponding object exists in the drawing view.</summary>
  /// </param>
  /// <param name="Include">
  ///     <summary>Input Boolean that specifies whether the input object is included in the drawing view.</summary>
  /// </param>
  /// <returns />
  [DispId(117441605)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetIncludeStatus([MarshalAs(UnmanagedType.IDispatch), In] object Object, [In] bool Include);

  /// <summary>Gets and sets whether the scale of the view derives from the parent view or not.</summary>
  [DispId(117441577)]
  bool ScaleFromBase { [DispId(117441577), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441577), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(117441587)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DrawingCurvesEnumerator get_DrawingCurves([MarshalAs(UnmanagedType.Struct), In, Optional] object ModelObject);

  /// <summary>Method that displays all the curves explicitly hidden by the user.</summary>
  /// <returns />
  [DispId(117441588)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ShowHiddenCurves();

  /// <summary>Method that displays all the annotations hidden by the user.</summary>
  /// <returns />
  [DispId(117441589)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ShowHiddenAnnotations();

  /// <summary>Gets and sets the name of the active Positional Representation for a drawing view of an assembly.</summary>
  [DispId(117441590)]
  string ActivePositionalRepresentation { [DispId(117441590), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(117441590), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(117441591)]
  string ActiveDesignViewRepresentation { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(117441591), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Method that sets a design view representation for a drawing view of an assembly. This method fails for drawing views of parts and presentations and in the case where the model (assembly) is unresolved.</summary>
  /// <param name="Representation">
  ///     <summary>String that specifies the Design View Representation to set on the drawing view. The method returns a failure if a representation with this name is not found in the referenced assembly.</summary>
  /// </param>
  /// <param name="Associative">
  ///     <summary>Optional input Boolean that indicates whether to associatively apply the design view. If set to True, any changes to the design view in the referenced assembly will show in this view. If not specified, a value of False is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117441592)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetDesignViewRepresentation([MarshalAs(UnmanagedType.BStr), In] string Representation, [In] bool Associative = false);

  [DispId(117441593)]
  string ActiveLevelOfDetailRepresentation { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(117441593), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(117441593), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets and sets the name of the active member for a drawing view of an iPart or an iAssembly.</summary>
  [DispId(117441594)]
  string ActiveMemberName { [DispId(117441594), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(117441594), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that returns the object, which provides event notifcation. For example, view updates.</summary>
  [DispId(117441557)]
  DrawingViewEvents DrawingViewEvents { [DispId(117441557), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(117441573)]
  bool ShowScale { [DispId(117441573), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(117441573), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(117441574)]
  bool ShowName { [DispId(117441574), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(117441574), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that generates and returns the reference key for this entity.</summary>
  /// <param name="ReferenceKey">
  ///     <summary>Input/output array of Bytes that contains the reference key.</summary>
  /// </param>
  /// <param name="KeyContext">
  ///     <summary>Input Long that specifies the key context. The key context must be supplied when working with any B-Rep entities (and SurfaceBody, FaceShell, Face, Edge, EdgeUse and Vertex objects). A key context is created using the CreateKeyContext method of the ReferenceKeyManager object. For all other object types, the key context argument is not used and is ignored if provided.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706454)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetReferenceKey([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] ReferenceKey, [In] int KeyContext = 0);

  /// <summary>Read-write property that gets and sets whether to display the tangent edges on the drawing view.</summary>
  [DispId(117441596)]
  bool DisplayTangentEdges { [DispId(117441596), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441596), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns whether the drawing view is up to date with respect to the model.</summary>
  [DispId(117441597)]
  bool UpToDate { [DispId(117441597), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets or sets the Model-to-PaperSpace scale in string format of this particular Drawing View.</summary>
  [DispId(117441598)]
  string ScaleString { [DispId(117441598), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(117441598), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Read-write property that gets and sets the absolute rotation angle of the drawing view in radians. The value can either be positive (counter-clockwise rotation) or negative (clockwise rotation).</summary>
  [DispId(117441599)]
  double Rotation { [DispId(117441599), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441599), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets whether the drawing view is of a sheet metal flat pattern.</summary>
  [DispId(117441600 /*0x07000440*/)]
  bool IsFlatPatternView { [DispId(117441600 /*0x07000440*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that indicates the type of dimension.</summary>
  [DispId(117441601)]
  GeneralDimensionTypeEnum GeneralDimensionType { [DispId(117441601), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441601), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether this drawing view is suppressed or not.</summary>
  [DispId(117441606)]
  bool Suppressed { [DispId(117441606), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441606), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the DrawingViewLabel object.</summary>
  [DispId(117441607)]
  DrawingViewLabel Label { [DispId(117441607), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that creates the origin indicator for ordinate dimensions and hole tables. The specified input GeometryIntent object must be associated with this drawing view, otherwise this method will fail.</summary>
  /// <param name="Intent">
  ///     <summary>Input GeometryIntent object that specifies the origin point with which the origin indicator is associated. The GeometryIntent object can be created using the Sheet.CreateGeometryIntent method. Valid intent values are points. If an invalid intent value is specified, this method will fail.</summary>
  /// </param>
  /// <returns />
  [DispId(117441608)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CreateOriginIndicator([MarshalAs(UnmanagedType.Interface), In] GeometryIntent Intent);

  /// <summary>Property that specifies whether the origin indicator for ordinate dimensions and hole tables has been created.</summary>
  [DispId(117441609)]
  bool HasOriginIndicator { [DispId(117441609), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that gets the origin indicator for ordinate dimensions and hole tables.</summary>
  [DispId(117441610)]
  OriginIndicator OriginIndicator { [DispId(117441610), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets whether to show the label of the drawing view on the sheet.</summary>
  [DispId(117441611)]
  bool ShowLabel { [DispId(117441611), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441611), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the name of the active Presentation (Exploded) View for a drawing view of a presentation.</summary>
  [DispId(117441612)]
  string ActivePresentationView { [DispId(117441612), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Method that aligns this view with the input drawing view. The method returns a failure if the view is already aligned. Use the Aligned property to check for this condition and to break existing alignment.</summary>
  /// <param name="DrawingView">
  ///     <summary>Input DrawingView object that specifies the view with which to align this view.</summary>
  /// </param>
  /// <param name="AlignmentType">
  ///     <summary>Input DrawingViewAlignmentEnum that specifies the alignment type. Valid values are kHorizontalViewAlignment, kVerticalViewAlignment and kInPositionViewAlignment.</summary>
  /// </param>
  /// <returns />
  [DispId(117441613)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Align([MarshalAs(UnmanagedType.Interface), In] DrawingView DrawingView, [In] DrawingViewAlignmentEnum AlignmentType);

  /// <summary>Method that re-aligns an auxiliary view. The method fails if the view is not an auxiliary view.</summary>
  /// <param name="DrawingCurve">
  ///     <summary>Input DrawingCurve object that specifies the orientation edge for the auxiliary view. This must be from the parent view, else the method returns an error.</summary>
  /// </param>
  /// <param name="Position">
  ///     <summary>Input Point2d object that specifies the new placement point for the auxiliary view on the sheet.</summary>
  /// </param>
  /// <returns />
  [DispId(117441614)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AlignAuxiliary([MarshalAs(UnmanagedType.Interface), In] DrawingCurve DrawingCurve, [MarshalAs(UnmanagedType.Interface), In] Point2d Position);

  /// <summary>Gets and sets whether the view is aligned with another view.</summary>
  [DispId(117441615)]
  bool Aligned { [DispId(117441615), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441615), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns drawing curve that the auxiliary view is aligned to. This property returns Nothing if this is not an auxiliary view or if the orientation edge (drawing curve) has been removed from the parent view during a subsequent update.</summary>
  [DispId(117441616 /*0x07000450*/)]
  DrawingCurve AuxiliaryOrientationEdge { [DispId(117441616 /*0x07000450*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets whether to display sheet metal bend extents on the drawing view.</summary>
  [DispId(117441617)]
  bool DisplayBendExtents { [DispId(117441617), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441617), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display detail circles, section lines and the associated text in the base view.</summary>
  [DispId(117441618)]
  bool DisplayDefinitionInBase { [DispId(117441618), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441618), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display hatches for section and slice views.</summary>
  [DispId(117441619)]
  bool DisplayHatching { [DispId(117441619), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441619), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display both hidden edges that are excluded due to an interference condition (press, or interference fit conditions, threaded fasteners in tapped holes where the hole feature is modeled with the minor diameter).</summary>
  [DispId(117441620)]
  bool DisplayInterferenceEdges { [DispId(117441620), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441620), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display shortened tangent edges in order to distinguish them from visible edges.</summary>
  [DispId(117441621)]
  bool DisplayForeshortenedTangentEdges { [DispId(117441621), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441621), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display thread features on the drawing view.</summary>
  [DispId(117441622)]
  bool DisplayThreadFeatures { [DispId(117441622), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441622), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display trails.</summary>
  [DispId(117441623)]
  bool DisplayTrails { [DispId(117441623), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441623), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether the view should inherit the corresponding break from the parent view.</summary>
  [DispId(117441625)]
  bool InheritBreak { [DispId(117441625), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441625), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether the view should inherit the corresponding break out from the parent view.</summary>
  [DispId(117441626)]
  bool InheritBreakOut { [DispId(117441626), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441626), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether the view should inherit the corresponding section cut from the parent view.</summary>
  [DispId(117441627)]
  bool InheritSection { [DispId(117441627), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441627), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether the view should inherit the corresponding slice cut from the parent view.</summary>
  [DispId(117441628)]
  bool InheritSlice { [DispId(117441628), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441628), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to associate the drawing view to the referenced presentation view.</summary>
  [DispId(117441629)]
  bool PresentationViewAssociative { [DispId(117441629), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441629), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that gets the weldment option for the drawing view. The method returns a failure if the referenced model does not contain weldments.</summary>
  /// <param name="WeldmentState">
  ///     <summary>Output WeldmentStateEnum that returns the weldment state of the drawing view. Valid return values are kAssemblyWeldmentState, kMachiningWeldmentState, kWeldsWeldmentState and kPreparationsWeldmentState. If kPreparationsWeldmentState is returned, the Component argument returns the corresponding preparations component.</summary>
  /// </param>
  /// <param name="Component">
  ///     <summary>Output object that returns the component used for the Preparations weldment state. Valid return objects include an AssemblyDocument that represents the top level weldment document or a ComponentOccurrence that represents a first level occurrence in the weldment document.</summary>
  /// </param>
  /// <returns />
  [DispId(117441624)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetWeldmentState(out WeldmentStateEnum WeldmentState, [MarshalAs(UnmanagedType.IDispatch)] out object Component);

  /// <summary>Method that sets the weldment option for the drawing view. The method returns a failure if the referenced model does not contain weldments.</summary>
  /// <param name="WeldmentState">
  ///     <summary>Input WeldmentStateEnum that specifies the weldment state of the drawing view. Valid options are kAssemblyWeldmentState, kMachiningWeldmentState, kWeldsWeldmentState and kPreparationsWeldmentState. If kPreparationsWeldmentState is specified, the Component argument must also be specified, else the top level weldment document is assumed as the component.</summary>
  /// </param>
  /// <param name="Component">
  ///     <summary>Optional input object that specifies the component to use for the Preparations weldment state. Valid input objects include an AssemblyDocument that represents the top level weldment document or a ComponentOccurrence that represents a first level occurrence in the weldment document.</summary>
  /// </param>
  /// <returns />
  [DispId(117441630)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetWeldmentState([In] WeldmentStateEnum WeldmentState, [MarshalAs(UnmanagedType.Struct), In, Optional] object Component);

  /// <summary>Gets and sets the sectioning behavior for standard parts in drawing views of assemblies.</summary>
  [DispId(117441631)]
  StandardPartsSectionBehaviorEnum StandardPartsSectionBehavior { [DispId(117441631), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441631), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the view justification.</summary>
  [DispId(117441632 /*0x07000460*/)]
  ViewJustificationEnum ViewJustification { [DispId(117441632 /*0x07000460*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441632 /*0x07000460*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that returns the settings that define how automatic center lines and center marks are to be calculated for this view.</summary>
  /// <param name="AutomatedCenterlineSettings">
  ///     <summary>Output AutomatedCenterlineSettings object that defines the automatic center line and center mark creation settings for this drawing view.</summary>
  /// </param>
  /// <returns />
  [DispId(117441633)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetAutomatedCenterlineSettings(
    [MarshalAs(UnmanagedType.Interface)] out AutomatedCenterlineSettings AutomatedCenterlineSettings);

  /// <summary>Method that sets the automatic centerline and center mark settings for this view and creates the centerlines and center marks defined by the settings. The centerlines and center marks that were created are returned.</summary>
  /// <param name="AutomatedCenterlineSettings">
  ///                 <summary>Optional input AutomatedCenterlineSettings object that defines the automatic center line and center mark creation settings for this drawing view.
  /// If this argument is omitted the following rules apply. If automated centerlines and center marks have not been created for this view then this argument will default to the settings defined by the drawing settings. If this view has had automatic centerlines and center marks created, then the values used for the previous created are used.</summary>
  ///             </param>
  /// <returns />
  [DispId(117441634)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectsEnumerator SetAutomatedCenterlineSettings([MarshalAs(UnmanagedType.Struct), In, Optional] object AutomatedCenterlineSettings);

  /// <summary>Property that returns the BreakOperations object containing information about all the break operations applied to this view as well as methods to add breaks. Both local as well as inherited break operations are returned in the collection.</summary>
  [DispId(117441635)]
  BreakOperations BreakOperations { [DispId(117441635), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the BreakOutOperations object containing information about all the break out operations applied to this view as well as methods to add break outs. Only local break out operations are returned.</summary>
  [DispId(117441636)]
  BreakOutOperations BreakOutOperations { [DispId(117441636), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(117441552 /*0x07000410*/)]
  ReferencedFileDescriptor ReferencedFile { [DispId(117441552 /*0x07000410*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(117441553)]
  Point2d _Center { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(117441553), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(117441553), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  [DispId(117441595)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _Update();

  /// <summary>Inserts the view geometry into model space only if the drawing lives in an Inventor DWG file.</summary>
  /// <returns />
  [DispId(117441637)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void InsertInModelSpace();

  /// <summary>Gets and sets whether the view should inherit the orientation from the base view.</summary>
  [DispId(117441638)]
  bool ViewOrientationFromBase { [DispId(117441638), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441638), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Indicates if the view has finished updating.</summary>
  [DispId(117441639)]
  bool IsUpdateComplete { [DispId(117441639), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets whether the drawing view is raster view or not.</summary>
  [DispId(117441640)]
  bool IsRasterView { [DispId(117441640), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441640), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets whether to include the mesh bodies.</summary>
  [DispId(117441641)]
  bool IncludeMeshBodies { [DispId(117441641), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441641), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets whether to include the work surfaces.</summary>
  [DispId(117441642)]
  bool IncludeSurfaceBodies { [DispId(117441642), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441642), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that gets whether the DesignViewRepresentation for a drawing view of a model is associative or not.</summary>
  [DispId(117441643)]
  bool DesignViewAssociative { [DispId(117441643), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the name of the Design View Representation for a drawing view of a model.</summary>
  [DispId(117441644)]
  string DesignViewRepresentation { [DispId(117441644), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Method that gets the hidden lines status of a component in the drawing view.</summary>
  /// <param name="Component">
  ///     <summary>Input Document, ComponentOccurrence, ComponentOccurrenceProxy, SurfaceBody, SurfaceBodyProxy, MeshFeature or MeshFeatureProxy object to indicate a component in the drawing view.</summary>
  /// </param>
  /// <returns />
  [DispId(117441645)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  HiddenLinesStatusEnum GetHiddenLinesStatus([MarshalAs(UnmanagedType.IDispatch), In] object Component);

  /// <summary>Method that sets the hidden lines status of a component in the drawing view.</summary>
  /// <param name="Component">
  ///     <summary>Input Document, ComponentOccurrence, ComponentOccurrenceProxy, SurfaceBody, SurfaceBodyProxy, MeshFeature or MeshFeatureProxy object to indicate a component in the drawing view.</summary>
  /// </param>
  /// <param name="visibleStatus">
  ///     <summary>Input HiddenLinesStatusEnum value to specify the hidden line status for the component. Valid values are kAllHiddenLinesVisible and kAllHiddenLinesInvisible.</summary>
  /// </param>
  /// <returns />
  [DispId(117441646)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetHiddenLinesStatus([MarshalAs(UnmanagedType.IDispatch), In] object Component, [In] HiddenLinesStatusEnum visibleStatus);

  /// <summary>Read-only property that returns the DrawingViewHatchRegions collection object.</summary>
  [DispId(117441647)]
  DrawingViewHatchRegions HatchRegions { [DispId(117441647), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that gets the name of the active model state for a drawing view. This property returns a null string for drawing views of presentations and in the case where the model is unresolved.</summary>
  [DispId(117441648 /*0x07000470*/)]
  string ActiveModelState { [DispId(117441648 /*0x07000470*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Method that sets the active model state for a drawing view. In this method users can also decide to update the PartsList objects which use the same model state as the drawing view. This method fails for drawing views where the model is unresolved.</summary>
  /// <param name="ModelState">
  ///     <summary>Input String value that specifies the name of active model state to set for the drawing view.</summary>
  /// </param>
  /// <param name="UpdatePartsList">
  ///     <summary>Optional input Boolean that specifies whether the PartsList objects in the document with the same model state as the drawing view should be updated or not.</summary>
  /// </param>
  /// <param name="KeepOverrides">
  ///     <summary>Optional input Boolean that specifies whether to keep the overrides in the PartsList objects. This is ignored if the UpdatePartsLists is set to False.</summary>
  /// </param>
  /// <returns />
  [DispId(117441649)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetActiveModelState([MarshalAs(UnmanagedType.BStr), In] string ModelState, [In] bool UpdatePartsList = true, [In] bool KeepOverrides = true);

  /// <summary>Read-write property that gets and sets whether to include the 3D annotations.</summary>
  [DispId(117441650)]
  bool Include3DAnnotations { [DispId(117441650), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441650), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets whether the drawing view is specified as the text property source.This is applicable only when the drawing view is a base view.</summary>
  [DispId(117441651)]
  bool IsTextPropertySource { [DispId(117441651), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441651), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Returns the collection of revision clouds on this drawing view.</summary>
  [DispId(117441652)]
  RevisionClouds RevisionClouds { [DispId(117441652), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets whether the hidden line are calculated for all bodies or reference data separately.</summary>
  [DispId(117441653)]
  bool HiddenLineCalculationForAllBodies { [DispId(117441653), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441653), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the reference data display style.</summary>
  [DispId(117441654)]
  ReferenceDataDisplayStyleEnum ReferenceDataDisplayStyle { [DispId(117441654), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441654), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the amount of area outside the normal view boundary that the view boundary extends.</summary>
  [DispId(117441655)]
  double Margin { [DispId(117441655), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441655), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets whether the detail view uses a circular fence or a rectangular fence.</summary>
  [DispId(117474305)]
  bool CircularFence { [DispId(117474305), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(117474305), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that gets and sets the center of the fence. Applies to both circular and rectangular fence types. Setting this property will fail if the view is attached to geometry (i.e. the AttachPoint property returns an object).</summary>
  [DispId(117474306)]
  Point2d FenceCenter { [DispId(117474306), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; [DispId(117474306), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that gets and sets the radius of the circular fence. This property fails if the fence type is rectangular.</summary>
  [DispId(117474307)]
  double FenceRadius { [DispId(117474307), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(117474307), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that gets and sets the first corner of the rectangular fence. This property returns Nothing and cannot be set if the fence type is circular.</summary>
  [DispId(117474308)]
  Point2d FenceCornerOne { [DispId(117474308), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; [DispId(117474308), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that gets and sets the second corner of the rectangular fence. This property returns Nothing and cannot be set if the fence type is circular.</summary>
  [DispId(117474309)]
  Point2d FenceCornerTwo { [DispId(117474309), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; [DispId(117474309), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that gets and sets geometry to attach the view to. Use Sheet.CreateGeometryIntent method to create a new GeometryIntent object. This property can be set to Nothing to un-attach the view from a geometry.</summary>
  [DispId(117474310)]
  GeometryIntent AttachPoint { [DispId(117474310), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; [DispId(117474310), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that gets and sets the layer associated with the boundary geometry.</summary>
  [DispId(117474311)]
  Layer BoundaryLayer { [DispId(117474311), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; [DispId(117474311), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that gets and sets whether the cut shape of the fence is smooth or jogged.</summary>
  [DispId(117474312)]
  bool IsBreakLineSmooth { [DispId(117474312), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(117474312), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that gets and sets whether to display full boundary of the detail view. This property can be set to True only if the IsBreakLineSmooth property is set to True.</summary>
  [DispId(117474313)]
  bool DisplayFullBoundary { [DispId(117474313), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(117474313), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that gets and sets whether to display the line between the detail view fence and the full boundary. This property can be set to True only if the IsBreakLineSmooth and DisplayFullBoundary properties are set to True.</summary>
  [DispId(117474314)]
  bool DisplayConnectionLine { [DispId(117474314), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(117474314), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
