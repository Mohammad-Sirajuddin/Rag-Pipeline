// Decompiled with JetBrains decompiler
// Type: Inventor.WorkPlanes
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

/// <summary>The WorkPlanes collection object provides access to all of the &lt;link Inventor::WorkPlane, WorkPlane&gt; objects in the parent document and provides methods to create new work planes.</summary>
[Guid("46785C3B-7F4A-11D4-8DDB-0010B541CAA8")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface WorkPlanes : IEnumerable
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  WorkPlane this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property returning the parent &lt;link Inventor::ComponentDefinition, ComponentDefinition&gt; object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ComponentDefinition Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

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

  /// <summary>Method that creates a new work plane based on the three input points. The three input points must be unique non-coincident points. Point1 to Point2 defines the positive X axis and Point3 defines the positive Y direction. This method is not currently supported when creating a work plane within an assembly.</summary>
  /// <param name="Point1">
  ///     <summary>Input object that represents a point. This object can be a WorkPoint, Vertex, or SketchPoint object.</summary>
  /// </param>
  /// <param name="Point2">
  ///     <summary>Input object that represents a point. This object can be a WorkPoint, Vertex, or SketchPoint object.</summary>
  /// </param>
  /// <param name="Point3">
  ///     <summary>Input object that represents a point. This object can be a WorkPoint, Vertex, or SketchPoint object.</summary>
  /// </param>
  /// <param name="Construction">
  ///                 <summary>Optional Input Boolean that specifies whether to create the work plane as a construction plane or not. The default is False, which indicates to create a standard work plane, not a construction work plane. A construction work plane is hidden from the user and is not displayed graphically or listed in the browser. If work features are created as construction:
  /// Deleting any downstream feature that consumes this construction work feature will have the effect of deleting this work feature as well.
  /// If there are no consumers of the construction work feature, it is the responsibility of the creator to delete them since they will never get cleaned up and are not visible to users. </summary>
  ///             </param>
  /// <returns />
  [DispId(83887873 /*0x05000701*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPlane AddByThreePoints([MarshalAs(UnmanagedType.IDispatch), In] object Point1, [MarshalAs(UnmanagedType.IDispatch), In] object Point2, [MarshalAs(UnmanagedType.IDispatch), In] object Point3, [In] bool Construction = false);

  /// <summary>Method that creates a new work plane based on the two input lines. Line1 defines the X axis. If the two lines are not in the same plane, the plane is calculated by crossing the vectors defined by Line1 and Line2. This method is not currently supported when creating a work plane within an assembly.</summary>
  /// <param name="Line1">
  ///     <summary>Input object that represents a line. This object can be a linear Edge, WorkAxis, or SketchLine object.</summary>
  /// </param>
  /// <param name="Line2">
  ///     <summary>Input object that represents a line. This object can be a linear Edge, WorkAxis, or SketchLine object.</summary>
  /// </param>
  /// <param name="Construction">
  ///                 <summary>Optional Input Boolean that specifies whether to create the work plane as a construction plane or not. The default is False, which indicates to create a standard work plane, not a construction work plane. A construction work plane is hidden from the user and is not displayed graphically or listed in the browser. If work features are created as construction: *
  /// Deleting any downstream feature that consumes this construction work feature will have the effect of deleting this work feature as well.
  /// If there are no consumers of the construction work feature, it is the responsibility of the creator to delete them since they will never get cleaned up and are not visible to users. </summary>
  ///             </param>
  /// <returns />
  [DispId(83887874 /*0x05000702*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPlane AddByTwoLines([MarshalAs(UnmanagedType.IDispatch), In] object Line1, [MarshalAs(UnmanagedType.IDispatch), In] object Line2, [In] bool Construction = false);

  [DispId(83887875 /*0x05000703*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPlane AddByLineAndPoint([MarshalAs(UnmanagedType.IDispatch), In] object Line, [MarshalAs(UnmanagedType.IDispatch), In] object Point, [In] bool Construction = false);

  /// <summary>Method that creates a new work plane that is parallel to the input plane and passes through the input point. This method is not currently supported when creating a work plane within an assembly.</summary>
  /// <param name="Plane">
  ///     <summary>Input object that represents a plane. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <param name="Point">
  ///     <summary>Input object that represents a point. This object can be a WorkPoint, Vertex or SketchPoint object.</summary>
  /// </param>
  /// <param name="Construction">
  ///                 <summary>Optional Input Boolean that specifies whether to create the work plane as a construction plane or not. The default is False, which indicates to create a standard work plane, not a construction work plane. A construction work plane is hidden from the user and is not displayed graphically or listed in the browser. If work features are created as construction:
  /// Deleting any downstream feature that consumes this construction work feature will have the effect of deleting this work feature as well.
  /// If there are no consumers of the construction work feature, it is the responsibility of the creator to delete them since they will never get cleaned up and are not visible to users. </summary>
  ///             </param>
  /// <returns />
  [DispId(83887876 /*0x05000704*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPlane AddByPlaneAndPoint([MarshalAs(UnmanagedType.IDispatch), In] object Plane, [MarshalAs(UnmanagedType.IDispatch), In] object Point, [In] bool Construction = false);

  /// <summary>Method that creates a new work plane through the input line at the specified angle from the input plane. This method is not currently supported when creating a work plane within an assembly.</summary>
  /// <param name="Line">
  ///     <summary>Input object that represents a line. This object can be a linear Edge, WorkAxis, or SketchLine object.</summary>
  /// </param>
  /// <param name="Plane">
  ///     <summary>Input object that represents a Plane. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <param name="Angle">
  ///     <summary>Input Variant that defines the offset angle of the work plane from the input plane. This can be a numeric value or a string. The offset angle of a work plane is always defined by a parameter. When a new work plane is created that requires a parameter, that parameter is automatically created when the work plane is created. If a numeric value is supplied the new parameter is set to the value specified. The input value is in radians. If a string is supplied it is used as the expression for the newly created parameter and will be interpreted the same as if the user entered it in a dialog. This means if a value is specified without a unit qualifier it will default to the current document length unit. The following is a valid entry for the angle, assuming the parameter d2 already exists and defines an angle, "d2 + 10 deg." The positive angle direction is computed by crossing the axis vector with the plane normal vector.</summary>
  /// </param>
  /// <param name="Construction">
  ///                 <summary>Optional Input Boolean that specifies whether to create the work plane as a construction plane or not. The default is False, which indicates to create a standard work plane, not a construction work plane. A construction work plane is hidden from the user and is not displayed graphically or listed in the browser. If work features are created as construction:
  /// Deleting any downstream feature that consumes this construction work feature will have the effect of deleting this work feature as well.
  /// If there are no consumers of the construction work feature, it is the responsibility of the creator to delete them since they will never get cleaned up and are not visible to users. </summary>
  ///             </param>
  /// <returns />
  [DispId(83887877 /*0x05000705*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPlane AddByLinePlaneAndAngle([MarshalAs(UnmanagedType.IDispatch), In] object Line, [MarshalAs(UnmanagedType.IDispatch), In] object Plane, [MarshalAs(UnmanagedType.Struct), In] object Angle, [In] bool Construction = false);

  /// <summary>Method that creates a new work plane that is parallel to the input plane at a specified distance in the specified direction. This method is not currently supported when creating a work plane within an assembly.</summary>
  /// <param name="Plane">
  ///     <summary>Input object that represents a Plane. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <param name="Offset">
  ///     <summary>Input Variant that defines the offset distance of the Plane. This can be a numeric value or a string. The offset distance of a work plane is always defined by a parameter. When a new work plane is created that requires a parameter, that parameter is automatically created when the work plane is created. If a numeric value is supplied the new parameter is set to the value specified. The input value is in centimeters. If a string is supplied this will be used as the expression for the newly created parameter and will be interpreted the same as if the user entered it in a dialog. This means if a value is specified without a unit qualifier it will default to the current document length unit. The following is a valid entry for the offset, assuming the parameter d2 already exists and defines a length, "d2 + 3 in." The sign of the value controls which side of the plane the offset is in. A positive value will be in the positive normal side of the plane.</summary>
  /// </param>
  /// <param name="Construction">
  ///                 <summary>Optional Input Boolean that specifies whether to create the work plane as a construction plane or not. The default is False, which indicates to create a standard work plane, not a construction work plane. A construction work plane is hidden from the user and is not displayed graphically or listed in the browser. If work features are created as construction:
  /// Deleting any downstream feature that consumes this construction work feature will have the effect of deleting this work feature as well.
  /// If there are no consumers of the construction work feature, it is the responsibility of the creator to delete them since they will never get cleaned up and are not visible to users. </summary>
  ///             </param>
  /// <returns />
  [DispId(83887878 /*0x05000706*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPlane AddByPlaneAndOffset([MarshalAs(UnmanagedType.IDispatch), In] object Plane, [MarshalAs(UnmanagedType.Struct), In] object Offset, [In] bool Construction = false);

  /// <summary>Method that creates a new work plane through the input point and tangent to the input surface. The input point must lie on the input surface. This method is not currently supported when creating a work plane within an assembly.</summary>
  /// <param name="Point">
  ///     <summary>Input object that represents a point. This object can be a Vertex, WorkPoint, SketchPoint3D, or SketchPoint object.</summary>
  /// </param>
  /// <param name="Face">
  ///     <summary>Input Face object that indicates the tangent surface. This face must either be a cylinder, a cone that is positioned such that a valid tangent exists, a sphere, or a bspline surface.</summary>
  /// </param>
  /// <param name="Construction">
  ///     <summary>Optional Input Boolean that specifies whether to create the work plane as a construction plane or not. The default is False, which indicates to create a standard work plane, not a construction work plane. A construction work plane is hidden from the user and is not displayed graphically or listed in the browser.</summary>
  /// </param>
  /// <returns />
  [DispId(83887884 /*0x0500070C*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPlane AddByPointAndTangent([MarshalAs(UnmanagedType.IDispatch), In] object Point, [MarshalAs(UnmanagedType.Interface), In] Face Face, [In] bool Construction = false);

  /// <summary>Method that creates a new work plane through the input line and tangent to the input surface.&amp;nbsp;This method is not currently supported when creating a work plane within an assembly.</summary>
  /// <param name="Line">
  ///     <summary>Input object that represents a line. This object can be a linear Edge, WorkAxis, SketchLine, or SketchLine3D object.</summary>
  /// </param>
  /// <param name="Face">
  ///     <summary>Input Face object that indicates the tangent surface. This face must either be a cylinder whose axis is parallel to the line, a cone that is positioned such that a valid tangent exists, or a sphere.</summary>
  /// </param>
  /// <param name="ProximityPoint">
  ///     <summary>Input Point object that indicates which of the possible two solutions to use. For cylinders and spheres the plane can be on either side of the surface. Which solution to use will be determined by which side the proximity point is closest to. This point is only used for the initial computation. During a recompute of the model the plane will remain on the same side of the tangent surface regardless of its position relative to the originally specified point.</summary>
  /// </param>
  /// <param name="Construction">
  ///     <summary>Optional Input Boolean that specifies whether to create the work plane as a construction plane or not. The default is False, which indicates to create a standard work plane, not a construction work plane. A construction work plane is hidden from the user and is not displayed graphically or listed in the browser.</summary>
  /// </param>
  /// <returns />
  [DispId(83887879 /*0x05000707*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPlane AddByLineAndTangent([MarshalAs(UnmanagedType.IDispatch), In] object Line, [MarshalAs(UnmanagedType.Interface), In] Face Face, [MarshalAs(UnmanagedType.Interface), In] Point ProximityPoint, [In] bool Construction = false);

  /// <summary>Method that creates a new work plane that is parallel to the input plane and tangent to the input surface. Valid geometry for the face includes cylinders, cones, and spheres. This method is not currently supported when creating a work plane within an assembly.</summary>
  /// <param name="Plane">
  ///     <summary>Input object that represents a Plane. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <param name="Face">
  ///     <summary>Input Face object that indicates the tangent surface. This face must either be a cylinder whose axis is parallel to the plane, a cone that is positioned such that a valid tangent exists, or a sphere.</summary>
  /// </param>
  /// <param name="ProximityPoint">
  ///     <summary>Input Point object that indicates which of the possible two solutions to use. For cylinders and spheres the plane can be on either side of the surface. Which solution to use will be determined by which side the proximity point is closest to. This point is only used for the initial computation. During a recompute the plane will remain on the same side of the tangent surface regardless of its position relative to the originally specified point.</summary>
  /// </param>
  /// <param name="Construction">
  ///     <summary>Optional Input Boolean that specifies whether to create the work plane as a construction plane or not. The default is False, which indicates to create a standard work plane, not a construction work plane. A construction work plane is hidden from the user and is not displayed graphically or listed in the browser.</summary>
  /// </param>
  /// <returns />
  [DispId(83887880 /*0x05000708*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPlane AddByPlaneAndTangent([MarshalAs(UnmanagedType.IDispatch), In] object Plane, [MarshalAs(UnmanagedType.Interface), In] Face Face, [MarshalAs(UnmanagedType.Interface), In] Point ProximityPoint, [In] bool Construction = false);

  /// <summary>Method that creates a new work plane that passes through the point and is normal to the input curve. The point must lie on the curve, as described below. This method is not currently supported when creating a work plane within an assembly.</summary>
  /// <param name="CurveEntity">
  ///     <summary>Input object that represents a curve entity. This object can be an Edge, 3D sketch entity, or a 2D sketch entity. For an Edge or 3D sketch entity the geometry must be a Spline, Arc, Circle, EllipticalArc, or Ellipse. For a 2D sketch entity, the geometry must be a Spline2d, Arc2d, Circle2d, EllipticalArc2d, or Ellipse2d.</summary>
  /// </param>
  /// <param name="Point">
  ///     <summary>Input object that represents a point. This object can be a WorkPoint, Vertex, SketchPoint, or SketchPoint3D object. If the input curve is a 2D sketch entity, the point must be a SketchPoint that meets one of the following conditions: start or end point of the curve, one of the fit points of a spline, or constrained to the curve with a coincident constraint. If the input curve is a 3D curve, the point must be related to the curve. For a 3D point to be related to a 3D curve, it can be the start, mid, or end point of the curve.</summary>
  /// </param>
  /// <param name="Construction">
  ///                 <summary>Optional Input Boolean that specifies whether to create the work plane as a construction plane or not. The default is False which indicates to create a standard work plane, not a construction work plane. A construction work plane is hidden from the user and is not displayed graphically or listed in the browser. If work features are created as construction:
  /// Deleting any downstream feature that consumes this construction work feature will have the effect of deleting this work feature as well.
  /// If there are no consumers of the construction work feature, it is the responsibility of the creator to delete them since they will never get cleaned up and are not visible to users. </summary>
  ///             </param>
  /// <returns />
  [DispId(83887882 /*0x0500070A*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPlane AddByNormalToCurve([MarshalAs(UnmanagedType.IDispatch), In] object CurveEntity, [MarshalAs(UnmanagedType.IDispatch), In] object Point, [In] bool Construction = false);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83887883 /*0x0500070B*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPlane _AddByTwoPlanes([MarshalAs(UnmanagedType.IDispatch), In] object Plane1, [MarshalAs(UnmanagedType.IDispatch), In] object Plane2, [In] bool Construction = false);

  /// <summary>Creates a new work plane that bisects the two input planes. This method is not currently supported when creating a work plane within an assembly.</summary>
  /// <param name="Plane1">
  ///     <summary>Input object that represents a plane.  This object can be a planar Face, WorkPlane or PlanarSketch object.</summary>
  /// </param>
  /// <param name="Plane2">
  ///     <summary>Input object that represents a plane.  This object can be a planar Face, WorkPlane or PlanarSketch object.</summary>
  /// </param>
  /// <param name="QuadrantPoint">
  ///     <summary>Optional input Point to indicate which quadrant the new work plane should be created in. If the two input planes are parallel this argument will be ignored, while the two input planes are intersected then this argument is required to determine which quadrant the new work plane will be created in.</summary>
  /// </param>
  /// <param name="Construction">
  ///     <summary>Optional input Boolean that specifies whether to create the work plane as a construction plane or not.  The default is False, which indicates to create a standard work plane, not a construction work plane.  A construction work plane is hidden from the user and is not displayed graphically or listed in the browser.</summary>
  /// </param>
  /// <returns />
  [DispId(83887886 /*0x0500070E*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPlane AddByTwoPlanes([MarshalAs(UnmanagedType.IDispatch), In] object Plane1, [MarshalAs(UnmanagedType.IDispatch), In] object Plane2, [MarshalAs(UnmanagedType.Struct), In, Optional] object QuadrantPoint, [In] bool Construction = false);

  /// <summary>Method that creates a new work plane at the position and orientation defined by the point and X and Y axis vectors. When used to create a work plane within an assembly the resulting work plane will return an AssemblyWorkPlaneDef definition.</summary>
  /// <param name="OriginPoint">
  ///     <summary>Input Point object that defines the origin of the work plane.</summary>
  /// </param>
  /// <param name="XAxis">
  ///     <summary>Input UnitVector object that defines the X-axis vector of the work plane.</summary>
  /// </param>
  /// <param name="YAxis">
  ///     <summary>Input UnitVector object that defines the Y-axis vector of the work plane.</summary>
  /// </param>
  /// <param name="Construction">
  ///                 <summary>Optional Input Boolean that specifies whether to create the work plane as a construction plane or not. The default is False, which indicates to create a standard work plane, not a construction work plane. A construction work plane is hidden from the user and is not displayed graphically or listed in the browser. If work features are created as construction:
  /// Deleting any downstream feature that consumes this construction work feature will have the effect of deleting this work feature as well.
  /// If there are no consumers of the construction work feature, it is the responsibility of the creator to delete them since they will never get cleaned up and are not visible to users. </summary>
  ///             </param>
  /// <returns />
  [DispId(83887881 /*0x05000709*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPlane AddFixed([MarshalAs(UnmanagedType.Interface), In] Point OriginPoint, [MarshalAs(UnmanagedType.Interface), In] UnitVector XAxis, [MarshalAs(UnmanagedType.Interface), In] UnitVector YAxis, [In] bool Construction = false);

  /// <summary>Method that creates a new work plane at the mid-plane of the torus specified by the input face. This method is not currently supported when creating a work plane within an assembly.</summary>
  /// <param name="Face">
  ///     <summary>Input Face object that represents a torus surface.</summary>
  /// </param>
  /// <param name="Construction">
  ///     <summary>Optional Input Boolean that specifies whether to create the work plane as a construction plane or not. The default is False, which indicates to create a standard work plane, not a construction work plane. A construction work plane is hidden from the user and is not displayed graphically or listed in the browser.</summary>
  /// </param>
  /// <returns />
  [DispId(83887885 /*0x0500070D*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPlane AddByTorusMidPlane([MarshalAs(UnmanagedType.Interface), In] Face Face, [In] bool Construction = false);
}
