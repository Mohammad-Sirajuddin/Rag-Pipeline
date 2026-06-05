// Decompiled with JetBrains decompiler
// Type: Inventor.Line
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The Line object. The object created is a transient mathematical object and is not displayed graphically. For more information, see the Transient Geometry article in the overview section.</summary>
[Guid("CB69F178-558E-11D3-B793-0060B0F159EF")]
[DefaultMember("GetLineData")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface Line
{
  /// <summary>Get the data defining this line.</summary>
  /// <param name="RootPoint">
  ///     <summary>Input/output Double that specifies the root point of the line.</summary>
  /// </param>
  /// <param name="Direction">
  ///     <summary>Input/output Double that specifies the direction of the line.</summary>
  /// </param>
  /// <returns />
  [DispId(0)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetLineData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] RootPoint, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Direction);

  /// <summary>Method that sets the data defining this line.</summary>
  /// <param name="RootPoint">
  ///     <summary>Input/output Double that specifies the root point of the line.</summary>
  /// </param>
  /// <param name="Direction">
  ///     <summary>Input/output Double that specifies the direction of the line.</summary>
  /// </param>
  /// <returns />
  [DispId(67111986)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutLineData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] RootPoint, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Direction);

  /// <summary>Specifies the root point of the line.</summary>
  [DispId(67111987)]
  Point RootPoint { [DispId(67111987), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67111987), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the direction of the line.</summary>
  [DispId(67111988)]
  UnitVector Direction { [DispId(67111988), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67111988), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets the CurveEvaluator for the line.</summary>
  [DispId(67111989)]
  CurveEvaluator Evaluator { [DispId(67111989), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(67111990)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool get_IsColinearTo([MarshalAs(UnmanagedType.IDispatch), In] object Line, [In] double Tolerance = 0.0);

  /// <summary>Method that returns the distance to the specified point.</summary>
  /// <param name="Point">
  ///     <summary>Point object that specifies the point to which the distance is to be returned.</summary>
  /// </param>
  /// <returns />
  [DispId(67111991)]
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
  [DispId(67111992)]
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
  [DispId(67111993)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectsEnumerator IntersectWithSurface([MarshalAs(UnmanagedType.IDispatch), In] object Surface, [In] double Tolerance = 0.0);

  /// <summary>Creates a copy of this Line object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original Line object.</summary>
  /// <returns />
  [DispId(67111994)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Line Copy();
}
