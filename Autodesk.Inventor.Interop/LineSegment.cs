// Decompiled with JetBrains decompiler
// Type: Inventor.LineSegment
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The LineSegment object represents a line segment. The object created is a transient mathematical object and is not displayed graphically.</summary>
[Guid("607CC753-5796-4409-85F4-9EA576EAA417")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[DefaultMember("GetLineSegmentData")]
[ComImport]
public interface LineSegment
{
  /// <summary>Method that returns the data defining this line segment.</summary>
  /// <param name="StartPoint">
  ///     <summary>Input/output Double that specifies the start point.</summary>
  /// </param>
  /// <param name="EndPoint">
  ///     <summary>Input/output Double that specifies the end point.</summary>
  /// </param>
  /// <returns />
  [DispId(0)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetLineSegmentData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] StartPoint, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] EndPoint);

  /// <summary>Method that sets the data defining this line segment.</summary>
  /// <param name="StartPoint">
  ///     <summary>Input/output Double that specifies the start point.</summary>
  /// </param>
  /// <param name="EndPoint">
  ///     <summary>Input/output Double that defines the end point.</summary>
  /// </param>
  /// <returns />
  [DispId(67129858)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutLineSegmentData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] StartPoint, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] EndPoint);

  /// <summary>Specifies the start point of the line segment.</summary>
  [DispId(67129859)]
  Point StartPoint { [DispId(67129859), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67129859), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the end point of the line segment.</summary>
  [DispId(67129860)]
  Point EndPoint { [DispId(67129860), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67129860), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that returns the midpoint of the line segment.</summary>
  [DispId(67129861)]
  Point MidPoint { [DispId(67129861), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the direction of the line segment.</summary>
  [DispId(67129862)]
  UnitVector Direction { [DispId(67129862), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the CurveEvaluator for this line segment.</summary>
  [DispId(67129863)]
  CurveEvaluator Evaluator { [DispId(67129863), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that returns the distance to the specified point.</summary>
  /// <param name="Point">
  ///     <summary>Point object that specifies the point to which the distance is to be returned.</summary>
  /// </param>
  /// <returns />
  [DispId(67129864)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double DistanceTo([MarshalAs(UnmanagedType.Interface), In] Point Point);

  /// <summary>Method that returns Point objects that represent the points at the intersection of the Line/LineSegment and the input curve. Returns Nothing if the curves overlap or are parallel.</summary>
  /// <param name="Curve">
  ///     <summary>Input object. This can be a Line, LineSegment, Arc3d, EllipticalArc, Circle, EllipseFull, or a BSplineCurve.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Optional input Double that specifies the linear tolerance to use for intersection computation.  If not specified, the default internal tolerance is used.</summary>
  /// </param>
  /// <returns />
  [DispId(67129865)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectsEnumerator IntersectWithCurve([MarshalAs(UnmanagedType.IDispatch), In] object Curve, [In] double Tolerance = 0.0);

  /// <summary>Method that returns Point objects that represent the points at the intersection of the Line/LineSegment and the input surface. Returns Nothing if the Line/LineSegment lies on the surface or it is parallel to the surface.</summary>
  /// <param name="Surface">
  ///     <summary>Input object. This can be a Plane, Cone, Cylinder, EllipticalCone, EllipticalCylinder, Sphere, Torus or a BSplineSurface.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Optional input Double that specifies the linear tolerance to use for intersection computation.  If not specified, the default internal tolerance is used.</summary>
  /// </param>
  /// <returns />
  [DispId(67129866)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectsEnumerator IntersectWithSurface([MarshalAs(UnmanagedType.IDispatch), In] object Surface, [In] double Tolerance = 0.0);

  /// <summary>Creates a copy of this LineSegment object. The result is entirely independent and can be edited without affecting the original LineSegment object.</summary>
  /// <returns />
  [DispId(67129867)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  LineSegment Copy();
}
