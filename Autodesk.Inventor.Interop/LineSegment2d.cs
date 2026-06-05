// Decompiled with JetBrains decompiler
// Type: Inventor.LineSegment2d
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The LineSegment2d object. The object is a transient mathematical object and is not displayed graphically.</summary>
[DefaultMember("GetLineSegmentData")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("C173A08D-012F-11D5-8DEA-0010B541CAA8")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface LineSegment2d
{
  /// <summary>Get the data defining this line segment.</summary>
  /// <param name="StartPoint">
  ///     <summary>Input/output Double that specifies the start point.</summary>
  /// </param>
  /// <param name="EndPoint">
  ///     <summary>Input/output Double that defines the end point.</summary>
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
  [DispId(67127042)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutLineSegmentData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] StartPoint, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] EndPoint);

  /// <summary>Specifies the start point of the line segment.</summary>
  [DispId(67127043)]
  Point2d StartPoint { [DispId(67127043), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67127043), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the end point of the line segment.</summary>
  [DispId(67127044)]
  Point2d EndPoint { [DispId(67127044), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67127044), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets the mid point of the line segment.</summary>
  [DispId(67127045)]
  Point2d MidPoint { [DispId(67127045), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the direction of the line segment.</summary>
  [DispId(67127046)]
  UnitVector2d Direction { [DispId(67127046), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the Curve2dEvaluator for this line segment.</summary>
  [DispId(67127047)]
  Curve2dEvaluator Evaluator { [DispId(67127047), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that returns the distance to the specified point.</summary>
  /// <param name="Point">
  ///     <summary>Point2d object that specifies the point to which the distance is to be returned.</summary>
  /// </param>
  /// <returns />
  [DispId(67127048)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double DistanceTo([MarshalAs(UnmanagedType.Interface), In] Point2d Point);

  /// <summary>Method that returns Point2d objects that represent the points at the intersection of the Line2d/LineSegment2d and the input curve. Returns Nothing if the curves overlap or are parallel.</summary>
  /// <param name="Curve">
  ///     <summary>Input object. This can be a Line2d, LineSegment2d, Arc2d, EllipticalArc2d, Circle2d, EllipseFull2d, or a BSplineCurve2d.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Optional input Double that specifies the linear tolerance to use for intersection computation.  If not specified, the default internal tolerance is used.</summary>
  /// </param>
  /// <returns />
  [DispId(67127049)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectsEnumerator IntersectWithCurve([MarshalAs(UnmanagedType.IDispatch), In] object Curve, [In] double Tolerance = 0.0);

  /// <summary>Creates a copy of this LineSegment2d object.
  /// Creates a copy of this LineSegment2d object. The result is entirely independent and can be edited without affecting the original LineSegment2d object.</summary>
  /// <returns />
  [DispId(67127050)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  LineSegment2d Copy();
}
