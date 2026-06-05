// Decompiled with JetBrains decompiler
// Type: Inventor.Plane
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The Plane object. A plane object is infinite. The object created is a transient mathematical object and is not displayed graphically. For more information, see the Transient Geometry article in the overviews section.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[DefaultMember("GetPlaneData")]
[Guid("CB69F17A-558E-11D3-B793-0060B0F159EF")]
[ComImport]
public interface Plane
{
  /// <summary>Method that gets the data defining this plane.</summary>
  /// <param name="RootPoint">
  ///     <summary>Input/output Double that specifies the root point of the plane.</summary>
  /// </param>
  /// <param name="Normal">
  ///     <summary>Input/output array of Doubles that specifies the normal for the plane.</summary>
  /// </param>
  /// <returns />
  [DispId(0)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetPlaneData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] RootPoint, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Normal);

  /// <summary>Method that sets the data defining this plane.</summary>
  /// <param name="RootPoint">
  ///     <summary>Input/output Double that specifies the root point of the plane.</summary>
  /// </param>
  /// <param name="Normal">
  ///     <summary>Input/output array of Doubles that specifies the normal for the plane.</summary>
  /// </param>
  /// <returns />
  [DispId(67112242)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutPlaneData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] RootPoint, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Normal);

  /// <summary>Gets the root point for this plane.</summary>
  [DispId(67112243)]
  Point RootPoint { [DispId(67112243), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67112243), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that indicates the vector for a specific normal in the set.</summary>
  [DispId(67112244)]
  UnitVector Normal { [DispId(67112244), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67112244), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets the surface evaluator for this plane.</summary>
  [DispId(67112245)]
  SurfaceEvaluator Evaluator { [DispId(67112245), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(67112246)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool get_IsCoplanarTo([MarshalAs(UnmanagedType.Interface), In] Plane Plane, [In] double Tolerance = 0.0);

  [DispId(67112247)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool get_IsParallelTo([MarshalAs(UnmanagedType.IDispatch), In] object LineOrPlane, [In] double Tolerance = 0.0);

  [DispId(67112248)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool get_IsPerpendicularTo([MarshalAs(UnmanagedType.IDispatch), In] object LineOrPlane, [In] double Tolerance = 0.0);

  /// <summary>Compute the intersection point of this Plane and the specified Line. If the Plane and the Line are parallel, this method will fail.</summary>
  /// <param name="Line">
  ///     <summary>Input object that represents a line. This object can be a Line or LineSegment object.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Input Double that specifies the tolerance.</summary>
  /// </param>
  /// <returns />
  [DispId(67112249)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point IntersectWithLine([MarshalAs(UnmanagedType.IDispatch), In] object Line, [In] double Tolerance = 0.0);

  /// <summary>Compute the intersection line of this Plane and the specified Plane. If the two Planes are parallel, this method will fail.</summary>
  /// <param name="Plane">
  ///     <summary>Input Plane object that represents a Plane.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Input Double that specifies the tolerance.</summary>
  /// </param>
  /// <returns />
  [DispId(67112250)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Line IntersectWithPlane([MarshalAs(UnmanagedType.Interface), In] Plane Plane, [In] double Tolerance = 0.0);

  /// <summary>Determine the distance between this plane and the specified point.</summary>
  /// <param name="Point">
  ///     <summary>Input object that specifies the point.</summary>
  /// </param>
  /// <returns />
  [DispId(67112251)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double DistanceTo([MarshalAs(UnmanagedType.Interface), In] Point Point);

  /// <summary>Gets the intersection points of the Plane and the input curve. Note that 3D transient geometry should be supplied. Obtain 3D transient geometry from any sktech entities or 2D geometry before calling this method (for example, by calling the Geometry method of the entity).</summary>
  /// <param name="Curve">
  ///     <summary>Input object that represents a Curve.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Input Double that specifies the tolerance.</summary>
  /// </param>
  /// <returns />
  [DispId(67112252)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectsEnumerator IntersectWithCurve([MarshalAs(UnmanagedType.IDispatch), In] object Curve, [In] double Tolerance = 0.0);

  /// <summary>Gets the intersection curves and points between the plane and the input surface.</summary>
  /// <param name="Surface">
  ///     <summary>Input object that specifies the surface to intersect with the plane. The input can be any of the transient surface objects (Plane, Cone, Cylinder, EllipticalCone, EllipticalCylinder, Sphere, Torus or a BSplineSurface.)</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Optional input Double that specifies the linear tolerance to use for intersection computation.  If not specified, the default internal tolerance is used.</summary>
  /// </param>
  /// <returns />
  [DispId(67112253)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectsEnumerator IntersectWithSurface([MarshalAs(UnmanagedType.IDispatch), In] object Surface, [In] double Tolerance = 0.0);

  /// <summary>Creates a copy of this Plane object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original Plane object.</summary>
  /// <returns />
  [DispId(67112254)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Plane Copy();
}
