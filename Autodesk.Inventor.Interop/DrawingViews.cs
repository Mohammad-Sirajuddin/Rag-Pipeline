// Decompiled with JetBrains decompiler
// Type: Inventor.DrawingViews
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.CustomMarshalers;

#nullable disable
namespace Inventor;

/// <summary>The DrawingViews collection object provides access to the objects associated with the sheet the collection was obtained from. It also provides method to create new drawing views.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("206B59B2-22A6-11D4-B7A8-0060B0F159EF")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface DrawingViews : IEnumerable
{
  [DispId(0)]
  DrawingView this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [DispId(117442311 /*0x07000707*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DrawingView AddBaseView(
    [MarshalAs(UnmanagedType.Interface), In] _Document Model,
    [MarshalAs(UnmanagedType.Interface), In] Point2d Position,
    [In] double Scale,
    [In] ViewOrientationTypeEnum ViewOrientation,
    [In] DrawingViewStyleEnum ViewStyle,
    [MarshalAs(UnmanagedType.BStr), In] string ModelViewName = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ArbitraryCamera,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object AdditionalOptions);

  [DispId(117442306 /*0x07000702*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DrawingView _AddProjectedView(
    [MarshalAs(UnmanagedType.Interface), In] DrawingView ParentView,
    [MarshalAs(UnmanagedType.Interface), In] Point2d Position,
    [In] ViewOrientationTypeEnum ViewOrientation,
    [In] DrawingViewStyleEnum ViewStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Scale);

  /// <summary>Method that creates a projected .</summary>
  /// <param name="ParentView">
  ///     <summary>Input object that specifies the base parent view of the projected view.</summary>
  /// </param>
  /// <param name="Position">
  ///     <summary>Input Point2d that specifies the placement point of the view on the sheet.</summary>
  /// </param>
  /// <param name="ViewStyle">
  ///     <summary>Input DrawingViewStyleEnum the specifies the display style of the geometry within the view.</summary>
  /// </param>
  /// <param name="Scale">
  ///     <summary>Optional input Variant that specifies the drawing view scale factor. If this argument is not specified, the scale is derived from the ParentView.</summary>
  /// </param>
  /// <returns />
  [DispId(117442310 /*0x07000706*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DrawingView AddProjectedView(
    [MarshalAs(UnmanagedType.Interface), In] DrawingView ParentView,
    [MarshalAs(UnmanagedType.Interface), In] Point2d Position,
    [In] DrawingViewStyleEnum ViewStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Scale);

  [DispId(117442307 /*0x07000703*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DrawingView AddAssociativeDraftView(
    [MarshalAs(UnmanagedType.Interface), In] _Document Model,
    [MarshalAs(UnmanagedType.Interface), In] Point2d Position,
    [In] double Scale = 1.0,
    [MarshalAs(UnmanagedType.BStr), In] string Name = "");

  /// <summary>Method that creates a new draft . The newly created DrawingView is returned.</summary>
  /// <param name="Scale">
  ///     <summary>Optional input Double that specifies the drawing view scale factor. If not specified, a default value of 1.0 is used.</summary>
  /// </param>
  /// <param name="Name">
  ///     <summary>Optional input String that defines the editable portion of the drawing view name that is displayed within the browser.</summary>
  /// </param>
  /// <returns />
  [DispId(117442308 /*0x07000704*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DrawingView AddDraftView([In] double Scale = 1.0, [MarshalAs(UnmanagedType.BStr), In] string Name = "");

  /// <summary>Method that creates a section drawing view.</summary>
  /// <param name="ParentView">
  ///     <summary>Input DrawingView object that specifies the base parent view of the projected view.</summary>
  /// </param>
  /// <param name="SectionLineSketch">
  ///                 <summary>Input DrawingSketch object that contains the profile that will be used to define the section line of the view. The DrawingSketch should be associated with the parent DrawingView (i.e. from parent DrawingView.Sketches). The choice between the projected and aligned methods is made automatically based on the following rules. The method can be changed after creation using SectionDrawingView.UseAlignedMethod property.
  /// One line - Full Section View - Projected method
  /// Two perpendicular lines - Half Section View - Projected method
  /// Two non-perpendicular lines - Aligned Section View
  /// Three or more lines - Offset Section View - Projected method </summary>
  ///             </param>
  /// <param name="Position">
  ///     <summary>Input Point2d that specifies the placement point of the view on the sheet.</summary>
  /// </param>
  /// <param name="ViewStyle">
  ///     <summary>Input DrawingViewStyleEnum the specifies the display style of the geometry within the view.</summary>
  /// </param>
  /// <param name="Scale">
  ///     <summary>Optional input Double that specifies the drawing view scale factor. If this argument is not specified, the scale is derived from the ParentView.</summary>
  /// </param>
  /// <param name="ShowLabel">
  ///     <summary>Optional input Boolean that specifies whether to display or hide the view label. The default is True indicating that the label will be displayed.</summary>
  /// </param>
  /// <param name="Name">
  ///     <summary>Optional input String that defines the editable portion of the drawing view name that is displayed within the browser.</summary>
  /// </param>
  /// <param name="Reserved">
  ///     <summary>Optional input Boolean reserved for future use.</summary>
  /// </param>
  /// <param name="FullDepth">
  ///     <summary>Optional input Boolean that specifies whether to use full section depth. A value of True indicates full section depth. If False, the SectionDepth argument needs to be supplied.</summary>
  /// </param>
  /// <param name="SectionDepth">
  ///     <summary>Input Variant that defines the section depth. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(117442309 /*0x07000705*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SectionDrawingView AddSectionView(
    [MarshalAs(UnmanagedType.Interface), In] DrawingView ParentView,
    [MarshalAs(UnmanagedType.Interface), In] DrawingSketch SectionLineSketch,
    [MarshalAs(UnmanagedType.Interface), In] Point2d Position,
    [In] DrawingViewStyleEnum ViewStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Scale,
    [In] bool ShowLabel = true,
    [MarshalAs(UnmanagedType.BStr), In] string Name = "",
    [In] bool Reserved = true,
    [In] bool FullDepth = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object SectionDepth);

  /// <summary>Method that creates a detail drawing view. This method fails if the parent sheet is not active.</summary>
  /// <param name="ParentView">
  ///     <summary>DrawingView object that specifies the base parent view of the projected view.</summary>
  /// </param>
  /// <param name="Position">
  ///     <summary>Input Point2d that specifies the placement point of the view on the sheet.</summary>
  /// </param>
  /// <param name="ViewStyle">
  ///     <summary>DrawingViewStyleEnum the specifies the display style of the geometry within the view.</summary>
  /// </param>
  /// <param name="CircularFence">
  ///     <summary>Boolean that specifies whether to use a circular fence or a rectangular fence. Specify True for circular and False for rectangular.</summary>
  /// </param>
  /// <param name="FenceCenterOrCornerOne">
  ///     <summary>Point2d object that specifies the center point for a circular fence or the first corner for a rectangular fence.</summary>
  /// </param>
  /// <param name="FenceRadiusOrCornerTwo">
  ///     <summary>Specifies the radius of a circular fence or input Point2d object that specifies the second corner for a rectangular fence.</summary>
  /// </param>
  /// <param name="AttachPoint">
  ///     <summary>Optional input GeometryIntent object that specifies the geometry to attach the detail view to. If not specified, the detail view is unattached and can be moved around.</summary>
  /// </param>
  /// <param name="Scale">
  ///     <summary>Optional input Double that specifies the drawing view scale factor. If this argument is not specified, the scale is derived from the ParentView.</summary>
  /// </param>
  /// <param name="ShowLabel">
  ///     <summary>Optional input Boolean that specifies whether to display or hide the view label. The default is True indicating that the label will be displayed.</summary>
  /// </param>
  /// <param name="Name">
  ///     <summary>Optional input String that defines the editable portion of the drawing view name that is displayed within the browser.</summary>
  /// </param>
  /// <param name="Reserved">
  ///     <summary>Optional input Boolean reserved for future use.</summary>
  /// </param>
  /// <returns />
  [DispId(117442312 /*0x07000708*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DetailDrawingView AddDetailView(
    [MarshalAs(UnmanagedType.Interface), In] DrawingView ParentView,
    [MarshalAs(UnmanagedType.Interface), In] Point2d Position,
    [In] DrawingViewStyleEnum ViewStyle,
    [In] bool CircularFence,
    [MarshalAs(UnmanagedType.Interface), In] Point2d FenceCenterOrCornerOne,
    [MarshalAs(UnmanagedType.Struct), In] object FenceRadiusOrCornerTwo,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object AttachPoint,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Scale,
    [In] bool ShowLabel = true,
    [MarshalAs(UnmanagedType.BStr), In] string Name = "",
    [In] bool Reserved = true);

  /// <summary>Method that creates an auxiliary drawing view.</summary>
  /// <param name="ParentView">
  ///     <summary>Input DrawingView object that specifies the parent view of the auxiliary view.</summary>
  /// </param>
  /// <param name="OrientationEdge">
  ///     <summary>Input DrawingCurve object that specifies the orientation of the auxiliary view. This must be a linear DrawingCurve from the parent view, else the method returns an error.</summary>
  /// </param>
  /// <param name="Position">
  ///     <summary>Input Point2d that specifies the placement point of the view on the sheet.</summary>
  /// </param>
  /// <param name="ViewStyle">
  ///     <summary>Input DrawingViewStyleEnum the specifies the display style of the geometry within the view. Valid values are kHiddenLineDrawingViewStyle, kHiddenLineRemovedDrawingViewStyle, kShadedDrawingViewStyle, kShadedHiddenLineDrawingViewStyle and kFromBaseDrawingViewStyle.</summary>
  /// </param>
  /// <param name="Scale">
  ///                 <summary>Optional input that specifies the drawing view scale factor. This can be either specified as a Double or a String.
  /// Examples: 2.0, "5:1", "1/2", etc.
  /// If this argument is not specified, the scale is derived from the ParentView.</summary>
  ///             </param>
  /// <param name="ShowLabel">
  ///     <summary>Optional input Boolean that specifies whether to display or hide the view label. The default is True indicating that the label will be displayed.</summary>
  /// </param>
  /// <param name="Name">
  ///     <summary>Optional input String that defines the editable portion of the drawing view name that is displayed within the browser.</summary>
  /// </param>
  /// <returns />
  [DispId(117442313 /*0x07000709*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DrawingView AddAuxiliaryView(
    [MarshalAs(UnmanagedType.Interface), In] DrawingView ParentView,
    [MarshalAs(UnmanagedType.Interface), In] DrawingCurve OrientationEdge,
    [MarshalAs(UnmanagedType.Interface), In] Point2d Position,
    [In] DrawingViewStyleEnum ViewStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Scale,
    [In] bool ShowLabel = true,
    [MarshalAs(UnmanagedType.BStr), In] string Name = "");

  /// <summary>Method that creates an overlay drawing view.</summary>
  /// <param name="ParentView">
  ///     <summary>Input DrawingView object that specifies the parent view of the overlay view. The parent view must be a base view, projected view or an auxiliary view of an assembly, else the method returns an error.</summary>
  /// </param>
  /// <param name="PositionalRepresentation">
  ///     <summary>Input String that specifies the positional representation to use for the overlay view. The input string must the name of an existing position representation in the assembly referenced by the parent view. The method returns a failure if a representation with this name is not found in the referenced assembly.</summary>
  /// </param>
  /// <param name="DesignViewRepresentation">
  ///     <summary>Input String that specifies the design view representation to use for the overlay view. The input string must the name of an existing design view representation in the assembly referenced by the parent view. In addition, 'Nothing Visible' and 'All Visible' can also be provided. The method returns a failure if a representation with this name is not found in the referenced assembly.</summary>
  /// </param>
  /// <param name="DesignViewAssociative">
  ///     <summary>Input Boolean that indicates whether to associatively apply the design view representation. If set to True, any changes to the design view in the referenced assembly will show in this view.</summary>
  /// </param>
  /// <param name="ViewStyle">
  ///     <summary>Input DrawingViewStyleEnum the specifies the display style of the geometry within the view. Valid values are kHiddenLineDrawingViewStyle, kHiddenLineRemovedDrawingViewStyle, kShadedDrawingViewStyle, kShadedHiddenLineDrawingViewStyle and kFromBaseDrawingViewStyle.</summary>
  /// </param>
  /// <param name="ShowLabel">
  ///     <summary>Optional input Boolean that specifies whether to display or hide the view label. The default is True indicating that the label will be displayed.</summary>
  /// </param>
  /// <param name="Name">
  ///     <summary>Optional input String that defines the editable portion of the drawing view name that is displayed within the browser. If not specified, the name of the input positional representation is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117442314 /*0x0700070A*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DrawingView AddOverlayView(
    [MarshalAs(UnmanagedType.Interface), In] DrawingView ParentView,
    [MarshalAs(UnmanagedType.BStr), In] string PositionalRepresentation,
    [MarshalAs(UnmanagedType.BStr), In] string DesignViewRepresentation,
    [In] bool DesignViewAssociative,
    [In] DrawingViewStyleEnum ViewStyle,
    [In] bool ShowLabel = true,
    [MarshalAs(UnmanagedType.BStr), In] string Name = "");

  /// <summary>Method that creates an overlay drawing view.</summary>
  /// <param name="ParentView">
  ///     <summary>Input DrawingView object that specifies the parent view of the overlay view.  The parent view must be a base view, projected view or an auxiliary view of an assembly, else the method returns an error.</summary>
  /// </param>
  /// <param name="ModelState">
  ///     <summary>Input String that specifies the model state to use for the overlay view. The input string must the name of an existing model state in the assembly referenced by the parent view.  The method returns a failure if a model state with this name is not found in the referenced assembly.</summary>
  /// </param>
  /// <param name="PositionalRepresentation">
  ///     <summary>Input String that specifies the positional representation to use for the overlay view. The input string must the name of an existing position representation in the assembly referenced by the parent view.  The method returns a failure if a representation with this name is not found in the referenced assembly.</summary>
  /// </param>
  /// <param name="DesignViewRepresentation">
  ///     <summary>Input String that specifies the design view representation to use for the overlay view. The input string must the name of an existing design view representation in the assembly referenced by the parent view.  In addition, “Nothing Visible” and “All Visible” can also be provided.  The method returns a failure if a representation with this name is not found in the referenced assembly.</summary>
  /// </param>
  /// <param name="DesignViewAssociative">
  ///     <summary>Input Boolean that indicates whether to associatively apply the design view representation.  If set to True, any changes to the design view in the referenced assembly will show in this view.</summary>
  /// </param>
  /// <param name="ViewStyle">
  ///     <summary>Input DrawingViewStyleEnum the specifies the display style of the geometry within the view.  Valid values are kHiddenLineDrawingViewStyle, kHiddenLineRemovedDrawingViewStyle, kShadedDrawingViewStyle, kShadedHiddenLineDrawingViewStyle and kFromBaseDrawingViewStyle.</summary>
  /// </param>
  /// <param name="ShowLabel">
  ///     <summary>Optional input Boolean that specifies whether to display or hide the view label.  The default is True indicating that the label will be displayed.</summary>
  /// </param>
  /// <param name="Name">
  ///     <summary>Optional input String that defines the editable portion of the drawing view name that is displayed within the browser.  If not specified, the name of the input positional representation is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117442315 /*0x0700070B*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DrawingView AddOverlayView2(
    [MarshalAs(UnmanagedType.Interface), In] DrawingView ParentView,
    [MarshalAs(UnmanagedType.BStr), In] string ModelState,
    [MarshalAs(UnmanagedType.BStr), In] string PositionalRepresentation,
    [MarshalAs(UnmanagedType.BStr), In] string DesignViewRepresentation,
    [In] bool DesignViewAssociative,
    [In] DrawingViewStyleEnum ViewStyle,
    [In] bool ShowLabel = true,
    [MarshalAs(UnmanagedType.BStr), In] string Name = "");

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(117442305 /*0x07000701*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DrawingView _AddBaseView(
    [MarshalAs(UnmanagedType.Interface), In] _Document Model,
    [MarshalAs(UnmanagedType.Interface), In] Point2d Position,
    [In] double Scale,
    [In] ViewOrientationTypeEnum ViewOrientation,
    [In] DrawingViewStyleEnum ViewStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ViewFileName,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ViewName,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ArbitraryCamera,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object AdditionalOptions);
}
