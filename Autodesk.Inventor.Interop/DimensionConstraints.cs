// Decompiled with JetBrains decompiler
// Type: Inventor.DimensionConstraints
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

/// <summary>The DimensionConstraints object provides access to all the dimension sketch constraints ( objects) in a sketch and provides methods to create additional dimension sketch constraints.</summary>
[Guid("C173A075-012F-11D5-8DEA-0010B541CAA8")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface DimensionConstraints : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  DimensionConstraint this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that creates a new offset dimension constraint between two entities.</summary>
  /// <param name="Line">
  ///     <summary>Input SketchLine object.</summary>
  /// </param>
  /// <param name="Entity">
  ///     <summary>Input sketch entity. This must be either a or SketchPoint object. If creating a linear diameter dimension and Entity is a SketchLine, then Entity is used as the centerline. If Entity is a SketchPoint, then Line is used as the centerline.</summary>
  /// </param>
  /// <param name="TextPoint">
  ///     <summary>Input object that defines the position of the dimension text.</summary>
  /// </param>
  /// <param name="LinearDiameter">
  ///     <summary>Input Boolean that specifies whether the dimension should be a standard distance dimension or be displayed as a linear diameter dimension.</summary>
  /// </param>
  /// <param name="Driven">
  ///     <summary>Optional input Boolean that specifies whether the dimension should be a driven or driving dimension. The default is False, which will create a driving dimension.</summary>
  /// </param>
  /// <returns />
  [DispId(83905281)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  OffsetDimConstraint AddOffset(
    [MarshalAs(UnmanagedType.Interface), In] SketchLine Line,
    [MarshalAs(UnmanagedType.Interface), In] SketchEntity Entity,
    [MarshalAs(UnmanagedType.Interface), In] Point2d TextPoint,
    [In] bool LinearDiameter,
    [In] bool Driven = false);

  /// <summary>Method that creates a new linear dimension constraint between two points.</summary>
  /// <param name="PointOne">
  ///     <summary>Input sketch point.</summary>
  /// </param>
  /// <param name="PointTwo">
  ///     <summary>Input sketch point.</summary>
  /// </param>
  /// <param name="Orientation">
  ///     <summary>Input constant that specifies if the dimension is horizontal, vertical, or aligned.</summary>
  /// </param>
  /// <param name="TextPoint">
  ///     <summary>Input object that defines the position of the dimension text.</summary>
  /// </param>
  /// <param name="Driven">
  ///     <summary>Optional input Boolean that specifies whether the dimension should be a driven or driving dimension. The default value is False, which causes a driving dimension constraint to be created.</summary>
  /// </param>
  /// <returns />
  [DispId(83905282)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TwoPointDistanceDimConstraint AddTwoPointDistance(
    [MarshalAs(UnmanagedType.Interface), In] SketchPoint PointOne,
    [MarshalAs(UnmanagedType.Interface), In] SketchPoint PointTwo,
    [In] DimensionOrientationEnum Orientation,
    [MarshalAs(UnmanagedType.Interface), In] Point2d TextPoint,
    [In] bool Driven = false);

  /// <summary>Method that creates a new angular dimension constraint between two lines.</summary>
  /// <param name="LineOne">
  ///     <summary>Input sketch line.</summary>
  /// </param>
  /// <param name="LineTwo">
  ///     <summary>Input sketch line.</summary>
  /// </param>
  /// <param name="TextPoint">
  ///     <summary>Input object that defines the position of the dimension text and which of the four possible quadrants to place the dimension within.</summary>
  /// </param>
  /// <param name="Driven">
  ///     <summary>Optional input Boolean that specifies whether the dimension should be a driven or driving dimension. The default value is False, which causes a driving dimension constraint to be created.</summary>
  /// </param>
  /// <returns />
  [DispId(83905283)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TwoLineAngleDimConstraint AddTwoLineAngle(
    [MarshalAs(UnmanagedType.Interface), In] SketchLine LineOne,
    [MarshalAs(UnmanagedType.Interface), In] SketchLine LineTwo,
    [MarshalAs(UnmanagedType.Interface), In] Point2d TextPoint,
    [In] bool Driven = false);

  /// <summary>Method that creates a new angular dimension constraint between three points.</summary>
  /// <param name="PointOne">
  ///     <summary>Input sketch point.</summary>
  /// </param>
  /// <param name="PointTwo">
  ///     <summary>Input sketch point. This point defines the vertex point of the angle.</summary>
  /// </param>
  /// <param name="PointThree">
  ///     <summary>Input sketch point.</summary>
  /// </param>
  /// <param name="TextPoint">
  ///     <summary>Input object that defines the position of the dimension text and which of the four possible quadrants to place the dimension within.</summary>
  /// </param>
  /// <param name="Driven">
  ///     <summary>Optional input Boolean that specifies whether the dimension should be a driven or driving dimension. The default value is False, which causes a driving dimension constraint to be created.</summary>
  /// </param>
  /// <returns />
  [DispId(83905284)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ThreePointAngleDimConstraint AddThreePointAngle(
    [MarshalAs(UnmanagedType.Interface), In] SketchPoint PointOne,
    [MarshalAs(UnmanagedType.Interface), In] SketchPoint PointTwo,
    [MarshalAs(UnmanagedType.Interface), In] SketchPoint PointThree,
    [MarshalAs(UnmanagedType.Interface), In] Point2d TextPoint,
    [In] bool Driven = false);

  /// <summary>Method that creates a new diameter dimension constraint on the input circle or arc.</summary>
  /// <param name="Entity">
  ///     <summary>Input or SketchArc object.</summary>
  /// </param>
  /// <param name="TextPoint">
  ///     <summary>Input object that defines the position of the dimension text.</summary>
  /// </param>
  /// <param name="Driven">
  ///     <summary>Optional input Boolean that specifies whether the dimension should be a driven or driving dimension. The default value is False, which causes a driving dimension constraint to be created.</summary>
  /// </param>
  /// <returns />
  [DispId(83905285)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DiameterDimConstraint AddDiameter([MarshalAs(UnmanagedType.Interface), In] SketchEntity Entity, [MarshalAs(UnmanagedType.Interface), In] Point2d TextPoint, [In] bool Driven = false);

  /// <summary>Method that creates a new radius dimension constraint on the input circle or arc.</summary>
  /// <param name="Entity">
  ///     <summary>Input or SketchArc object.</summary>
  /// </param>
  /// <param name="TextPoint">
  ///     <summary>Input object that defines the position of the dimension text.</summary>
  /// </param>
  /// <param name="Driven">
  ///     <summary>Optional input Boolean that specifies whether the dimension should be a driven or driving dimension. The default value is False, which causes a driving dimension constraint to be created.</summary>
  /// </param>
  /// <returns />
  [DispId(83905286)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RadiusDimConstraint AddRadius([MarshalAs(UnmanagedType.Interface), In] SketchEntity Entity, [MarshalAs(UnmanagedType.Interface), In] Point2d TextPoint, [In] bool Driven = false);

  /// <summary>Method that creates a new arc length dimension on the input arc.&amp;nbsp;This method will fail in the case where a driving dimension is specified and it will overconstrain the sketch.</summary>
  /// <param name="Entity">
  ///     <summary>Input SketchArc object.</summary>
  /// </param>
  /// <param name="TextPoint">
  ///     <summary>Input Point2d object that defines the position of the dimension text.</summary>
  /// </param>
  /// <param name="Driven">
  ///     <summary>Optional input Boolean that specifies whether the dimension should be a driven or driving dimension.  The default value is False, which causes a driving dimension constraint to be created.</summary>
  /// </param>
  /// <returns />
  [DispId(83905290)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ArcLengthDimConstraint AddArcLength([MarshalAs(UnmanagedType.Interface), In] SketchEntity Entity, [MarshalAs(UnmanagedType.Interface), In] Point2d TextPoint, [In] bool Driven = false);

  /// <summary>Method that creates a new tangent distance dimension constraint between the two input entities. The input entities can consist of two circles or a line and a circle. Arcs can also be used in place of the circles.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input , SketchArc, or SketchLine object. Both EntityOne and EntityTwo cannot be sketch lines, at least one must be an arc or circle.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input , SketchArc, or SketchLine object. Both EntityOne and EntityTwo cannot be sketch lines, at least one must be an arc or circle.</summary>
  /// </param>
  /// <param name="ProximityPointOne">
  ///     <summary>The supplied by this argument is used when EntityOne is a circle or arc. This point specifies which of the possible two tangent cases is used when creating the constraint. The closest tangent to the input point is used. If EntityOne is a line, this argument is ignored.</summary>
  /// </param>
  /// <param name="ProximityPointTwo">
  ///     <summary>The supplied by this argument is used when EntityTwo is a circle or arc. This point specifies which of the possible two tangent cases is used when creating the constraint. The closest tangent to the input point is used. If EntityTwo is a line, this argument is ignored.</summary>
  /// </param>
  /// <param name="TextPoint">
  ///     <summary>Input object that defines the position of the dimension text.</summary>
  /// </param>
  /// <param name="LinearDiameter">
  ///     <summary>In the case when either EntityOne or EntityTwo is a line, it is valid to specify that this constraint be placed as a linear diameter type of dimension. If neither EntityOne nor EntityTwo is a line, this argument is ignored.</summary>
  /// </param>
  /// <param name="Driven">
  ///     <summary>Optional input Boolean that specifies whether the dimension should be a driven or driving dimension. The default value is False, which causes a driving dimension constraint to be created.</summary>
  /// </param>
  /// <returns />
  [DispId(83905287)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TangentDistanceDimConstraint AddTangentDistance(
    [MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityOne,
    [MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityTwo,
    [MarshalAs(UnmanagedType.Interface), In] Point2d ProximityPointOne,
    [MarshalAs(UnmanagedType.Interface), In] Point2d ProximityPointTwo,
    [MarshalAs(UnmanagedType.Interface), In] Point2d TextPoint,
    [In] bool LinearDiameter,
    [In] bool Driven = false);

  /// <summary>Method that creates a new dimension constraint defining the major or minor radius of the ellipse. This method will fail in the case where a driving dimension is specified and it will overconstrain the sketch.</summary>
  /// <param name="Entity">
  ///     <summary>Input SketchEllipse or SketchEllipticalArc object.</summary>
  /// </param>
  /// <param name="MajorRadius">
  ///     <summary>Boolean that defines if the dimension is for the major or minor radius of the ellipse.</summary>
  /// </param>
  /// <param name="TextPoint">
  ///     <summary>Input Point2d object that defines the position of the dimension text. This also defines which side of the ellipse the dimension is placed on if the PositiveSide argument is not specified.</summary>
  /// </param>
  /// <param name="PositiveSide">
  ///     <summary>Optional input Boolean that specifies whether to dimension the positive or the negative side of the major/minor axis. If not specified, the position of the TextPoint defines which side the dimension is placed on.</summary>
  /// </param>
  /// <param name="Driven">
  ///     <summary>Optional input Boolean that specifies whether the dimension should be a driven or driving dimension. The default value is False, which causes a driving dimension constraint to be created.</summary>
  /// </param>
  /// <returns />
  [DispId(83905288)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  EllipseRadiusDimConstraint AddEllipseRadius(
    [MarshalAs(UnmanagedType.Interface), In] SketchEntity Entity,
    [In] bool MajorRadius,
    [MarshalAs(UnmanagedType.Interface), In] Point2d TextPoint,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object PositiveSide,
    [In] bool Driven = false);

  /// <summary>Creates a new offsetSpline dimension constraint between offset spline and the original spline.</summary>
  /// <param name="Line">
  ///     <summary>Input object.</summary>
  /// </param>
  /// <param name="TextPoint">
  ///     <summary>Input object that defines the position of the dimension text.</summary>
  /// </param>
  /// <param name="Driven">
  ///     <summary>Optional input Boolean that specifies whether the dimension should be a driven or driving dimension. The default is False, which will create a driving dimension.</summary>
  /// </param>
  /// <returns />
  [DispId(83905289)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  OffsetSplineDimConstraint AddOffsetSpline(
    [MarshalAs(UnmanagedType.Interface), In] SketchOffsetSpline Line,
    [MarshalAs(UnmanagedType.Interface), In] Point2d TextPoint,
    [In] bool Driven = false);
}
