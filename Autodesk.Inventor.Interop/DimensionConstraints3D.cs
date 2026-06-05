// Decompiled with JetBrains decompiler
// Type: Inventor.DimensionConstraints3D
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

/// <summary>The DimensionConstraints3D object provides access to all the dimension sketch constraints in a 3D sketch and provides methods to create additional dimension sketch constraints.</summary>
[Guid("3C934EFD-E26A-4940-BA5A-66908C16AA92")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface DimensionConstraints3D : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that specifies the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  DimensionConstraint3D this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that gets the transient dimension plane used to place and position the dimension text when a dimension constraint is applied to the specified input entities.</summary>
  /// <param name="Entities">
  ///     <summary>ObjectCollection that contains the entity objects that represents the entities for which the dimension plane has to be determined. The objects in this collection should normally contain the same objects that would be supplied as inputs to create a dimension constraint.</summary>
  /// </param>
  /// <returns />
  [DispId(83970561)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Plane GetDimensionPlane([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Entities);

  /// <summary>Method that creates a new angular dimension constraint between two 3D sketch lines. This method will fail if the two input 3D sketch lines that need to be constrained are not co-planar. This method will also fail in the case where a driving dimension is specified and it will overconstrain the sketch.</summary>
  /// <param name="LineOne">
  ///     <summary>Object that defines the first 3D sketch line being constrained.</summary>
  /// </param>
  /// <param name="LineTwo">
  ///     <summary>Object that defines the second 3D sketch line being constrained.</summary>
  /// </param>
  /// <param name="TextPoint">
  ///     <summary>Point object that defines the position of the dimension text. The dimension text will always be placed on a particular dimension plane the orientation of which will be automatically determined based on the input plane and sketch point to which the dimension is being applied. The dimension plane is a transient geometric plane which is only used to define the placement plane for the dimension text and does not have a graphical representation. If no input is specified for the position of the dimension text, a default position on the dimension plane will be calculated and used to place the dimension text. If a valid point for the dimension text is specified, then either of the following conditions will apply: 	*	If the specified point already lies on the dimension plane, then this point will be directly used to place the dimension text. 	*	If the specified point does not lie on the dimension plane, it will be projected onto the dimension plane. Therefore, the resultant placement position for the dimension text will be different from the specified one. The GetDimensionPlane method of the DimensionConstraints3D object can be used to get the dimension plane object which provides access to the dimension plane geometry.</summary>
  /// </param>
  /// <param name="Driven">
  ///     <summary>Specifies whether the dimension should be a driven or driving dimension. The default value is False, which causes a driving dimension constraint to be created.</summary>
  /// </param>
  /// <returns />
  [DispId(83970562)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TwoLineAngleDimConstraint3D AddTwoLineAngle(
    [MarshalAs(UnmanagedType.Interface), In] SketchLine3D LineOne,
    [MarshalAs(UnmanagedType.Interface), In] SketchLine3D LineTwo,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TextPoint,
    [In] bool Driven = false);

  /// <summary>Method that creates a new linear dimension constraint between a 3D sketch point and a planar face or workplane. This method will fail if the input 3D sketch point lies on the input plane specified by the face or workplane. This method will also fail in the case where a driving dimension is specified and it will overconstrain the sketch.</summary>
  /// <param name="Point">
  ///     <summary>Object that defines the 3D sketch point being constrained.</summary>
  /// </param>
  /// <param name="Plane">
  ///     <summary>Planar Face or WorkPlane object that defines the distance to the 3D sketch point being constrained.</summary>
  /// </param>
  /// <param name="TextPoint">
  ///     <summary>Point object that defines the position of the dimension text. The dimension text will always be placed on a particular dimension plane the orientation of which will be automatically determined based on the input plane and sketch point to which the dimension is being applied. The dimension plane is a transient geometric plane which is only used to define the placement plane for the dimension text and does not have a graphical representation. If no input is specified for the position of the dimension text, a default position on the dimension plane will be calculated and used to place the dimension text. If a valid point for the dimension text is specified, then either of the following conditions will apply: 	*	If the specified point already lies on the dimension plane, then this point will be directly used to place the dimension text. 	*	If the specified point does not lie on the dimension plane, it will be projected onto the dimension plane. Therefore, the resultant placement position for the dimension text will be different from the specified one. The GetDimensionPlane method of the DimensionConstraints3D object can be used to get the dimension plane object which provides access to the dimension plane geometry.</summary>
  /// </param>
  /// <param name="Driven">
  ///     <summary>Specifies whether the dimension should be a driven or driving dimension. The default value is False, which causes a driving dimension constraint to be created.</summary>
  /// </param>
  /// <returns />
  [DispId(83970564)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PointAndPlaneDistanceDimConstraint3D AddPointAndPlaneDistance(
    [MarshalAs(UnmanagedType.Interface), In] SketchPoint3D Point,
    [MarshalAs(UnmanagedType.IDispatch), In] object Plane,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TextPoint,
    [In] bool Driven = false);

  /// <summary>Method that creates a new linear dimension constraint between a 3D sketch point and another 3D sketch point, vertex or workpoint. This method will fail in the case where a driving dimension is specified and it will overconstrain the sketch.</summary>
  /// <param name="PointOne">
  ///     <summary>SketchPoint3D, Vertex or WorkPoint object that defines the first point being constrained.</summary>
  /// </param>
  /// <param name="PointTwo">
  ///     <summary>SketchPoint3D, Vertex or WorkPoint object that defines the second point being constrained. At least one of the input points (PointOne or PointTwo) for the dimension constraint must be a SketchPoint3D object. If a 3D sketch point is specified for either PointOne or PointTwo and a vertex or workpoint is specified for the other point, then a 3D sketch point will be created at the specified vertex or workpoint and then the constraint will be applied between the two 3D sketch points.</summary>
  /// </param>
  /// <param name="TextPoint">
  ///     <summary>Point object that defines the position of the dimension text. The dimension text will always be placed on a particular dimension plane the orientation of which will be automatically determined based on the input plane and sketch point to which the dimension is being applied. The dimension plane is a transient geometric plane which is only used to define the placement plane for the dimension text and does not have a graphical representation. If no input is specified for the position of the dimension text, a default position on the dimension plane will be calculated and used to place the dimension text. If a valid point for the dimension text is specified, then either of the following conditions will apply: 	*	If the specified point already lies on the dimension plane, then this point will be directly used to place the dimension text. 	*	If the specified point does not lie on the dimension plane, it will be projected onto the dimension plane. Therefore, the resultant placement position for the dimension text will be different from the specified one. The GetDimensionPlane method of the DimensionConstraints3D object can be used to get the dimension plane object which provides access to the dimension plane geometry.</summary>
  /// </param>
  /// <param name="Driven">
  ///     <summary>Specifies whether the dimension should be a driven or driving dimension. The default value is False, which causes a driving dimension constraint to be created.</summary>
  /// </param>
  /// <returns />
  [DispId(83970563)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TwoPointDistanceDimConstraint3D AddTwoPointDistance(
    [MarshalAs(UnmanagedType.IDispatch), In] object PointOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object PointTwo,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TextPoint,
    [In] bool Driven = false);

  /// <summary>Method that creates a new linear dimension constraint that defines the length of a 3D sketch line. This method will fail in the case where a driving dimension is specified and it will overconstrain the sketch.</summary>
  /// <param name="Line">
  ///     <summary>Object that defines the 3D sketch line being constrained.</summary>
  /// </param>
  /// <param name="TextPoint">
  ///     <summary>Object that defines the position of the dimension text. The dimension text will always be placed on a particular dimension plane the orientation of which will be automatically determined using the input line that is being dimensioned. The dimension plane is a transient geometric plane which is only used to define the placement plane for the dimension text and does not have a graphical representation. If no input is specified for the position of the dimension text, a default position on the dimension plane will be calculated and used to place the dimension text. If a valid point for the dimension text is specified, then either of the following conditions will apply: 	*	If the specified point already lies on the dimension plane, then this point will be directly used to place the dimension text. 	*	If the specified point does not lie on the dimension plane, it will be projected onto the dimension plane. Therefore, the resultant placement position for the dimension text will be different from the specified one. The GetDimensionPlane method of the DimensionConstraints3D object can be used to get the dimension plane object which provides access to the dimension plane geometry.</summary>
  /// </param>
  /// <param name="Driven">
  ///     <summary>Specifies whether the dimension should be a driven or driving dimension. The default value is False, which causes a driving dimension constraint to be created.</summary>
  /// </param>
  /// <returns />
  [DispId(83970565)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  LineLengthDimConstraint3D AddLineLength([MarshalAs(UnmanagedType.Interface), In] SketchLine3D Line, [MarshalAs(UnmanagedType.Struct), In, Optional] object TextPoint, [In] bool Driven = false);

  /// <summary>Method that creates a new radius dimension constraint on the input circle or arc.</summary>
  /// <param name="Entity">
  ///     <summary>Input SketchCircle3D or SketchArc3D object.</summary>
  /// </param>
  /// <param name="TextPoint">
  ///                 <summary>The dimension text can only be placed on the plane that contains the two input sketch lines to which the dimension is being applied. The orientation of this dimension plane will be automatically determined using the input sketch lines. The dimension plane is a transient geometric plane which is only used to define the placement plane for the dimension text and does not have a graphical representation. The position of the text point defines which of the four quadrants on the dimension plane the constraint is placed within.
  /// If no input is specified for the position of the dimension text, a default position on the dimension plane will be calculated and used to place the dimension text.
  /// If a valid point for the dimension text is specified, then either of the following conditions will apply: * If the specified point already lies on the dimension plane, then this point will be directly used to place the dimension text. * If the specified point does not lie on the dimension plane, it will be projected onto the dimension plane. Therefore, the resultant placement position for the dimension text will be different from the specified one. The GetDimensionPlane method of the DimensionConstraints3D object can be used to get the dimension plane object which provides access to the dimension plane geometry. </summary>
  ///             </param>
  /// <param name="Driven">
  ///     <summary>Optional input Boolean that specifies whether the dimension should be a driven or driving dimension. The default value is False, which causes a driving dimension constraint to be created.</summary>
  /// </param>
  /// <returns />
  [DispId(83970566)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RadiusDimConstraint3D AddRadius([MarshalAs(UnmanagedType.Interface), In] SketchEntity3D Entity, [MarshalAs(UnmanagedType.Struct), In, Optional] object TextPoint, [In] bool Driven = false);

  /// <summary>Method that creates a new spline length dimension constraint that defines the length of a 3D sketch spline.</summary>
  /// <param name="SketchSpline">
  ///     <summary>Input SketchSpline3D object that specifies a 3D sketch spline to add dimension constraint to. Currently only the SkechSpline3D is supported to add this dimension, other 3D sketch splines are not supported yet.</summary>
  /// </param>
  /// <param name="TextPoint">
  ///                 <summary>Optional input Point object that defines the position of the dimension text. If no input is specified for the position of the dimension text, a default position on the dimension plane will be calculated and used to place the dimension text. If a valid point for the dimension text is specified, then either of the following conditions will apply:
  /// If the specified point already lies on the dimension plane, then this point will be directly used to place the dimension text.
  /// If the specified point does not lie on the dimension plane, it will be projected onto the dimension plane. Therefore, the resultant placement position for the dimension text will be different from the specified one.</summary>
  ///             </param>
  /// <param name="Driven">
  ///     <summary>Optional input Boolean that specifies whether the dimension should be a driven or driving dimension.  The default value is False, which causes a driving dimension constraint to be created.</summary>
  /// </param>
  /// <returns />
  [DispId(83970567)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SplineLengthDimConstraint3D AddSplineLength(
    [MarshalAs(UnmanagedType.Interface), In] SketchEntity3D SketchSpline,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TextPoint,
    [In] bool Driven = false);
}
