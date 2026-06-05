// Decompiled with JetBrains decompiler
// Type: Inventor.Curve2dEvaluator
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The Curve2dEvaluator object. See the article in the overviews section.</summary>
[Guid("5DF860B1-6B16-11D3-B794-0060B0F159EF")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface Curve2dEvaluator
{
  /// <summary>Property that returns a Box2D object which contains the lower-left and upper-right corners of a rectangle that is guaranteed to enclose this object.</summary>
  [DispId(67116978)]
  Box2d RangeBox { [DispId(67116978), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the end points of the curve if the curve is bounded.</summary>
  /// <param name="StartPoint">
  ///     <summary>Input/output Double that specifies the start point.</summary>
  /// </param>
  /// <param name="EndPoint">
  ///     <summary>Input/output Double that specifies the end point.</summary>
  /// </param>
  /// <returns />
  [DispId(67116979)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetEndPoints([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] StartPoint, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] EndPoint);

  /// <summary>Gets the valid parameter range of the curve if the curve is bounded.</summary>
  /// <param name="MinParam">
  ///     <summary>Output Double that returns the minimum valid parameter value.</summary>
  /// </param>
  /// <param name="MaxParam">
  ///     <summary>Output Double that returns the maximum valid parameter value.</summary>
  /// </param>
  /// <returns />
  [DispId(67116980)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetParamExtents(out double MinParam, out double MaxParam);

  /// <summary>Calculates the parameter value on the curve that is equal to the specified point. The point must lie on the curve.</summary>
  /// <param name="Points">
  ///     <summary>Input/output double that specifies the points.</summary>
  /// </param>
  /// <param name="GuessParams">
  ///     <summary>Input array of parameter values that are an initial guess to optimize the calculation.</summary>
  /// </param>
  /// <param name="MaxDeviations">
  ///     <summary>Output array of Doubles that returns the maximum deviation achieved from the input points.</summary>
  /// </param>
  /// <param name="Params">
  ///     <summary>Input/output array of Doubles that specifies the parameters.</summary>
  /// </param>
  /// <param name="SolTypes">
  ///     <summary>Output that returns the nature of the solution found.</summary>
  /// </param>
  /// <returns />
  [DispId(67116981)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetParamAtPoint(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Points,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] GuessParams,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] MaxDeviations,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Params,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4), In, Out] ref SolutionNatureEnum[] SolTypes);

  /// <summary>Calculates the coordinate points at the given parameter values on the curve.</summary>
  /// <param name="Params">
  ///     <summary>Input/output array of Doubles that specifies the parameters.</summary>
  /// </param>
  /// <param name="Points">
  ///     <summary>Input/output double that specifies the points.</summary>
  /// </param>
  /// <returns />
  [DispId(67116982)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetPointAtParam([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Params, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Points);

  /// <summary>Calculates the tangency directions at the given parameter values on the curve.</summary>
  /// <param name="Params">
  ///     <summary>Input/output array of Doubles that specifies the parameters.</summary>
  /// </param>
  /// <param name="Tangents">
  ///     <summary>Output Double array that returns the tangent vectors at the specified parameter values.</summary>
  /// </param>
  /// <returns />
  [DispId(67116983)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetTangent([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Params, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Tangents);

  /// <summary>Calculates the curvature direction and magnitude of the curve at the given parameter values.</summary>
  /// <param name="Params">
  ///     <summary>Input/output array of Doubles that specifies the parameters.</summary>
  /// </param>
  /// <param name="Directions">
  ///     <summary>Input/output Double that specifies the directions of the curvatures.</summary>
  /// </param>
  /// <param name="Curvatures">
  ///     <summary>Input/output Double that specifies the curvature.</summary>
  /// </param>
  /// <returns />
  [DispId(67116984)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetCurvature([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Params, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Directions, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Curvatures);

  /// <summary>Calculates the first order derivatives at the given parameter values on the curve.</summary>
  /// <param name="Params">
  ///     <summary>Input/output array of Doubles that specifies the parameters.</summary>
  /// </param>
  /// <param name="FirstDerivs">
  ///     <summary>Input/output Double array of the resulting first derivatives.</summary>
  /// </param>
  /// <returns />
  [DispId(67116985)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetFirstDerivatives([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Params, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] FirstDerivs);

  /// <summary>Calculates the second order derivatives at the given parameter values on the curve.</summary>
  /// <param name="Params">
  ///     <summary>Input/output array of Doubles that specifies the parameters.</summary>
  /// </param>
  /// <param name="SecondDerivs">
  ///     <summary>Input/output Double array of the resulting second derivatives.</summary>
  /// </param>
  /// <returns />
  [DispId(67116986)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetSecondDerivatives([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Params, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] SecondDerivs);

  /// <summary>Calculates the third order derivatives at the given parameter values on the curve.</summary>
  /// <param name="Params">
  ///     <summary>Input/output array of Doubles that specifies the parameters.</summary>
  /// </param>
  /// <param name="ThirdDerivs">
  ///     <summary>Output Double array of the resulting third derivatives.</summary>
  /// </param>
  /// <returns />
  [DispId(67116987)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetThirdDerivatives([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Params, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] ThirdDerivs);

  /// <summary>Calculates the parameter value at the point measured from the specified starting parameter along the curve.</summary>
  /// <param name="FromParam">
  ///     <summary>Input Double that specifies the parameter value to measure the length from.</summary>
  /// </param>
  /// <param name="Length">
  ///     <summary>Input Double that specifies the distance measured along the curve.</summary>
  /// </param>
  /// <param name="Param">
  ///     <summary>Output Double that returns the parameter value at the specified Length from FromParam.</summary>
  /// </param>
  /// <returns />
  [DispId(67116988)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetParamAtLength([In] double FromParam, [In] double Length, out double Param);

  /// <summary>Calculate the length of the curve as measured between the specified parameter values.</summary>
  /// <param name="FromParam">
  ///     <summary>Input Double that specifies the parameter value to measure the length from.</summary>
  /// </param>
  /// <param name="ToParam">
  ///     <summary>Input Double that specifies the parameter value to measure the length to.</summary>
  /// </param>
  /// <param name="Length">
  ///     <summary>Output Double that returns the distance measured along the curve.</summary>
  /// </param>
  /// <returns />
  [DispId(67116989)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetLengthAtParam([In] double FromParam, [In] double ToParam, out double Length);

  /// <summary>Gets the level of continuity of the curve. The continuity is the largest order of continuity maintained for the entire curve.</summary>
  [DispId(67116990)]
  int Continuity { [DispId(67116990), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets general information about the parameterization of the curve, such as whether or not it is periodic, singular, or unbounded in the parameter domain.</summary>
  /// <param name="Periodicity">
  ///     <summary>Output two element Double array that returns whether the curve is periodic. If the curve is periodic, the first array element is the period of the curve and the second element is the starting parameter of the principle period. If the curve is not periodic, the first element is zero, and the second element is unused.</summary>
  /// </param>
  /// <param name="IsSingular">
  ///     <summary>Output Boolean that returns whether the curve is degenerate to a singularity.</summary>
  /// </param>
  /// <param name="UnboundedParam">
  ///     <summary>Output Boolean that returns whether the curve has an unbounded parameter range.</summary>
  /// </param>
  /// <returns />
  [DispId(67116991)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetParamAnomaly([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Periodicity, out bool IsSingular, out bool UnboundedParam);

  /// <summary>Calculates a set of connected line segments that approximate the curve within the specified tolerance.</summary>
  /// <param name="FromParam">
  ///                 <summary>Input Double that specifies the starting parameter value to begin calculating the strokes. By specifying the from and to parameter values you can calculate strokes over a portion of a curve.
  /// If you want to calculate strokes over the entire curve you can call GetParamExtents to get the min and max param values for the entire curve. Remember that some curves are infinite and cannot return min and max param values. </summary>
  ///             </param>
  /// <param name="ToParam">
  ///                 <summary>Input Double that specifies the ending parameter value to end calculating the strokes. By specifying the from and to parameter values you can calculate strokes over a portion of a curve.
  /// If you want to calculate strokes over the entire curve you can call GetParamExtents to get the min and max param values for the entire curve. Remember that some curves are infinite and cannot return min and max param values. </summary>
  ///             </param>
  /// <param name="Tolerance">
  ///     <summary>Input Double that specifies the tolerance of the resulting strokes.  This is the maximum distance that the stroked lines can be from the actual curve (chord height tolerance).  The distance is specified in centimeters.</summary>
  /// </param>
  /// <param name="VertexCount">
  ///     <summary>Output Long indicating the number of points in the output connected line segments.</summary>
  /// </param>
  /// <param name="VertexCoordinates">
  ///     <summary>Output array of Double values that are the coordinates of the connected line segments.  The coordinate values are in 2d space (either the parametric space of the EdgeUse object or sketch space) and are in centimeters.</summary>
  /// </param>
  /// <returns />
  [DispId(67116992)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetStrokes(
    [In] double FromParam,
    [In] double ToParam,
    [In] double Tolerance,
    out int VertexCount,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] VertexCoordinates);
}
