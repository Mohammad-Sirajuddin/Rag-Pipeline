// Decompiled with JetBrains decompiler
// Type: Inventor.TransientGeometry
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Object through which all transient geometry objects are constructed. For more information, see the Transient Geometry overview.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("97ECB3AE-6C6E-4D8A-A91E-564314494EB8")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface TransientGeometry
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that creates a new Arc2d object. The object created is a transient mathematical object and is not displayed graphically.</summary>
  /// <param name="Center">
  ///     <summary>Input Point2d object that specifies the center of the arc. Length units are always centimeters.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Input Double that specifies the radius of the arc.</summary>
  /// </param>
  /// <param name="StartAngle">
  ///     <summary>Input Double that specifies the start angle of the arc. An angle of 0 is along the positive X axis of the sketch plane.</summary>
  /// </param>
  /// <param name="SweepAngle">
  ///     <summary>Input Double that specifies the sweep angle of the arc. The sweep direction is always counterclockwise.</summary>
  /// </param>
  /// <returns />
  [DispId(67126944)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Arc2d CreateArc2d([MarshalAs(UnmanagedType.Interface), In] Point2d Center, [In] double Radius, [In] double StartAngle, [In] double SweepAngle);

  /// <summary>Method that creates a new Arc2d object by three points. The object created is a transient mathematical object and is not displayed graphically.</summary>
  /// <param name="PointOne">
  ///     <summary>First of three points.</summary>
  /// </param>
  /// <param name="PointTwo">
  ///     <summary>Second of three points.</summary>
  /// </param>
  /// <param name="PointThree">
  ///     <summary>Third of three points.</summary>
  /// </param>
  /// <returns />
  [DispId(67126952)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Arc2d CreateArc2dByThreePoints([MarshalAs(UnmanagedType.Interface), In] Point2d PointOne, [MarshalAs(UnmanagedType.Interface), In] Point2d PointTwo, [MarshalAs(UnmanagedType.Interface), In] Point2d PointThree);

  /// <summary>Method that creates a new Arc3d object. The object created is a transient mathematical object and is not displayed graphically.</summary>
  /// <param name="Center">
  ///     <summary>Input Point object that defines the center of the arc.</summary>
  /// </param>
  /// <param name="Normal">
  ///     <summary>Input UnitVector that specifies the axis of the arc. The direction of this vector will also determine the direction of the start and sweep angles. Their direction is defined using the right\-hand rule relative to this vector.</summary>
  /// </param>
  /// <param name="ReferenceVector">
  ///     <summary>Input UnitVector that specifies the zero angle direction the start angle is relative to. Any vector is valid except one that is parallel to the axis vector.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Input Double that specifies the radius of the arc.</summary>
  /// </param>
  /// <param name="StartAngle">
  ///     <summary>Input Double that specifies the start angle of the arc. An angle of 0 is along the direction specified by the reference vector. The direction of the angle is defined using the right\-hand rule around the axis vector.</summary>
  /// </param>
  /// <param name="SweepAngle">
  ///     <summary>Input Double that specifies the sweep angle of the arc. The sweep direction is defined using the right\-hand rule around the axis vector.</summary>
  /// </param>
  /// <returns />
  [DispId(67126945)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Arc3d CreateArc3d(
    [MarshalAs(UnmanagedType.Interface), In] Point Center,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector Normal,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector ReferenceVector,
    [In] double Radius,
    [In] double StartAngle,
    [In] double SweepAngle);

  /// <summary>Method that creates a new Arc2d object by three points. The object created is a transient mathematical object and is not displayed graphically.</summary>
  /// <param name="PointOne">
  ///     <summary>First of three points.</summary>
  /// </param>
  /// <param name="PointTwo">
  ///     <summary>Second of three points.</summary>
  /// </param>
  /// <param name="PointThree">
  ///     <summary>Third of three points.</summary>
  /// </param>
  /// <returns />
  [DispId(67126953)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Arc3d CreateArc3dByThreePoints([MarshalAs(UnmanagedType.Interface), In] Point PointOne, [MarshalAs(UnmanagedType.Interface), In] Point PointTwo, [MarshalAs(UnmanagedType.Interface), In] Point PointThree);

  /// <summary>Method that creates a new EllipseFull object. The object created is a transient mathematical object and is not displayed graphically.</summary>
  /// <param name="Center">
  ///     <summary>Input Point object that specifies the center of the ellipse.</summary>
  /// </param>
  /// <param name="Normal">
  ///     <summary>Input UnitVector object that specifies the axis of the ellipse. The axis extends out of the ellipse.</summary>
  /// </param>
  /// <param name="MajorAxisVector">
  ///     <summary>Input Vector object that specifies the direction of the major axis of the ellipse.</summary>
  /// </param>
  /// <param name="MinorMajorRatio">
  ///     <summary>Input Double that specifies the ratio of the minor and major axes of the ellipse.</summary>
  /// </param>
  /// <returns />
  [DispId(67126946)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  EllipseFull CreateEllipseFull(
    [MarshalAs(UnmanagedType.Interface), In] Point Center,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector Normal,
    [MarshalAs(UnmanagedType.Interface), In] Vector MajorAxisVector,
    [In] double MinorMajorRatio);

  /// <summary>Method that creates a new EllipticalArc object. The object created is a transient mathematical object and is not displayed graphically</summary>
  /// <param name="Center">
  ///     <summary>Input Point object that specifies the center of the elliptical arc.</summary>
  /// </param>
  /// <param name="MajorAxis">
  ///     <summary>Input UnitVector object that specifies the direction of the major axis of the elliptical arc.</summary>
  /// </param>
  /// <param name="MinorAxis">
  ///     <summary>Input UnitVector object that specifies the direction of the minor axis of the elliptical arc.</summary>
  /// </param>
  /// <param name="MajorRadius">
  ///     <summary>Input Double that specifies the major radius of the elliptical arc.</summary>
  /// </param>
  /// <param name="MinorRadius">
  ///     <summary>Input Double that specifies the minor radius of the elliptical arc.</summary>
  /// </param>
  /// <param name="StartAngle">
  ///     <summary>Input Double that specifies start angle of the elliptical arc. The start angle is measured from the major axis vector using the right\-hand rule about the axis vector.</summary>
  /// </param>
  /// <param name="SweepAngle">
  ///     <summary>Input Double that specifies the sweep angle from the start angle in a direction defined using the right\-hand rule about the axis vector.</summary>
  /// </param>
  /// <returns />
  [DispId(67126950)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  EllipticalArc CreateEllipticalArc(
    [MarshalAs(UnmanagedType.Interface), In] Point Center,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector MajorAxis,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector MinorAxis,
    [In] double MajorRadius,
    [In] double MinorRadius,
    [In] double StartAngle,
    [In] double SweepAngle);

  /// <summary>Method that creates a new EllipticalArc2d object. The object created is a transient mathematical object and is not displayed graphically</summary>
  /// <param name="Center">
  ///     <summary>Input Point2d object that specifies the center of the elliptical arc.</summary>
  /// </param>
  /// <param name="MajorAxis">
  ///     <summary>Input UnitVector2d object that specifies the direction of the major axis of the elliptical arc.</summary>
  /// </param>
  /// <param name="MajorRadius">
  ///     <summary>Input Double that specifies the major radius of the elliptical arc.</summary>
  /// </param>
  /// <param name="MinorRadius">
  ///     <summary>Input Double that specifies the minor radius of the elliptical arc.</summary>
  /// </param>
  /// <param name="StartAngle">
  ///     <summary>Input Double that specifies start angle of the elliptical arc. The start angle is measured from the major axis vector.</summary>
  /// </param>
  /// <param name="SweepAngle">
  ///     <summary>Input Double that specifies the sweep angle from the start angle in a counterclockwise direction.</summary>
  /// </param>
  /// <returns />
  [DispId(67126951)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  EllipticalArc2d CreateEllipticalArc2d(
    [MarshalAs(UnmanagedType.Interface), In] Point2d Center,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector2d MajorAxis,
    [In] double MajorRadius,
    [In] double MinorRadius,
    [In] double StartAngle,
    [In] double SweepAngle);

  /// <summary>Method that creates a new EllipseFull2d object. The object created is a transient mathematical object and is not displayed graphically</summary>
  /// <param name="Center">
  ///     <summary>Input Point2d object that specifies the center of the ellipse.</summary>
  /// </param>
  /// <param name="MajorAxisVector">
  ///     <summary>Input Vector2d object that specifies the direction of the major axis of the ellipse.</summary>
  /// </param>
  /// <param name="MinorMajorRatio">
  ///     <summary>Input Double that specifies the ratio of the minor and major axes of the ellipse.</summary>
  /// </param>
  /// <returns />
  [DispId(67126949)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  EllipseFull2d CreateEllipseFull2d(
    [MarshalAs(UnmanagedType.Interface), In] Point2d Center,
    [MarshalAs(UnmanagedType.Interface), In] Vector2d MajorAxisVector,
    [In] double MinorMajorRatio);

  /// <summary>Method that creates a new LineSegment object. The object created is a transient mathematical object and is not displayed graphically</summary>
  /// <param name="StartPoint">
  ///     <summary>Input Point object that specifies the start point of the line.</summary>
  /// </param>
  /// <param name="EndPoint">
  ///     <summary>Input Point object that specifies the end point of the line.</summary>
  /// </param>
  /// <returns />
  [DispId(67126947)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  LineSegment CreateLineSegment([MarshalAs(UnmanagedType.Interface), In] Point StartPoint, [MarshalAs(UnmanagedType.Interface), In] Point EndPoint);

  /// <summary>Method that creates a new LineSegment2d object. The object created is a transient mathematical object and is not displayed graphically</summary>
  /// <param name="StartPoint">
  ///     <summary>Input Point2d object that specifies the start point of the line.</summary>
  /// </param>
  /// <param name="EndPoint">
  ///     <summary>Input Point2d object that specifies the end point of the line.</summary>
  /// </param>
  /// <returns />
  [DispId(67126948)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  LineSegment2d CreateLineSegment2d([MarshalAs(UnmanagedType.Interface), In] Point2d StartPoint, [MarshalAs(UnmanagedType.Interface), In] Point2d EndPoint);

  /// <summary>Method that creates a new 4x4 Matrix object. The matrix is initialized with an identity matrix.</summary>
  /// <returns />
  [DispId(67126913)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Matrix CreateMatrix();

  /// <summary>Method that creates a new 3x3 Matrix object. The matrix is initialized with an identity matrix.</summary>
  /// <returns />
  [DispId(67126914)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Matrix2d CreateMatrix2d();

  /// <summary>Method that creates a new Box object. The min and max points of the box are initialized to (0,0,0) . The object created is a transient mathematical object and is not displayed graphically.</summary>
  /// <returns />
  [DispId(67126915)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Box CreateBox();

  /// <summary>Method that creates a new Box2d object. The min and max points of the box are initialized to (0,0) . The object created is a transient mathematical object and is not displayed graphically</summary>
  /// <returns />
  [DispId(67126916)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Box2d CreateBox2d();

  /// <summary>Method that creates a new Point object.</summary>
  /// <param name="XCoord">
  ///     <summary>Input Double that specifies the point's X-coordinate.</summary>
  /// </param>
  /// <param name="YCoord">
  ///     <summary>Input Double that specifies the Point's Y-coordinate.</summary>
  /// </param>
  /// <param name="ZCoord">
  ///     <summary>Input Double that specifies the point's Z-coordinate.</summary>
  /// </param>
  /// <returns />
  [DispId(67126917)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point CreatePoint([In] double XCoord = 0.0, [In] double YCoord = 0.0, [In] double ZCoord = 0.0);

  /// <summary>Method that creates a new Point2d object.</summary>
  /// <param name="XCoord">
  ///     <summary>Input Double that specifies the point's X-coordinate.</summary>
  /// </param>
  /// <param name="YCoord">
  ///     <summary>Input Double that specifies the Point's Y-coordinate.</summary>
  /// </param>
  /// <returns />
  [DispId(67126918)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point2d CreatePoint2d([In] double XCoord = 0.0, [In] double YCoord = 0.0);

  /// <summary>Method that creates a new Vector object.</summary>
  /// <param name="XCoord">
  ///     <summary>Input Double that specifies the Vector's X-coordinate.</summary>
  /// </param>
  /// <param name="YCoord">
  ///     <summary>Input Double that specifies the Vector's Y-coordinate.</summary>
  /// </param>
  /// <param name="ZCoord">
  ///     <summary>Input Double that specifies the Vector's Z-coordinate.</summary>
  /// </param>
  /// <returns />
  [DispId(67126919)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Vector CreateVector([In] double XCoord = 0.0, [In] double YCoord = 0.0, [In] double ZCoord = 0.0);

  /// <summary>Method that creates a new Vector2d object.</summary>
  /// <param name="XCoord">
  ///     <summary>Input Double that specifies the Vector's X-coordinate.</summary>
  /// </param>
  /// <param name="YCoord">
  ///     <summary>Input Double that specifies the Vector's Y-coordinate.</summary>
  /// </param>
  /// <returns />
  [DispId(67126920)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Vector2d CreateVector2d([In] double XCoord = 0.0, [In] double YCoord = 0.0);

  /// <summary>Method that creates a new UnitVector object.</summary>
  /// <param name="XCoord">
  ///     <summary>Input Double that specifies the UnitVector's X-coordinate.</summary>
  /// </param>
  /// <param name="YCoord">
  ///     <summary>Input Double that specifies the UnitVector's Y-coordinate.</summary>
  /// </param>
  /// <param name="ZCoord">
  ///     <summary>Input Double that specifies the UnitVector's Z-coordinate.</summary>
  /// </param>
  /// <returns />
  [DispId(67126921)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  UnitVector CreateUnitVector([In] double XCoord = 0.0, [In] double YCoord = 0.0, [In] double ZCoord = 1.0);

  /// <summary>Method that creates a new UnitVector2d object.</summary>
  /// <param name="XCoord">
  ///     <summary>Input Double that specifies the UnitVector's X-coordinate.</summary>
  /// </param>
  /// <param name="YCoord">
  ///     <summary>Input Double that specifies the UnitVector's Y-coordinate.</summary>
  /// </param>
  /// <returns />
  [DispId(67126922)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  UnitVector2d CreateUnitVector2d([In] double XCoord = 0.0, [In] double YCoord = 1.0);

  /// <summary>Method that creates a new Line object. A Line object is infinite. The object created is a transient mathematical object and is not displayed graphically.</summary>
  /// <param name="RootPoint">
  ///     <summary>Input Point object that specifies the root point of the line.</summary>
  /// </param>
  /// <param name="Direction">
  ///     <summary>Input Vector object that specifies the direction of the line.</summary>
  /// </param>
  /// <returns />
  [DispId(67126923)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Line CreateLine([MarshalAs(UnmanagedType.Interface), In] Point RootPoint, [MarshalAs(UnmanagedType.Interface), In] Vector Direction);

  /// <summary>Method that creates a new Line2d object. A Line2d object is infinite. The object created is a transient mathematical object and is not displayed graphically</summary>
  /// <param name="RootPoint">
  ///     <summary>Input Point2d object that specifies the root point of the line.</summary>
  /// </param>
  /// <param name="Direction">
  ///     <summary>Input UnitVector2d object that specifies the direction of the line.</summary>
  /// </param>
  /// <returns />
  [DispId(67126924)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Line2d CreateLine2d([MarshalAs(UnmanagedType.Interface), In] Point2d RootPoint, [MarshalAs(UnmanagedType.Interface), In] UnitVector2d Direction);

  /// <summary>Method that creates a new 3d Circle object. The object created is a transient mathematical object and is not displayed graphically</summary>
  /// <param name="Center">
  ///     <summary>Input Point object that specifies the center of the arc.</summary>
  /// </param>
  /// <param name="Normal">
  ///     <summary>Input UnitVector that specifies the axis of the circle.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Input Double that specifies the radius of the circle.</summary>
  /// </param>
  /// <returns />
  [DispId(67126925)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Circle CreateCircle([MarshalAs(UnmanagedType.Interface), In] Point Center, [MarshalAs(UnmanagedType.Interface), In] UnitVector Normal, [In] double Radius);

  /// <summary>Method that creates a new Circle object by three points. The object created is a transient mathematical object and is not displayed graphically.</summary>
  /// <param name="PointOne">
  ///     <summary>First of three points.</summary>
  /// </param>
  /// <param name="PointTwo">
  ///     <summary>Second of three points.</summary>
  /// </param>
  /// <param name="PointThree">
  ///     <summary>Third of three points.</summary>
  /// </param>
  /// <returns />
  [DispId(67126955)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Circle CreateCircleByThreePoints([MarshalAs(UnmanagedType.Interface), In] Point PointOne, [MarshalAs(UnmanagedType.Interface), In] Point PointTwo, [MarshalAs(UnmanagedType.Interface), In] Point PointThree);

  /// <summary>Method that creates a new Circle2d object. The object created is a transient mathematical object and is not displayed graphically</summary>
  /// <param name="Center">
  ///     <summary>Input Point2d object that specifies the center of the circle.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Input Double that specifies the radius of the circle.</summary>
  /// </param>
  /// <returns />
  [DispId(67126926)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Circle2d CreateCircle2d([MarshalAs(UnmanagedType.Interface), In] Point2d Center, [In] double Radius);

  /// <summary>Method that creates a new Circle2D object by three points. The object created is a transient mathematical object and is not displayed graphically.</summary>
  /// <param name="PointOne">
  ///     <summary>First of three points.</summary>
  /// </param>
  /// <param name="PointTwo">
  ///     <summary>Second of three points.</summary>
  /// </param>
  /// <param name="PointThree">
  ///     <summary>Third of three points.</summary>
  /// </param>
  /// <returns />
  [DispId(67126954)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Circle2d CreateCircle2dByThreePoints([MarshalAs(UnmanagedType.Interface), In] Point2d PointOne, [MarshalAs(UnmanagedType.Interface), In] Point2d PointTwo, [MarshalAs(UnmanagedType.Interface), In] Point2d PointThree);

  /// <summary>Method that creates a new BSplineCurve object. The definition of the curve is supplied using the input arguments. If an invalid curve is defined the method will fail. The object created is a transient mathematical object and is not displayed graphically.</summary>
  /// <param name="Order">
  ///     <summary>Input Long that specifies the order of the curve.</summary>
  /// </param>
  /// <param name="Poles">
  ///     <summary>Input array of Doubles that contains the coordinates of the curve. The array contains sequential X, Y, Z coordinates. The number of poles is inferred by the size of the array.</summary>
  /// </param>
  /// <param name="Knots">
  ///     <summary>Input array of Doubles that contains the knot vectors of the curve.</summary>
  /// </param>
  /// <param name="Weights">
  ///     <summary>Input array of Doubles that contains the weight factor for each pole. If the curve is non-rational this argument is ignored.</summary>
  /// </param>
  /// <param name="IsPeriodic">
  ///     <summary>Input Boolean that specifies if the curve is periodic or not. True if it is periodic False if it is non-periodic.</summary>
  /// </param>
  /// <returns />
  [DispId(67126927)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BSplineCurve CreateBSplineCurve(
    [In] int Order,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Poles,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Knots,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Weights,
    [In] bool IsPeriodic);

  /// <summary>Method that creates a new BSplineCurve2d object. The definition of the curve is supplied using the input \arguments. If an invalid curve is defined the method will fail. The object created is a transient mathematical object and is not displayed graphically.</summary>
  /// <param name="Order">
  ///     <summary>Output Long that specifies the order of the spline.</summary>
  /// </param>
  /// <param name="Poles">
  ///     <summary>Input/output Double that specifies the poles of the B\-Spline.</summary>
  /// </param>
  /// <param name="Knots">
  ///     <summary>Input/output Double that specifies the knots of the B\-Spline.</summary>
  /// </param>
  /// <param name="Weights">
  ///     <summary>Input/output Double that specifies the B\-spline's weights.</summary>
  /// </param>
  /// <param name="IsPeriodic">
  ///     <summary>Input Boolean that specifies whether the B\-Spline curve is periodic.</summary>
  /// </param>
  /// <returns />
  [DispId(67126928)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BSplineCurve2d CreateBSplineCurve2d(
    [In] int Order,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Poles,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Knots,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Weights,
    [In] bool IsPeriodic);

  /// <summary>Method that creates a new Plane object. A plane object is infinite. The object created is a transient mathematical object and is not displayed graphically.</summary>
  /// <param name="RootPoint">
  ///     <summary>Input Point object that specifies a point on the plane.</summary>
  /// </param>
  /// <param name="Normal">
  ///     <summary>Input Vector object that specifies the normal direction of the plane.</summary>
  /// </param>
  /// <returns />
  [DispId(67126929)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Plane CreatePlane([MarshalAs(UnmanagedType.Interface), In] Point RootPoint, [MarshalAs(UnmanagedType.Interface), In] Vector Normal);

  /// <summary>Method that creates a new Plane object by three points. A plane object is infinite. The object created is a transient mathematical object and is not displayed graphically.</summary>
  /// <param name="PointOne">
  ///     <summary>First of three points.</summary>
  /// </param>
  /// <param name="PointTwo">
  ///     <summary>Second of three points.</summary>
  /// </param>
  /// <param name="PointThree">
  ///     <summary>Third of three points.</summary>
  /// </param>
  /// <returns />
  [DispId(67126956)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Plane CreatePlaneByThreePoints([MarshalAs(UnmanagedType.Interface), In] Point PointOne, [MarshalAs(UnmanagedType.Interface), In] Point PointTwo, [MarshalAs(UnmanagedType.Interface), In] Point PointThree);

  /// <summary>Method that creates a new Cylinder object. The object created is a transient mathematical object and is not displayed graphically.</summary>
  /// <param name="RootPoint">
  ///     <summary>Input Point object that specifies the base of the cylinder.</summary>
  /// </param>
  /// <param name="Axis">
  ///     <summary>Input UnitVector object that specifies the direction of the axis of the cylinder.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Input Double that specifies the radius of the cylinder.</summary>
  /// </param>
  /// <returns />
  [DispId(67126930)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Cylinder CreateCylinder([MarshalAs(UnmanagedType.Interface), In] Point RootPoint, [MarshalAs(UnmanagedType.Interface), In] UnitVector Axis, [In] double Radius);

  /// <summary>Method that creates a new EllipticalCylinder object. The object created is a transient mathematical object and is not displayed graphically</summary>
  /// <param name="BasePoint">
  ///     <summary>Input Point object that specifies the base of the elliptical cylinder.</summary>
  /// </param>
  /// <param name="AxisVector">
  ///     <summary>Input UnitVector object that specifies the direction of the axis of the elliptical cylinder.</summary>
  /// </param>
  /// <param name="MajorAxisVector">
  ///     <summary>Input Vector object that specifies the direction of the major axis of the elliptical cylinder.</summary>
  /// </param>
  /// <param name="MinorMajorRatio">
  ///     <summary>Input Double that specifies the ratio of the minor and major axes of the elliptical cylinder.</summary>
  /// </param>
  /// <returns />
  [DispId(67126931)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  EllipticalCylinder CreateEllipticalCylinder(
    [MarshalAs(UnmanagedType.Interface), In] Point BasePoint,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector AxisVector,
    [MarshalAs(UnmanagedType.Interface), In] Vector MajorAxisVector,
    [In] double MinorMajorRatio);

  /// <summary>Method that creates a new Cone object. The object created is a transient mathematical object and is not displayed graphically.</summary>
  /// <param name="RootPoint">
  ///     <summary>Input Point object that specifies the base of the cone.</summary>
  /// </param>
  /// <param name="Axis">
  ///     <summary>Input UnitVector object that specifies the direction of the axis of the cone.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Input Double that specifies the radius of the cone at the base point.</summary>
  /// </param>
  /// <param name="HalfAngle">
  ///     <summary>Input Double that specifies the taper angle of the cone. This is the angle measured from the axis to the side of the cone.</summary>
  /// </param>
  /// <param name="IsExpanding">
  ///     <summary>Input Boolean that if the taper of the cone is expanding outwards or inwards in the direction of the axis vector. If True and the HalfAngle is positive, then the cone is expanding outward along the axis vector.</summary>
  /// </param>
  /// <returns />
  [DispId(67126932)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Cone CreateCone(
    [MarshalAs(UnmanagedType.Interface), In] Point RootPoint,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector Axis,
    [In] double Radius,
    [In] double HalfAngle,
    [In] bool IsExpanding);

  /// <summary>Method that creates a new EllipticalCone object. The object created is a transient mathematical object and is not displayed graphically</summary>
  /// <param name="BasePoint">
  ///     <summary>Input Point object that specifies the base of the elliptical cone.</summary>
  /// </param>
  /// <param name="AxisVector">
  ///     <summary>Input UnitVector object that specifies the direction of the axis of the elliptical cone.</summary>
  /// </param>
  /// <param name="MajorAxisVector">
  ///     <summary>Input Vector object that specifies the direction of the major axis of the elliptical cone.</summary>
  /// </param>
  /// <param name="MinorMajorRatio">
  ///     <summary>Input Double that specifies the ratio of the minor and major axes of the elliptical cone.</summary>
  /// </param>
  /// <param name="HalfAngle">
  ///     <summary>Input Double that specifies the taper angle of the elliptical cone. This is the angle measured from the axis to the side of the elliptical cone.</summary>
  /// </param>
  /// <param name="IsExpanding">
  ///     <summary>Input Boolean that if the taper of the elliptical cone is expanding outwards or inwards in the direction of the axis vector. If True and the HalfAngle is positive, then the elliptical cone is expanding outward along the axis vector.</summary>
  /// </param>
  /// <returns />
  [DispId(67126933)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  EllipticalCone CreateEllipticalCone(
    [MarshalAs(UnmanagedType.Interface), In] Point BasePoint,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector AxisVector,
    [MarshalAs(UnmanagedType.Interface), In] Vector MajorAxisVector,
    [In] double MinorMajorRatio,
    [In] double HalfAngle,
    [In] bool IsExpanding);

  /// <summary>Method that creates a new Sphere object. The object created is a transient mathematical object and is not displayed graphically</summary>
  /// <param name="CenterPoint">
  ///     <summary>Input Point object that specifies the center of the sphere.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Input Double value that specifies the radius of the sphere.</summary>
  /// </param>
  /// <returns />
  [DispId(67126934)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Sphere CreateSphere([MarshalAs(UnmanagedType.Interface), In] Point CenterPoint, [In] double Radius);

  /// <summary>Method that creates a new Torus object. The object created is a transient mathematical object and is not displayed graphically</summary>
  /// <param name="CenterPoint">
  ///     <summary>Input Point object that specifies the center of the torus.</summary>
  /// </param>
  /// <param name="AxisVector">
  ///     <summary>Input UnitVector object that specifies the direction of the axis of the torus.</summary>
  /// </param>
  /// <param name="MajorRadius">
  ///     <summary>Input Double that specifies the major radius of the torus.</summary>
  /// </param>
  /// <param name="MinorRadius">
  ///     <summary>Input Double that specifies the minor radius of the torus.</summary>
  /// </param>
  /// <returns />
  [DispId(67126935)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Torus CreateTorus(
    [MarshalAs(UnmanagedType.Interface), In] Point CenterPoint,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector AxisVector,
    [In] double MajorRadius,
    [In] double MinorRadius);

  [DispId(67126936)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BSplineSurface CreateBSplineSurface(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4), In] ref int[] Order,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In] ref double[] Poles,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In] ref double[] KnotsU,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In] ref double[] KnotsV,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In] ref double[] Weights,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BOOL), In] ref bool[] IsPeriodic);

  /// <summary>Method that creates a new BSplineCurve2dDefinition object. This method creates an empty object. Use the methods/properties on this object to populate it and then use it as the argument in the CreateFittedBSplineCurve2d method.</summary>
  /// <returns />
  [DispId(67126941)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BSplineCurve2dDefinition CreateBSplineCurve2dDefinition();

  /// <summary>Method that creates a new object using fit points. The definition of the curve is supplied using the input definition object. If an invalid curve is defined the method will fail. The object created is a transient mathematical object and is not displayed graphically.</summary>
  /// <param name="Definition">
  ///     <summary>Input BSplineCurve2dDefinition object that defines the 2d BSpline curve.</summary>
  /// </param>
  /// <returns />
  [DispId(67126943)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BSplineCurve2d CreateFittedBSplineCurve2d([MarshalAs(UnmanagedType.Interface), In] BSplineCurve2dDefinition Definition);

  /// <summary>Method that creates a new BSplineCurveDefinition object. This method creates an empty object. Use the methods/properties on this object to populate it and then use it as the argument in the CreateFittedBSplineCurve method.</summary>
  /// <returns />
  [DispId(67126940)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BSplineCurveDefinition CreateBSplineCurveDefinition();

  /// <summary>Method that creates a new object using fit points. The definition of the curve is supplied using the input definition object. If an invalid curve is defined the method will fail. The object created is a transient mathematical object and is not displayed graphically.</summary>
  /// <param name="Definition">
  ///     <summary>Input BSplineCurveDefinition object that defines the BSpline curve.</summary>
  /// </param>
  /// <returns />
  [DispId(67126942)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BSplineCurve CreateFittedBSplineCurve([MarshalAs(UnmanagedType.Interface), In] BSplineCurveDefinition Definition);

  /// <summary>Property that returns the internal tolerance used to compare whether two points are equal. For example, this is the default tolerance value used in the IsEqualTo method on the Point object.</summary>
  [DispId(67126957)]
  double PointTolerance { [DispId(67126957), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that creates a new Polyline3d object. The object created is a transient mathematical object and is not displayed graphically</summary>
  /// <param name="Points">
  ///     <summary>Input Variant that defines the coordinates of the polyline. Valid input for this argument is an ObjectCollection of Point objects or an array of Double values that contains the X, Y, Z values of each coordinate.</summary>
  /// </param>
  /// <returns />
  [DispId(67126958)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Polyline3d CreatePolyline3d([MarshalAs(UnmanagedType.Struct), In] object Points);

  /// <summary>Method that creates a new Polyline3d object by approximating the input curve within the specified tolerance. The object created is a transient mathematical object and is not displayed graphically.</summary>
  /// <param name="Curve">
  ///     <summary>Input transient geometry curve that will be approximated. Valid input for this argument is an Arc3d, BSplineCurve, Circle, EllipseFull, EllipticalArc, and LineSegment.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Input Double defining the approximation tolerance. This value is in centimeters.</summary>
  /// </param>
  /// <returns />
  [DispId(67126960)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Polyline3d CreatePolyline3dFromCurve([MarshalAs(UnmanagedType.IDispatch), In] object Curve, [In] double Tolerance);

  /// <summary>Method that creates a new Polyline2d object. The object created is a transient mathematical object and is not displayed graphically</summary>
  /// <param name="Points">
  ///     <summary>Input Variant that defines the coordinates of the 2d polyline. Valid input for this argument is an ObjectCollection of Point2d objects or an array of Double values that contains the X, Y values of each coordinate.</summary>
  /// </param>
  /// <returns />
  [DispId(67126959)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Polyline2d CreatePolyline2d([MarshalAs(UnmanagedType.Struct), In] object Points);

  /// <summary>Method that creates a new Polyline2d object by approximating the input curve within the specified tolerance. The object created is a transient mathematical object and is not displayed graphically.</summary>
  /// <param name="Curve">
  ///     <summary>Input transient geometry curve that will be approximated. Valid input for this argument is an Arc2d, BSplineCurve2d, Circle2d, EllipseFull2d, EllipticalArc2d, and LineSegment2d.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Input Double defining the approximation tolerance. This value is in centimeters.</summary>
  /// </param>
  /// <returns />
  [DispId(67126961)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Polyline2d CreatePolyline2dFromCurve([MarshalAs(UnmanagedType.IDispatch), In] object Curve, [In] double Tolerance);

  /// <summary>Gets the intersection between the input curves.</summary>
  /// <param name="CurveOne">
  ///     <summary>Input object that specifies the first curve for the intersection.  The input can be any of the transient 3D curve objects (Line, LineSegment, Arc3d, EllipticalArc, Circle, EllipseFull, or a BSplineCurve).</summary>
  /// </param>
  /// <param name="CurveTwo">
  ///     <summary>Input object that specifies the second curve for the intersection. The input can be any of the transient 3D curve objects (Line, LineSegment, Arc3d, EllipticalArc, Circle, EllipseFull, or a BSplineCurve).</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Optional input Double that specifies the linear tolerance to use for intersection computation.  If not specified, the default internal tolerance is used.</summary>
  /// </param>
  /// <returns />
  [DispId(67126962)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectsEnumerator CurveCurveIntersection([MarshalAs(UnmanagedType.IDispatch), In] object CurveOne, [MarshalAs(UnmanagedType.IDispatch), In] object CurveTwo, [In] double Tolerance = 0.0);

  /// <summary>Gets the intersection between the input curve and the input surface.</summary>
  /// <param name="Curve">
  ///     <summary>Input object that specifies the curve for the intersection.  The input can be any of the transient 3D curve objects (Line, LineSegment, Arc3d, EllipticalArc, Circle, EllipseFull, or a BSplineCurve).</summary>
  /// </param>
  /// <param name="Surface">
  ///     <summary>Input object that specifies the surface for the intersection. The input can be any of the transient surface objects (Plane, Cone, Cylinder, EllipticalCone, EllipticalCylinder, Sphere, Torus or a BSplineSurface).</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Optional input Double that specifies the linear tolerance to use for intersection computation.  If not specified, the default internal tolerance is used.</summary>
  /// </param>
  /// <returns />
  [DispId(67126963)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectsEnumerator CurveSurfaceIntersection([MarshalAs(UnmanagedType.IDispatch), In] object Curve, [MarshalAs(UnmanagedType.IDispatch), In] object Surface, [In] double Tolerance = 0.0);

  /// <summary>Gets the intersection between the input surfaces.</summary>
  /// <param name="SurfaceOne">
  ///     <summary>Input object that specifies the first surface for the intersection. The input can be any of the transient surface objects (Plane, Cone, Cylinder, EllipticalCone, EllipticalCylinder, Sphere, Torus or a BSplineSurface).</summary>
  /// </param>
  /// <param name="SurfaceTwo">
  ///     <summary>Input object that specifies the second surface for the intersection. The input can be any of the transient surface objects (Plane, Cone, Cylinder, EllipticalCone, EllipticalCylinder, Sphere, Torus or a BSplineSurface).</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Optional input Double that specifies the linear tolerance to use for intersection computation.  If not specified, the default internal tolerance is used.</summary>
  /// </param>
  /// <returns />
  [DispId(67126964)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectsEnumerator SurfaceSurfaceIntersection(
    [MarshalAs(UnmanagedType.IDispatch), In] object SurfaceOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object SurfaceTwo,
    [In] double Tolerance = 0.0);

  /// <summary>Gets the farmost point along the direction.</summary>
  /// <param name="Entity">
  ///                 <summary>Input the entity object from which to get the farmost point along specified direction.
  /// Valid entity can be Edge, Face and SurfaceBody.</summary>
  ///             </param>
  /// <param name="Direction">
  ///     <summary>Input the UnitVector object to specify the direction.</summary>
  /// </param>
  /// <returns />
  [DispId(67126966)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point GetFarmostPoint([MarshalAs(UnmanagedType.IDispatch), In] object Entity, [MarshalAs(UnmanagedType.Interface), In] UnitVector Direction);

  /// <summary>Method that creates a new oriented box object.</summary>
  /// <param name="CornerPoint">
  ///     <summary>Optional input Point object that defines a corner point of the oriented box. The below DirectionOne/ DirectionTwo/DirectionThree arguments define the oriented box directions with this corner point as starting point. If not specified the origin point will be used.</summary>
  /// </param>
  /// <param name="DirectionOne">
  ///     <summary>Optional input Vector object that specifies the first direction and length. If not specified a default vector(1,0,0) will be used.</summary>
  /// </param>
  /// <param name="DirectionTwo">
  ///     <summary>Optional input Vector object that specifies the second direction and length. If not specified a default vector(0,1,0) will be used. If this vector is not perpendicular to the DirectionOne, an error will occur.</summary>
  /// </param>
  /// <param name="DirectionThree">
  ///                 <summary>Optional input Vector object that specifies the third direction and length. If not specified
  /// (Vector(0,0,1) a default vector(0,0,1) will be used. If this vector is not perpendicular to the DirectionOne and DirectionTwo, an error will occur.</summary>
  ///             </param>
  /// <returns />
  [DispId(67126967)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  OrientedBox CreateOrientedBox(
    [MarshalAs(UnmanagedType.Struct), In, Optional] object CornerPoint,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DirectionOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DirectionTwo,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DirectionThree);
}
