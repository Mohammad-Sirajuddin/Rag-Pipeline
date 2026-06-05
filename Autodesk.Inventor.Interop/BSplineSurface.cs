// Decompiled with JetBrains decompiler
// Type: Inventor.BSplineSurface
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The BSplineSurface object represent a surface curved according to BSpline poles, order, weights, and knots.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("5DF860A6-6B16-11D3-B794-0060B0F159EF")]
[ComImport]
public interface BSplineSurface
{
  /// <summary>Gets general information about the definition of the spline, including its order, number of poles and knots, and its rational, periodic, closed, and planar states.</summary>
  /// <param name="Order">
  ///     <summary>Input Long array of two elements that specifies the order of the spline in U and V respectively.</summary>
  /// </param>
  /// <param name="NumPoles">
  ///     <summary>Input/output Long that specifies the number of poles.</summary>
  /// </param>
  /// <param name="NumKnots">
  ///     <summary>Input/output array of Longs that specifies the number of knots.</summary>
  /// </param>
  /// <param name="IsRational">
  ///     <summary>Output Boolean that specifies whether the B-Spline is rational.</summary>
  /// </param>
  /// <param name="IsPeriodic">
  ///     <summary>Input/Output Boolean that specifies whether the B-Spline is periodic.</summary>
  /// </param>
  /// <param name="IsClosed">
  ///     <summary>Input/Output Boolean that specifies whether the curve is closed.</summary>
  /// </param>
  /// <param name="IsPlanar">
  ///     <summary>Output Boolean that specifies whether the B-Spline is planar.</summary>
  /// </param>
  /// <param name="PlaneVector">
  ///     <summary>Output Double that specifies the B-Spline's plane vector.</summary>
  /// </param>
  /// <returns />
  [DispId(67124273)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetBSplineInfo(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4), In, Out] ref int[] Order,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4), In, Out] ref int[] NumPoles,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4), In, Out] ref int[] NumKnots,
    out bool IsRational,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BOOL), In, Out] ref bool[] IsPeriodic,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BOOL), In, Out] ref bool[] IsClosed,
    out bool IsPlanar,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] PlaneVector);

  /// <summary>Get the data defining this B-spline.</summary>
  /// <param name="Poles">
  ///     <summary>Input/output Double that specifies the poles of the B-Spline.</summary>
  /// </param>
  /// <param name="KnotsU">
  ///     <summary>Input/output Double that specifies the knots of the B-Spline in U.</summary>
  /// </param>
  /// <param name="KnotsV">
  ///     <summary>Input/output Double that specifies the knots of the B-Spline in V.</summary>
  /// </param>
  /// <param name="Weights">
  ///     <summary>Input/output Double that specifies the B-spline's weights.</summary>
  /// </param>
  /// <returns />
  [DispId(67124274)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetBSplineData(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Poles,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] KnotsU,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] KnotsV,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Weights);

  /// <summary>Sets the definition data of the spline surface.</summary>
  /// <param name="Order">
  ///     <summary>Input Long array of two elements that specifies the order of the spline in U and V respectively.</summary>
  /// </param>
  /// <param name="Poles">
  ///     <summary>Input/output Double that specifies the poles of the B-Spline.</summary>
  /// </param>
  /// <param name="KnotsU">
  ///     <summary>Input/output Double that specifies the knots of the B-Spline in U.</summary>
  /// </param>
  /// <param name="KnotsV">
  ///     <summary>Input/output Double that specifies the knots of the B-Spline in V.</summary>
  /// </param>
  /// <param name="Weights">
  ///     <summary>Input/output Double that specifies the B-spline's weights.</summary>
  /// </param>
  /// <param name="IsPeriodic">
  ///     <summary>Input/Output Boolean that specifies whether the B-Spline is periodic.</summary>
  /// </param>
  /// <returns />
  [DispId(67124275)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutBSplineInfoAndData(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4), In, Out] ref int[] Order,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Poles,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] KnotsU,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] KnotsV,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Weights,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BOOL), In, Out] ref bool[] IsPeriodic);

  [DispId(67124276)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point get_PoleAtIndex([In] int IndexU, [In] int IndexV);

  [DispId(67124276)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void set_PoleAtIndex([In] int IndexU, [In] int IndexV, [MarshalAs(UnmanagedType.Interface), In] Point _param3);

  /// <summary>Gets the surface evaluator for this surface.</summary>
  [DispId(67124277)]
  SurfaceEvaluator Evaluator { [DispId(67124277), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Creates a copy of this BSplineSurface object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original BSplineSurface object.</summary>
  /// <returns />
  [DispId(67124278)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BSplineSurface Copy();
}
