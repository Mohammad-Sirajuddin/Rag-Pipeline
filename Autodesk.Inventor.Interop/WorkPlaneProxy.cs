// Decompiled with JetBrains decompiler
// Type: Inventor.WorkPlaneProxy
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>This is an assembly-context proxy object derived from its native definition-context object.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("3CBE8A9F-3D92-11D5-8DEE-0010B541CAA8")]
[ComImport]
public interface WorkPlaneProxy
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property returning the parent &lt;link Inventor::ComponentDefinition, ComponentDefinition&gt; object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ComponentDefinition Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Specifies whether the work plane is adaptive.</summary>
  [DispId(83887617 /*0x05000601*/)]
  bool Adaptive { [DispId(83887617 /*0x05000601*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83887617 /*0x05000601*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Boolean property that returns whether the work plane is a construction work plane or not. A construction work plane is hidden from the user and is not displayed graphically or listed in the browser. Some properties and methods of the WorkPlane object will behave differently for a construction work plane. These are Adaptive, Name, Visible, GetSize, and SetSize.</summary>
  [DispId(83887618 /*0x05000602*/)]
  bool Construction { [DispId(83887618 /*0x05000602*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns one of the work plane definition objects. Which definition object returned will depend on how the work plane is defined. The DefinitionType property can be used to determine the type of definition the Definition property will return.</summary>
  [DispId(83887619 /*0x05000603*/)]
  object Definition { [DispId(83887619 /*0x05000603*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the type of definition that is used to define the work plane. This can be kThreePointsWorkPlane, kTwoLinesWorkPlane, kLineAndPointWorkPlane, kPlaneAndPointWorkPlane, kLinePlaneAndAngleWorkPlane, kPlaneAndOffsetWorkPlane, kLineAndTangentWorkPlane, kPlaneAndTangentWorkPlane, kSketchWorkPlane, kFixedWorkPlane, kNormalToCurveWorkPlane, kTwoPlanesWorkPlane, kTorusMidPlaneWorkPlane, or AssemblyWorkPlane.</summary>
  [DispId(83887620 /*0x05000604*/)]
  WorkPlaneDefinitionEnum DefinitionType { [DispId(83887620 /*0x05000604*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the collection of objects that have a direct dependency on the work plane.</summary>
  [DispId(83887621 /*0x05000605*/)]
  ObjectCollection Dependents { [DispId(83887621 /*0x05000605*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the collection of objects that the work plane is dependent on.</summary>
  [DispId(83887622 /*0x05000606*/)]
  ObjectCollection DrivenBy { [DispId(83887622 /*0x05000606*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets/Sets the Boolean flag that specifies whether this work plane is grounded or not.</summary>
  [DispId(83887642)]
  bool Grounded { [DispId(83887642), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83887642), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the name of the work plane.</summary>
  [DispId(83887624 /*0x05000608*/)]
  string Name { [DispId(83887624 /*0x05000608*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(83887624 /*0x05000608*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that returns a Plane's geometry. The Plane object returned provides information about the position and normal of the work plane.</summary>
  [DispId(83887625 /*0x05000609*/)]
  Plane Plane { [DispId(83887625 /*0x05000609*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Specifies the visibility of the work plane.</summary>
  [DispId(83887626 /*0x0500060A*/)]
  bool Visible { [DispId(83887626 /*0x0500060A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83887626 /*0x0500060A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that deletes the work plane. Optionally the dependent objects will be deleted. This method will fail in the case where this object was created as a result of a derived part. The HasReferenceComponent property can be used to determine when this is the case.</summary>
  /// <param name="RetainDependents">
  ///     <summary>Optional input Boolean that specifies whether any dependent objects should also be deleted. If True, no dependent objects will be deleted. This argument is ignored in the case of an assembly work plane.</summary>
  /// </param>
  /// <returns />
  [DispId(83887627 /*0x0500060B*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete([In] bool RetainDependents = false);

  /// <summary>Method that gets the current size of the displayed graphics for the work plane. The returned points are in the coordinate space of the workplane.</summary>
  /// <param name="Point1">
  ///     <summary>Output Point object that defines the first corner of the work plane.</summary>
  /// </param>
  /// <param name="Point2">
  ///     <summary>Output Point object that defines the diagonal corner of the work plane.</summary>
  /// </param>
  /// <returns />
  [DispId(83887628 /*0x0500060C*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetSize([MarshalAs(UnmanagedType.Interface)] out Point Point1, [MarshalAs(UnmanagedType.Interface)] out Point Point2);

  /// <summary>Method that sets the current size of the displayed graphics for the work plane.</summary>
  /// <param name="Point1">
  ///     <summary>Input object that defines the first corner of the work plane.</summary>
  /// </param>
  /// <param name="Point2">
  ///     <summary>Input &lt;link Inventor::Point, Point&gt; object that defines the diagonal corner of the work plane.</summary>
  /// </param>
  /// <returns />
  [DispId(83887629 /*0x0500060D*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetSize([MarshalAs(UnmanagedType.Interface), In] Point Point1, [MarshalAs(UnmanagedType.Interface), In] Point Point2);

  /// <summary>Method that returns the position and orientation of a work plane. When sketches are created on a work plane they inherit the work plane's origin and orientation. This method is useful to predetermine what the orientation will be before the sketch is created.</summary>
  /// <param name="Origin">
  ///     <summary>Output Point object that defines the origin of the work plane.</summary>
  /// </param>
  /// <param name="XAxis">
  ///     <summary>Output UnitVector object that defines the X-axis vector of the work plane.</summary>
  /// </param>
  /// <param name="YAxis">
  ///     <summary>Output UnitVector object that defines the Y-axis vector of the work plane.</summary>
  /// </param>
  /// <returns />
  [DispId(83887630 /*0x0500060E*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetPosition([MarshalAs(UnmanagedType.Interface)] out Point Origin, [MarshalAs(UnmanagedType.Interface)] out UnitVector XAxis, [MarshalAs(UnmanagedType.Interface)] out UnitVector YAxis);

  /// <summary>Property that returns an enum indicating the current state of the object.</summary>
  [DispId(83887641)]
  HealthStatusEnum HealthStatus { [DispId(83887641), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that redefines the work plane to be based on the three input points.</summary>
  /// <param name="Point1">
  ///     <summary>Input object that represents a point. This object can be a WorkPoint, Vertex, SketchPoint, or SketchPoint3D object.</summary>
  /// </param>
  /// <param name="Point2">
  ///     <summary>Input object that represents a point. This object can be a WorkPoint, Vertex, SketchPoint, or SketchPoint3D object.</summary>
  /// </param>
  /// <param name="Point3">
  ///     <summary>Input object that represents a point. This object can be a WorkPoint, Vertex, SketchPoint, or SketchPoint3D object.</summary>
  /// </param>
  /// <returns />
  [DispId(83887631 /*0x0500060F*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByThreePoints([MarshalAs(UnmanagedType.IDispatch), In] object Point1, [MarshalAs(UnmanagedType.IDispatch), In] object Point2, [MarshalAs(UnmanagedType.IDispatch), In] object Point3);

  /// <summary>Method that redefines the work plane to be based on the two input lines.</summary>
  /// <param name="Line1">
  ///     <summary>Input object that represents a line. This object can be a linear Edge, WorkAxis, SketchLine, or SketchLine3D object.</summary>
  /// </param>
  /// <param name="Line2">
  ///     <summary>Input object that represents a line. This object can be a linear Edge, WorkAxis, SketchLine, or SketchLine3D object.</summary>
  /// </param>
  /// <returns />
  [DispId(83887632 /*0x05000610*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByTwoLines([MarshalAs(UnmanagedType.IDispatch), In] object Line1, [MarshalAs(UnmanagedType.IDispatch), In] object Line2);

  /// <summary>Method that redefines the work plane to be parallel to the input plane and passing through the input point.</summary>
  /// <param name="Plane">
  ///     <summary>Input object that represents a Plane. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <param name="Point">
  ///     <summary>Input object that represents a point. This object can be a WorkPoint, Vertex, SketchPoint, or SketchPoint3D object.</summary>
  /// </param>
  /// <returns />
  [DispId(83887634)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByPlaneAndPoint([MarshalAs(UnmanagedType.IDispatch), In] object Plane, [MarshalAs(UnmanagedType.IDispatch), In] object Point);

  /// <summary>Method that redefines the work plane to be through the input line at the specified angle from the input plane.</summary>
  /// <param name="Line">
  ///     <summary>Input object that represents a line. This object can be a linear Edge, WorkAxis, SketchLine, or SketchLine3D object.</summary>
  /// </param>
  /// <param name="Plane">
  ///     <summary>Input object that represents a Plane. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <param name="Angle">
  ///     <summary>Input Variant that defines the offset angle of the work plane from the input plane. This can be a numeric value or a string. The offset angle of a work plane is always defined by a parameter. When a new work plane is created, the parameter is automatically created. If a numeric value is supplied the new parameter is set to the value specified and the value is always in radians. If a string is supplied it is used as the expression for the newly created parameter and will be interpreted the same as if the user entered it in a dialog. This means if a value is specified without a unit qualifier it will default to the current document length unit. The following is a valid entry for the angle, assuming the parameter d2 already exists and defines an angle, 'd2 + 10 deg'. The positive angle direction is computed by crossing the axis vector with the plane normal vector.</summary>
  /// </param>
  /// <returns />
  [DispId(83887635)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByLinePlaneAndAngle([MarshalAs(UnmanagedType.IDispatch), In] object Line, [MarshalAs(UnmanagedType.IDispatch), In] object Plane, [MarshalAs(UnmanagedType.Struct), In] object Angle);

  /// <summary>Method that redefines the work plane to be parallel to the input plane at a specified distance in the specified direction.</summary>
  /// <param name="Plane">
  ///     <summary>Input object that represents a Plane. This object can be a planar Face, WorkPlane, or Sketch object..</summary>
  /// </param>
  /// <param name="Offset">
  ///     <summary>Input Variant that defines the offset distance of the Plane. This can be a numeric value or a string. The offset distance of a work plane is always defined by a parameter. When a new work plane is created that requires a parameter, that parameter is automatically created when the work plane is created. If a numeric value is supplied the new parameter is set to the value specified. The input value is in centimeters. If a string is supplied this will be used as the expression for the newly created parameter and will be interpreted the same as if the user entered it in a dialog. This means if a value is specified without a unit qualifier it will default to the current document length unit. The following is a valid entry for the offset, assuming the parameter d2 already exists and defines a length, 'd2 + 3 in'. The sign of the value controls which side of the plane the offset is in. A positive value will be in the positive normal side of the plane.</summary>
  /// </param>
  /// <returns />
  [DispId(83887636)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByPlaneAndOffset([MarshalAs(UnmanagedType.IDispatch), In] object Plane, [MarshalAs(UnmanagedType.Struct), In] object Offset);

  /// <summary>Method that redefines the work plane to pass through the input point and normal to the input curve.</summary>
  /// <param name="CurveEntity">
  ///     <summary>Input object that represents a curve entity. This object can be an Edge, 3D sketch entity, 2D sketch entity or a WorkAxis. For an Edge or 3D sketch entity the geometry must be a Spline, Arc, Circle, EllipticalArc, or Ellipse. For a 2D sketch entity, the geometry must be a Spline2d, Arc2d, Circle2d, EllipticalArc2d, or Ellipse2d.</summary>
  /// </param>
  /// <param name="Point">
  ///     <summary>Input object that represents a point, The point must lie on the curve, as described below. This object can be a WorkPoint, Vertex, SketchPoint, or SketchPoint3D object. If the input curve is a 2D sketch entity, the point must be a SketchPoint that meets one of the following conditions: start or end point of the curve, one of the fit points of a spline, or constrained to the curve with a coincident constraint. If the input curve is a 3D curve, the point must be related to the curve. For a 3D point to be related to a 3D curve, it can be the start, mid, or end point of the curve.</summary>
  /// </param>
  /// <returns />
  [DispId(83887781)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByNormalToCurve([MarshalAs(UnmanagedType.IDispatch), In] object CurveEntity, [MarshalAs(UnmanagedType.IDispatch), In] object Point);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83887782)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _SetByTwoPlanes([MarshalAs(UnmanagedType.IDispatch), In] object Plane1, [MarshalAs(UnmanagedType.IDispatch), In] object Plane2);

  /// <summary>Method that redefines a bisection work plane to be based on the two planes.</summary>
  /// <param name="Plane1">
  ///     <summary>Input object that represents a plane.  This object can be a planar Face, WorkPlane or PlanarSketch object.</summary>
  /// </param>
  /// <param name="Plane2">
  ///     <summary>Input object that represents a plane.  This object can be a planar Face, WorkPlane or PlanarSketch object.</summary>
  /// </param>
  /// <param name="QuadrantPoint">
  ///     <summary>Optional input Point to indicate which quadrant the new work plane should be created in. If the two input planes are parallel this argument will be ignored, while the two input planes are intersected then this argument is required to determine which quadrant the new work plane will be created in.</summary>
  /// </param>
  /// <returns />
  [DispId(83887787)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByTwoPlanes([MarshalAs(UnmanagedType.IDispatch), In] object Plane1, [MarshalAs(UnmanagedType.IDispatch), In] object Plane2, [MarshalAs(UnmanagedType.Struct), In, Optional] object QuadrantPoint);

  /// <summary>Method that redefines the work plane to be through the input line and tangent to the input surface.</summary>
  /// <param name="Line">
  ///     <summary>Input object that represents a line. This object can be a linear Edge, WorkAxis, SketchLine, or SketchLine3D object.</summary>
  /// </param>
  /// <param name="Face">
  ///     <summary>Input Face object that indicates the tangent surface. Valid geometry for the face includes cylinders, cones, and spheres. This face must either be a cylinder whose axis is parallel to the line, a cone that is positioned such that a valid tangent exists, or a sphere.</summary>
  /// </param>
  /// <param name="ProximityPoint">
  ///     <summary>Input Point object that indicates which of the possible two solutions to use. For cylinders and spheres the plane can be on either side of the surface. Which solution to use will be determined by which side the proximity point is closest to. This point is only used for the initial computation. During a recompute of the model the plane will remain on the same side of the tangent surface regardless of its position relative to the originally specified point.</summary>
  /// </param>
  /// <returns />
  [DispId(83887637)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByLineAndTangent([MarshalAs(UnmanagedType.IDispatch), In] object Line, [MarshalAs(UnmanagedType.Interface), In] Face Face, [MarshalAs(UnmanagedType.Interface), In] Point ProximityPoint);

  /// <summary>Method that redefines the work plane to be parallel to the input plane and tangent to the input surface.</summary>
  /// <param name="Plane">
  ///     <summary>Input object that represents a Plane. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <param name="Face">
  ///     <summary>Input Face object that indicates the tangent surface. This face must either be a cylinder whose axis is parallel to the line, a cone that is positioned such that a valid tangent exists, or a sphere.</summary>
  /// </param>
  /// <param name="ProximityPoint">
  ///     <summary>Input Point object that indicates which of the possible two solutions to use. Valid geometry for the face includes cylinders, cones, and spheres. For cylinders and spheres the plane can be on either side of the surface. Which solution to use will be determined by which side the proximity point is closest to. This point is only used for the initial computation. During a recompute the plane will remain on the same side of the tangent surface regardless of its position relative to the originally specified point.</summary>
  /// </param>
  /// <returns />
  [DispId(83887638)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByPlaneAndTangent([MarshalAs(UnmanagedType.IDispatch), In] object Plane, [MarshalAs(UnmanagedType.Interface), In] Face Face, [MarshalAs(UnmanagedType.Interface), In] Point ProximityPoint);

  /// <summary>Method that redefines the work plane to pass through the input point and tangent to the input surface.</summary>
  /// <param name="Point">
  ///     <summary>Input object that represents a point. This object can be a Vertex, WorkPoint, SketchPoint3D or SketchPoint object. The input point must lie on the input surface.</summary>
  /// </param>
  /// <param name="Face">
  ///     <summary>Input Face object that indicates the tangent surface. This face must either be a cylinder, a cone that is positioned such that a valid tangent exists, a sphere or a bspline surface.</summary>
  /// </param>
  /// <returns />
  [DispId(83887649)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByPointAndTangent([MarshalAs(UnmanagedType.IDispatch), In] object Point, [MarshalAs(UnmanagedType.Interface), In] Face Face);

  /// <summary>Method that redefines the work plane to be at the mid-plane of the torus specified by the input face.</summary>
  /// <param name="Face">
  ///     <summary>Input Face object that represents a torus surface.</summary>
  /// </param>
  /// <returns />
  [DispId(83887650)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByTorusMidPlane([MarshalAs(UnmanagedType.Interface), In] Face Face);

  /// <summary>Method that redefines the work plane at the position and orientation defined by the point and X and Y axis vectors.</summary>
  /// <param name="OriginPoint">
  ///     <summary>Input Point object that defines the origin of the work plane.</summary>
  /// </param>
  /// <param name="XAxis">
  ///     <summary>Input UnitVector object that defines the X-axis vector of the work plane.</summary>
  /// </param>
  /// <param name="YAxis">
  ///     <summary>Input UnitVector object that defines the Y-axis vector of the work plane.</summary>
  /// </param>
  /// <returns />
  [DispId(83887639)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetFixed([MarshalAs(UnmanagedType.Interface), In] Point OriginPoint, [MarshalAs(UnmanagedType.Interface), In] UnitVector XAxis, [MarshalAs(UnmanagedType.Interface), In] UnitVector YAxis);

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

  /// <summary>Property that returns the referenced WorkPlane in the case where this work plane was created using a referenced component. An example of this is when a work plane is selected as part of a derived part. The HasReferenceComponent property indicates if this work plane is based on a referenced component or not. This property returns Nothing in the case where it is not based on a referenced component.</summary>
  [DispId(83887777)]
  WorkPlane ReferencedEntity { [DispId(83887777), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that specifies if the object was created as the result of a derived part.</summary>
  [DispId(83887778)]
  bool HasReferenceComponent { [DispId(83887778), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the ReferenceComponent that resulted in the creation of this feature.</summary>
  [DispId(83887779)]
  ReferenceComponent ReferenceComponent { [DispId(83887779), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that repositions the end-of-part marker relative to the object this method is called from. The argument defines if the end-of-part marker will be positioned just before or just after the object. If the object is contained within another object and is not in the top level of the browser, the positioning of the marker will be relative to the top-level object the calling object is contained within. An example of this case is a sketch that has not been shared and has been consumed by a feature. Another example is a nested work feature.</summary>
  /// <param name="Before">
  ///     <summary>Input Boolean that indicates if the end of part marker should be immediately before or after this work feature. A value of True indicates before and False indicates after.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706472)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetEndOfPart([In] bool Before);

  /// <summary>Property that gets whether the work plane was created by a pattern. If so, edits and delete are not allowed.</summary>
  [DispId(83887643)]
  bool IsPatternElement { [DispId(83887643), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that reverses the normal of the work plane. The current normal direction can be determined by using the Plane object returned by Plane property of the work plane.</summary>
  /// <returns />
  [DispId(83887623 /*0x05000607*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void FlipNormal();

  /// <summary>Gets and sets whether the work plane is shared or not.</summary>
  [DispId(83887644)]
  bool Shared { [DispId(83887644), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83887644), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets whether the WorkPlane is consumed or not.</summary>
  [DispId(83887645)]
  bool Consumed { [DispId(83887645), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets whether the inputs to this feature should be nested under this feature in the browser.</summary>
  [DispId(83887646)]
  bool ConsumeInputs { [DispId(83887646), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83887646), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that indicates whether the work plane belongs to a 3d sketch.</summary>
  [DispId(83887783)]
  bool IsParentSketch { [DispId(83887783), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the parent 3d sketch if this work plane belongs to a 3d sketch, Gets Nothing otherwise.</summary>
  [DispId(83887784)]
  Sketch3D ParentSketch { [DispId(83887784), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets whether this work plane should be resized automatically based on the component size.</summary>
  [DispId(83887780)]
  bool AutoResize { [DispId(83887780), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83887780), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns whether this object is owned by a feature. If True, the OwnedBy property returns the owning feature.</summary>
  [DispId(83887647)]
  bool IsOwnedByFeature { [DispId(83887647), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the client feature that owns this object.&amp;nbsp;This property returns Nothing if the IsOwnedByFeature property returns False.</summary>
  [DispId(83887648 /*0x05000620*/)]
  PartFeature OwnedBy { [DispId(83887648 /*0x05000620*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns whether the work plane belongs to a coordinate system. If so, edits and delete are not allowed.</summary>
  [DispId(83887785)]
  bool IsCoordinateSystemElement { [DispId(83887785), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets whether the object is exported. Objects must be marked for export in order for them to be derived.</summary>
  [DispId(83887786)]
  bool Exported { [DispId(83887786), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83887786), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the object in the context of the definition instead of the containing assembly.</summary>
  [DispId(67114033)]
  WorkPlane NativeObject { [DispId(67114033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ComponentOccurrence that the native object is being referenced through. The returned occurrence is the containing occurrence.</summary>
  [DispId(67114035)]
  ComponentOccurrence ContainingOccurrence { [DispId(67114035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
