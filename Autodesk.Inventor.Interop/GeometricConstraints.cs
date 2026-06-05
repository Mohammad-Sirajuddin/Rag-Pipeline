// Decompiled with JetBrains decompiler
// Type: Inventor.GeometricConstraints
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

/// <summary>The GeometricConstraints object provides access to all the geometric sketch constraints ( objects) in a sketch and provides methods to create additional geometric sketch constraints.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("8006A072-ECC4-11D4-8DE9-0010B541CAA8")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface GeometricConstraints : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  GeometricConstraint this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that creates a new coincident constraint between two entities. One of the input entities must be a sketch point. The other entity can be a point or any other type of sketch entity.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input sketch entity.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input sketch entity.</summary>
  /// </param>
  /// <returns />
  [DispId(83899905)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CoincidentConstraint AddCoincident([MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityOne, [MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityTwo);

  /// <summary>Method that creates a new collinear constraint between the two input sketch entities. Valid objects for input include lines, ellipses, and elliptical arcs. Either the major or minor axis of an ellipse is used, depending on the value of the EllipseMajorAxis input argument. When an ellipse is used, the specified axis of the ellipse will become collinear to the other entity. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input sketch entity. Must be a line, ellipse, or elliptical arc.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input sketch entity. Must be a line, ellipse, or elliptical arc.</summary>
  /// </param>
  /// <param name="UseEllipseOneMajorAxis">
  ///     <summary>Optional Boolean that specifies whether to use the major or minor axis for the ellipse supplied in the EntityOne argument. This argument only applies when the input entity is an ellipse or elliptical arc. Inputting True results in the constraint being applied to the major axis. This value is ignored when a line is supplied as the EntityOne argument.</summary>
  /// </param>
  /// <param name="UseEllipseTwoMajorAxis">
  ///     <summary>Optional Boolean that specifies whether to use the major or minor axis for the ellipse supplied in the EntityTwo argument. This argument only applies when the input entity is an ellipse or elliptical arc. Inputting True results in the constraint being applied to the major axis. This value is ignored when a line is supplied as the EntityTwo argument.</summary>
  /// </param>
  /// <returns />
  [DispId(83899906)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CollinearConstraint AddCollinear(
    [MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityOne,
    [MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityTwo,
    [In] bool UseEllipseOneMajorAxis = true,
    [In] bool UseEllipseTwoMajorAxis = true);

  /// <summary>Method that creates a new concentric constraint between the two input sketch entities. The two entities must be circles, arcs, ellipses, or elliptical arcs. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input sketch entity. Must be a circle, arc, ellipse, or elliptical arc.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input sketch entity. Must be a circle, arc, ellipse, or elliptical arc.</summary>
  /// </param>
  /// <returns />
  [DispId(83899907)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ConcentricConstraint AddConcentric([MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityOne, [MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityTwo);

  /// <summary>Method that creates a new equal length constraint between the two input sketch lines. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="LineOne">
  ///     <summary>Input SketchLine object.</summary>
  /// </param>
  /// <param name="LineTwo">
  ///     <summary>Input SketchLine object.</summary>
  /// </param>
  /// <returns />
  [DispId(83899908)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  EqualLengthConstraint AddEqualLength([MarshalAs(UnmanagedType.Interface), In] SketchLine LineOne, [MarshalAs(UnmanagedType.Interface), In] SketchLine LineTwo);

  /// <summary>Method that creates a new equal radius constraint between the two input sketch entities. Valid input entities are circles and arcs. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input sketch entity. Must be a circle or arc.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input sketch entity. Must be a circle or arc.</summary>
  /// </param>
  /// <returns />
  [DispId(83899909)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  EqualRadiusConstraint AddEqualRadius([MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityOne, [MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityTwo);

  /// <summary>Method that creates a new ground constraint on the input sketch entity. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="Entity">
  ///     <summary>Input sketch entity.</summary>
  /// </param>
  /// <returns />
  [DispId(83899910)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  GroundConstraint AddGround([MarshalAs(UnmanagedType.Interface), In] SketchEntity Entity);

  /// <summary>Method that creates a new horizontal constraint on the input sketch entity. Valid input objects are lines, ellipses, and elliptical arcs. Either the major or minor axis of an ellipse is used depending on the value of the EllipseMajorAxis input argument. When an ellipse is used, the specified axis of the ellipse will become horizontal. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="Entity">
  ///     <summary>Input sketch entity. Must be a line, ellipse, or elliptical arc.</summary>
  /// </param>
  /// <param name="UseEllipseMajorAxis">
  ///     <summary>Optional Boolean that specifies whether to use the major or minor axis for the ellipse. This argument only applies when the input entity is an ellipse or elliptical arc. Inputting True results in the constraint being applied to the major axis. This value is ignored when a line is supplied for the entity.</summary>
  /// </param>
  /// <returns />
  [DispId(83899911)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HorizontalConstraint AddHorizontal([MarshalAs(UnmanagedType.Interface), In] SketchEntity Entity, [In] bool UseEllipseMajorAxis = true);

  /// <summary>Method that creates a new horizontal alignment constraint between two sketch points. This causes the two points to align along the same horizontal axis. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="PointOne">
  ///     <summary>Input SketchPoint entity.</summary>
  /// </param>
  /// <param name="PointTwo">
  ///     <summary>Input SketchPoint object.</summary>
  /// </param>
  /// <returns />
  [DispId(83899912)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HorizontalAlignConstraint AddHorizontalAlign([MarshalAs(UnmanagedType.Interface), In] SketchPoint PointOne, [MarshalAs(UnmanagedType.Interface), In] SketchPoint PointTwo);

  /// <summary>Method that creates a new midpoint constraint between the point and line. This causes the input sketch point to be positioned at the midpoint of the input line. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="Point">
  ///     <summary>Input SketchPoint entity.</summary>
  /// </param>
  /// <param name="Line">
  ///     <summary>Input SketchLine object.</summary>
  /// </param>
  /// <returns />
  [DispId(83899913)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MidpointConstraint AddMidpoint([MarshalAs(UnmanagedType.Interface), In] SketchPoint Point, [MarshalAs(UnmanagedType.Interface), In] SketchLine Line);

  /// <summary>Method that creates a new parallel constraint between the two input sketch entities. Valid objects for input include lines and ellipses. Either the major or minor axis of an ellipse is used depending on the values of UseEllipseMajorAxis input arguments. When an ellipse is used, the specified axis of the ellipse will become parallel to the other entity. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input sketch entity. Must be a line, ellipse, or elliptical arc.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input sketch entity. Must be a line, ellipse, or elliptical arc.</summary>
  /// </param>
  /// <param name="UseEllipseOneMajorAxis">
  ///     <summary>Optional Boolean that specifies whether to use the major or minor axis for the ellipse supplied in the EntityOne argument. This argument only applies when the input entity is an ellipse or elliptical arc. Inputting True results in the constraint being applied to the major axis. This value is ignored when a line is supplied as the EntityOne argument.</summary>
  /// </param>
  /// <param name="UseEllipseTwoMajorAxis">
  ///     <summary>Optional Boolean that specifies whether to use the major or minor axis for the ellipse supplied in the EntityTwo argument. This argument only applies when the input entity is an ellipse or elliptical arc. Inputting True results in the constraint being applied to the major axis. This value is ignored when a line is supplied as the EntityTwo argument.</summary>
  /// </param>
  /// <returns />
  [DispId(83899914)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ParallelConstraint AddParallel(
    [MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityOne,
    [MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityTwo,
    [In] bool UseEllipseOneMajorAxis = true,
    [In] bool UseEllipseTwoMajorAxis = true);

  /// <summary>Method that creates a new perpendicular constraint between the two input sketch entities. Valid objects for input include lines and ellipses. Either the major or minor axis of an ellipse is used depending on the value of EllipseMajorAxis input argument. When an ellipse is used, the specified axis of the ellipse will become perpendicular to the other entity. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input sketch entity. Must be a line, ellipse, or elliptical arc.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input sketch entity. Must be a line, ellipse, or elliptical arc.</summary>
  /// </param>
  /// <param name="UseEllipseOneMajorAxis">
  ///     <summary>Optional Boolean that specifies whether to use the major or minor axis for the ellipse supplied in the EntityOne argument. This argument only applies when the input entity is an ellipse or elliptical arc. Inputting True results in the constraint being applied to the major axis. This value is ignored when a line is supplied as the EntityOne argument.</summary>
  /// </param>
  /// <param name="UseEllipseTwoMajorAxis">
  ///     <summary>Optional Boolean that specifies whether to use the major or minor axis for the ellipse supplied in the EntityTwo argument. This argument only applies when the input entity is an ellipse or elliptical arc. Inputting True results in the constraint being applied to the major axis. This value is ignored when a line is supplied as the EntityTwo argument.</summary>
  /// </param>
  /// <returns />
  [DispId(83899915)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PerpendicularConstraint AddPerpendicular(
    [MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityOne,
    [MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityTwo,
    [In] bool UseEllipseOneMajorAxis = true,
    [In] bool UseEllipseTwoMajorAxis = true);

  /// <summary>Method that creates a new symmetry constraint between the two input entities about the specified line. The two input entities must be of the same type. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input entity that is to be symmetric. Must be the same type as EntityTwo.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input entity that is to be symmetric. Must be the same type as EntityOne.</summary>
  /// </param>
  /// <param name="SymmetryAxis">
  ///     <summary>Input object that defines the axis of symmetry.</summary>
  /// </param>
  /// <returns />
  [DispId(83899916)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SymmetryConstraint AddSymmetry(
    [MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityOne,
    [MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityTwo,
    [MarshalAs(UnmanagedType.Interface), In] SketchLine SymmetryAxis);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83899917)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TangentSketchConstraint _AddTangent([MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityOne, [MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityTwo);

  /// <summary>Method that creates a new tangent constraint. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input sketch object.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input sketch object.</summary>
  /// </param>
  /// <param name="ProximityPoint">
  ///     <summary>Optional input Point object that specifies where the tangency should be applied in the case where the input entities share two sketch points.</summary>
  /// </param>
  /// <returns />
  [DispId(83899920)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TangentSketchConstraint AddTangent(
    [MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityOne,
    [MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityTwo,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ProximityPoint);

  /// <summary>Method that creates a new vertical constraint on the input sketch entity. Valid input objects are lines and ellipses. Either the major or minor axis of an ellipse is used depending on the value of the UseEllipseMajorAxis input argument. When an ellipse is used, the specified axis of the ellipse will become vertical. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="Entity">
  ///     <summary>Input sketch entity. Must be a line, ellipse, or elliptical arc.</summary>
  /// </param>
  /// <param name="UseEllipseMajorAxis">
  ///     <summary>Optional Boolean that specifies whether to use the major or minor axis for the ellipse. This argument only applies when the input entity is an ellipse or elliptical arc. Inputting True results in the constraint being applied to the major axis. This value is ignored when a line is supplied for the entity.</summary>
  /// </param>
  /// <returns />
  [DispId(83899918)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  VerticalConstraint AddVertical([MarshalAs(UnmanagedType.Interface), In] SketchEntity Entity, [In] bool UseEllipseMajorAxis = true);

  /// <summary>Method that creates a new vertical alignment constraint between two sketch points. This causes the two points to align along the same vertical axis. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="PointOne">
  ///     <summary>Input SketchPoint entity.</summary>
  /// </param>
  /// <param name="PointTwo">
  ///     <summary>Input SketchLine object.</summary>
  /// </param>
  /// <returns />
  [DispId(83899919)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  VerticalAlignConstraint AddVerticalAlign([MarshalAs(UnmanagedType.Interface), In] SketchPoint PointOne, [MarshalAs(UnmanagedType.Interface), In] SketchPoint PointTwo);

  /// <summary>Method that creates a new smooth (G2-continuous) constraint. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input sketch entity.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input sketch entity.</summary>
  /// </param>
  /// <param name="ProximityPoint">
  ///     <summary>Optional input Point2d object that specifies which ends of the curves to make smooth in case there are multiple connections.</summary>
  /// </param>
  /// <returns />
  [DispId(83899921)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SmoothConstraint AddSmooth([MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityOne, [MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityTwo, [MarshalAs(UnmanagedType.Struct), In, Optional] object ProximityPoint);

  /// <summary>Creates a new midpoint constraint between the point and arc.</summary>
  /// <param name="Point">
  ///     <summary>Input SketchPoint entity.</summary>
  /// </param>
  /// <param name="Arc">
  ///     <summary>Input SketchLine entity.</summary>
  /// </param>
  /// <returns />
  [DispId(83899922)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MidpointConstraint AddMidPointToArc([MarshalAs(UnmanagedType.Interface), In] SketchPoint Point, [MarshalAs(UnmanagedType.Interface), In] SketchArc Arc);
}
