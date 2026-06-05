// Decompiled with JetBrains decompiler
// Type: Inventor.GeneralDimensions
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

/// <summary>The GeneralDimensions collection object provides access to all of the general dimensions ( objects) on the sheet.</summary>
[Guid("A0F72CD2-B7A3-4EBA-9CDB-47F42BC74777")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface GeneralDimensions : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  GeneralDimension this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that retrieves sketch and/or model dimensions into the drawing.</summary>
  /// <param name="ViewOrSketch">
  ///     <summary>Input object that specifies the DrawingView or the DrawingSketch object to retrieve dimensions from. If a DrawingSketch object is specified, it must be owned by a Sheet. A DrawingSketch owned by a drawing view is invalid input.</summary>
  /// </param>
  /// <param name="DimensionsToRetrieve">
  ///     <summary>Optional input ObjectCollection that specifies the dimensions to retrieve. If not specified, all dimensions from the specified view or sketch are retrieved. If specified, the collection can contain sketch constraint objects or their proxies that derive from DimensionConstraint, FeatureDimension objects or FeatureDimensionProxy objects. The objects must belong to the view or sketch specified in the first argument, else an error will occur.</summary>
  /// </param>
  /// <returns />
  [DispId(117455105)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  GeneralDimensionsEnumerator Retrieve([MarshalAs(UnmanagedType.IDispatch), In] object ViewOrSketch, [MarshalAs(UnmanagedType.Struct), In, Optional] object DimensionsToRetrieve);

  /// <summary>Method that creates a linear dimension. Valid intent combinations are: Two points, Two curves, Point and a curve, One linear curve, One arc curve (with DimensionType set to kAlignedDimensionType for chord length and kArcLengthDimensionType for arc length).</summary>
  /// <param name="TextOrigin">
  ///     <summary>Object that specifies the position of the dimension text on sheet.</summary>
  /// </param>
  /// <param name="IntentOne">
  ///     <summary>Object that specifies the first geometry to dimension. The GeometryIntent object can be created using the CreateGeometryIntent method on the Sheet object.</summary>
  /// </param>
  /// <param name="IntentTwo">
  ///     <summary>Object that specifies the second geometry to dimension. This argument must be specified if the first geometry intent is a point. The GeometryIntent object can be created using the CreateGeometryIntent method on the Sheet object.</summary>
  /// </param>
  /// <param name="DimensionType">
  ///     <summary>Specifies the linear dimension type. Valid values (based on the input intents) are kAlignedDimensionType, kHorizontalDimensionType, kVerticalDimensionType, kArcLengthDimensionType, kSymmetricDimensionType and kDiametricDimensionType. If not specified, the argument defaults to kAlignedDimensionType. An error will occur if the specified type is invalid for the input intents. For instance, kHorizontalDimensionType is invalid for a vertical dimension and kSymmetricDimensionType &amp; kDiametricDimensionType are invalid if only the first intent (an edge) is specified. kArcLengthDimensionType is only valid if two intents are supplied and they represent end points of an arc or a single intent is supplied and it represents an arc.</summary>
  /// </param>
  /// <param name="ArrowheadsInside">
  ///     <summary>Indicates whether to place the dimension line arrows inside or outside. If not specified, this argument defaults to True indicating that arrowheads will be place inside (if possible).</summary>
  /// </param>
  /// <param name="DimensionStyle">
  ///     <summary>Object that specifies the dimension style to use for the dimension. If not specified, the style defined by the active standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Object that specifies the layer to use for the dimension. If not specified, the layer defined by the active standard is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117455106)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  LinearGeneralDimension AddLinear(
    [MarshalAs(UnmanagedType.Interface), In] Point2d TextOrigin,
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent IntentOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object IntentTwo,
    [In] DimensionTypeEnum DimensionType = DimensionTypeEnum.kAlignedDimensionType,
    [In] bool ArrowheadsInside = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DimensionStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);

  /// <summary>Method that creates an angular dimension. Valid intent combinations are Three points, Two non-parallel linear curves, One arc curve.</summary>
  /// <param name="TextOrigin">
  ///     <summary>Object that specifies the position of the dimension text on sheet.</summary>
  /// </param>
  /// <param name="IntentOne">
  ///     <summary>Object that specifies the first geometry to dimension. The GeometryIntent object can be created using the CreateGeometryIntent method on the Sheet object.</summary>
  /// </param>
  /// <param name="IntentTwo">
  ///     <summary>Object that specifies the second geometry to dimension. If three point intents are provided, this input indicates the apex point of the angle. The GeometryIntent object can be created using the CreateGeometryIntent method on the Sheet object.</summary>
  /// </param>
  /// <param name="IntentThree">
  ///     <summary>Object that specifies the third geometry to dimension. This argument must be specified if the first and second geometry intents are points. The GeometryIntent object can be created using the CreateGeometryIntent method on the Sheet object.</summary>
  /// </param>
  /// <param name="ArrowheadsInside">
  ///     <summary>Indicates whether to place the dimension line arrows inside or outside. If not specified, this argument defaults to True indicating that arrowheads will be place inside (if possible).</summary>
  /// </param>
  /// <param name="UseQuadrant">
  ///     <summary>Optional input Boolean that indicates whether to use the quadrant in which the input text point lies to decide which angle to dimension. If not specified, the argument defaults to True. If a single (arc) intent is provided as input, this argument is ignored and assumed to be False.</summary>
  /// </param>
  /// <param name="OppositeAngle">
  ///     <summary>Indicates whether to dimension the opposite angle. If not specified, the argument defaults to False.</summary>
  /// </param>
  /// <param name="DimensionStyle">
  ///     <summary>Object that specifies the dimension style to use for the dimension. If not specified, the style defined by the active standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Object that specifies the layer to use for the dimension. If not specified, the layer defined by the active standard is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117455107)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AngularGeneralDimension AddAngular(
    [MarshalAs(UnmanagedType.Interface), In] Point2d TextOrigin,
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent IntentOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object IntentTwo,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object IntentThree,
    [In] bool ArrowheadsInside = true,
    [In] bool UseQuadrant = true,
    [In] bool OppositeAngle = false,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DimensionStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);

  /// <summary>Method that creates a radius dimension.</summary>
  /// <param name="TextOrigin">
  ///     <summary>Specifies the position of the dimension text on sheet.</summary>
  /// </param>
  /// <param name="Intent">
  ///     <summary>Specifies the arc or circle to dimension. A parameter along the curve should be specified in the intent. If not, a default is assumed. The GeometryIntent object can be created using the CreateGeometryIntent method on the Sheet object.</summary>
  /// </param>
  /// <param name="ArrowheadsInside">
  ///     <summary>Indicates whether to place the dimension line arrows inside or outside. If not specified, this argument defaults to False indicating that arrowheads will be place outside.</summary>
  /// </param>
  /// <param name="LeaderFromCenter">
  ///     <summary>Indicates whether the leader starts from the center of the arc or the circle. If not specified, the argument defaults to False indicating that the leader will not start from the center. This argument is ignored and defaulted to True if the ArrowheadsInside argument is specified to be True.</summary>
  /// </param>
  /// <param name="Jogged">
  ///     <summary>Indicates whether the dimension is jogged. If not specified, the argument defaults to False.</summary>
  /// </param>
  /// <param name="DimensionStyle">
  ///     <summary>Specifies the dimension style to use for the dimension. If not specified, the style defined by the active standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Specifies the layer to use for the dimension. If not specified, the layer defined by the active standard is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117455108)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RadiusGeneralDimension AddRadius(
    [MarshalAs(UnmanagedType.Interface), In] Point2d TextOrigin,
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent Intent,
    [In] bool ArrowheadsInside = false,
    [In] bool LeaderFromCenter = false,
    [In] bool Jogged = false,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DimensionStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);

  /// <summary>Method that creates a diameter dimension.</summary>
  /// <param name="TextOrigin">
  ///     <summary>Specifies the position of the dimension text on sheet.</summary>
  /// </param>
  /// <param name="Intent">
  ///     <summary>Specifies the arc or circle to dimension. A parameter along the curve should be specified in the intent. If not, a default is assumed. The GeometryIntent object can be created using the CreateGeometryIntent method on the Sheet object.</summary>
  /// </param>
  /// <param name="ArrowheadsInside">
  ///     <summary>Indicates whether to place the dimension line arrows inside or outside. If not specified, this argument defaults to False indicating that arrowheads will be place outside.</summary>
  /// </param>
  /// <param name="LeaderFromCenter">
  ///     <summary>Indicates whether the leader starts from the center of the arc or the circle. If not specified, the argument defaults to False indicating that the leader will not start from the center.</summary>
  /// </param>
  /// <param name="SingleDimensionLine">
  ///     <summary>Indicates whether to use a single dimension line. If not specified, the argument defaults to True indicating a single dimension line will be used.</summary>
  /// </param>
  /// <param name="DimensionStyle">
  ///     <summary>Specifies the dimension style to use for the dimension. If not specified, the style defined by the active standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Specifies the layer to use for the dimension. If not specified, the layer defined by the active standard is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117455109)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DiameterGeneralDimension AddDiameter(
    [MarshalAs(UnmanagedType.Interface), In] Point2d TextOrigin,
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent Intent,
    [In] bool ArrowheadsInside = false,
    [In] bool LeaderFromCenter = false,
    [In] bool SingleDimensionLine = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DimensionStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);

  /// <summary>Method that returns a collection of objects that represent the valid set of model dimensions that can be retrieved into the input drawing view.</summary>
  /// <param name="View">
  ///     <summary>Input DrawingView object that is to be queried for retrievable dimensions.</summary>
  /// </param>
  /// <param name="ModelObject">
  ///     <summary>Optional input object from the model referenced by the drawing view that specifies a filter for this method. If specified, only the dimensions related to this object will be returned. Valid inputs include PlanarSketch, any of the objects that derive from PartFeature, ComponentOccurrence and the proxies to all these objects. If not specified, all the valid dimensions for the input view are returned.</summary>
  /// </param>
  /// <returns />
  [DispId(117455110)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectCollection GetRetrievableDimensions([MarshalAs(UnmanagedType.Interface), In] DrawingView View, [MarshalAs(UnmanagedType.Struct), In, Optional] object ModelObject);

  /// <summary>Creates a linear foreshortened dimension on the drawing sheet.</summary>
  /// <param name="TextOrigin">
  ///     <summary>Input Point2d object that specifies the position of the dimension text on sheet.</summary>
  /// </param>
  /// <param name="IntentOne">
  ///     <summary>Input GeometryIntent object that specifies the first geometry to dimension. The GeometryIntent object can be created using the CreateGeometryIntent method on the Sheet object.</summary>
  /// </param>
  /// <param name="IntentTwo">
  ///     <summary>Input GeometryIntent object that specifies the second geometry to dimension. The GeometryIntent object can be created using the CreateGeometryIntent method on the Sheet object.</summary>
  /// </param>
  /// <param name="HideSecondArrowhead">
  ///     <summary>Optional input Boolean that specifies whether hide the second arrowhead of the dimension.</summary>
  /// </param>
  /// <param name="DimensionStyle">
  ///     <summary>Optional input DimensionStyle object that specifies the dimension style to use for the dimension. If not specified, the style defined by the active standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Optional input Layer object that specifies the layer to use for the dimension. If not specified, the layer defined by the active standard is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117455111)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  LinearGeneralDimension AddLinearForeshortened(
    [MarshalAs(UnmanagedType.Interface), In] Point2d TextOrigin,
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent IntentOne,
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent IntentTwo,
    [In] bool HideSecondArrowhead = false,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DimensionStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);

  /// <summary>Creates an arc length foreshortened dimension on the drawing sheet.</summary>
  /// <param name="TextOrigin">
  ///     <summary>Input Point2d object that specifies the position of the dimension text on sheet.</summary>
  /// </param>
  /// <param name="IntentOne">
  ///     <summary>Input GeometryIntent object that specifies the first geometry to dimension. The GeometryIntent object can be created using the CreateGeometryIntent method on the Sheet object.</summary>
  /// </param>
  /// <param name="IntentTwo">
  ///     <summary>Optional input GeometryIntent object that specifies the second geometry to dimension. The GeometryIntent object can be created using the CreateGeometryIntent method on the Sheet object.</summary>
  /// </param>
  /// <param name="IntentThree">
  ///     <summary>Optional input GeometryIntent object that specifies the third geometry to dimension. This argument must be specified if the first and second geometry intents are points.The GeometryIntent object can be created using the CreateGeometryIntent method on the Sheet object.</summary>
  /// </param>
  /// <param name="VirtualArcPosition">
  ///     <summary>Optional input GeometryIntent object that specifies the virtual arc’s position for dimension. The GeometryIntent object can be created using the CreateGeometryIntent method on the Sheet object.</summary>
  /// </param>
  /// <param name="HideSecondArrowhead">
  ///     <summary>Optional input Boolean that specifies whether hide the second arrowhead of the dimension.</summary>
  /// </param>
  /// <param name="UseQuadrant">
  ///     <summary>Optional input Boolean that indicates whether to use the quadrant in which the input text point lies to decide which angle to dimension.  If not specified, the argument defaults to True.  If a single (arc) intent is provided as input, this argument is ignored and assumed to be False.</summary>
  /// </param>
  /// <param name="OppositeAngle">
  ///     <summary>Optional input Boolean that indicates whether to dimension the opposite angle.  If not specified, the argument defaults to False.</summary>
  /// </param>
  /// <param name="DimensionStyle">
  ///     <summary>Optional input DimensionStyle object that specifies the dimension style to use for the dimension. If not specified, the style defined by the active standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Optional input Layer object that specifies the layer to use for the dimension. If not specified, the layer defined by the active standard is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117455112)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  LinearGeneralDimension AddArcLengthForeshortened(
    [MarshalAs(UnmanagedType.Interface), In] Point2d TextOrigin,
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent IntentOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object IntentTwo,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object IntentThree,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object VirtualArcPosition,
    [In] bool HideSecondArrowhead = false,
    [In] bool UseQuadrant = true,
    [In] bool OppositeAngle = false,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DimensionStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);

  /// <summary>Creates an angular foreshortened dimension on the drawing sheet.</summary>
  /// <param name="TextOrigin">
  ///     <summary>Input Point2d object that specifies the position of the dimension text on sheet.</summary>
  /// </param>
  /// <param name="IntentOne">
  ///     <summary>Input GeometryIntent object that specifies the first geometry to dimension. The GeometryIntent object can be created using the CreateGeometryIntent method on the Sheet object.</summary>
  /// </param>
  /// <param name="IntentTwo">
  ///     <summary>Optional input GeometryIntent object that specifies the second geometry to dimension. If three point intents are provided, this input indicates the apex point of the angle.  The GeometryIntent object can be created using the CreateGeometryIntent method on the Sheet object.</summary>
  /// </param>
  /// <param name="IntentThree">
  ///     <summary>Optional input GeometryIntent object that specifies the third geometry to dimension. This argument must be specified if the first and second geometry intents are points.The GeometryIntent object can be created using the CreateGeometryIntent method on the Sheet object.</summary>
  /// </param>
  /// <param name="HideSecondArrowhead">
  ///     <summary>Optional input Boolean that specifies whether hide the second arrowhead of the dimension.</summary>
  /// </param>
  /// <param name="UseQuadrant">
  ///     <summary>Optional input Boolean that indicates whether to use the quadrant in which the input text point lies to decide which angle to dimension.  If not specified, the argument defaults to True.  If a single (arc) intent is provided as input, this argument is ignored and assumed to be False.</summary>
  /// </param>
  /// <param name="OppositeAngle">
  ///     <summary>Optional input Boolean that indicates whether to dimension the opposite angle.  If not specified, the argument defaults to False.</summary>
  /// </param>
  /// <param name="DimensionStyle">
  ///     <summary>Optional input DimensionStyle object that specifies the dimension style to use for the dimension. If not specified, the style defined by the active standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Optional input Layer object that specifies the layer to use for the dimension. If not specified, the layer defined by the active standard is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117455113)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AngularGeneralDimension AddAngularForeshortened(
    [MarshalAs(UnmanagedType.Interface), In] Point2d TextOrigin,
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent IntentOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object IntentTwo,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object IntentThree,
    [In] bool HideSecondArrowhead = false,
    [In] bool UseQuadrant = true,
    [In] bool OppositeAngle = false,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DimensionStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);

  /// <summary>Creates a linear dimension on the drawing sheet.</summary>
  /// <param name="TextOrigin">
  ///     <summary>Input Point2d object that specifies the position of the dimension text on sheet.</summary>
  /// </param>
  /// <param name="IntentOne">
  ///     <summary>Input GeometryIntent object that specifies the first geometry to dimension. The GeometryIntent object can be created using the CreateGeometryIntent method on the Sheet object.</summary>
  /// </param>
  /// <param name="IntentTwo">
  ///     <summary>Optional input GeometryIntent object that specifies the second geometry to dimension. The GeometryIntent object can be created using the CreateGeometryIntent method on the Sheet object.</summary>
  /// </param>
  /// <param name="DimensionType">
  ///     <summary>Optional input DimensionTypeEnum that specifies the linear dimension type.  Valid values (based on the input intents) are kAlignedDimensionType, kHorizontalDimensionType, kVerticalDimensionType, kArcLengthDimensionType, kSymmetricDimensionType, kDiametricDimensionType, kAlignedToCurveDimensionType and kNormalToCurveDimensionType.  If not specified, the argument defaults to kAlignedDimensionType.  An error will occur if the specified type is invalid for the input intents.  For instance, kHorizontalDimensionType is invalid for a vertical dimension and kSymmetricDimensionType &amp; kDiametricDimensionType are invalid if only the first intent (an edge) is specified.  kArcLengthDimensionType is only valid if two intents are supplied and they represent end points of an arc or a single intent is supplied and it represents an arc.</summary>
  /// </param>
  /// <param name="AlignmentGeometry">
  ///     <summary>Optional input linear geometry object to align the dimension. Valid objects are DrawingCurve and SketchLine in the same DrawingView as the dimension. This is only applicable if the DimensionType is set to kAlignedToCurveDimensionType or kNormalToCurveDimensionType.</summary>
  /// </param>
  /// <param name="ArrowheadsInside">
  ///     <summary>Optional input Boolean that indicates whether to place the dimension line arrows inside or outside.  If not specified, this argument defaults to True indicating that arrowheads will be place inside (if possible).</summary>
  /// </param>
  /// <param name="DimensionStyle">
  ///     <summary>Optional input DimensionStyle object that specifies the dimension style to use for the dimension. If not specified, the style defined by the active standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Optional input Layer object that specifies the layer to use for the dimension. If not specified, the layer defined by the active standard is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117455114)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  LinearGeneralDimension AddLinear2(
    [MarshalAs(UnmanagedType.Interface), In] Point2d TextOrigin,
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent IntentOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object IntentTwo,
    [In] DimensionTypeEnum DimensionType = DimensionTypeEnum.kAlignedDimensionType,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object AlignmentGeometry,
    [In] bool ArrowheadsInside = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DimensionStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);
}
