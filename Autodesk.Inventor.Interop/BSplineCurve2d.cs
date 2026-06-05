// Decompiled with JetBrains decompiler
// Type: Inventor.BSplineCurve2d
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The BSplineCurve2d object. For more information, see the Transient Geometry overview.</summary>
[Guid("49CB4BBA-872A-11D3-8524-0060B0F0B5B7")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface BSplineCurve2d
{
  /// <summary>Gets general information about the definition of the spline, including its order, number of poles and knots, and its rational, periodic, closed, and planar states.</summary>
  /// <param name="Order">
  ///     <summary>Output Long that specifies the order of the spline.</summary>
  /// </param>
  /// <param name="NumPoles">
  ///     <summary>Output Long that specifies the number of poles.</summary>
  /// </param>
  /// <param name="NumKnots">
  ///     <summary>Output Long that specifies the number of knots.</summary>
  /// </param>
  /// <param name="IsRational">
  ///     <summary>Output Boolean that specifies whether the B-Spline is rational.</summary>
  /// </param>
  /// <param name="IsPeriodic">
  ///     <summary>Output Boolean that specifies whether the B-Spline is periodic.</summary>
  /// </param>
  /// <param name="IsClosed">
  ///     <summary>Output Boolean that specifies whether the curve is closed.</summary>
  /// </param>
  /// <returns />
  [DispId(67124657)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetBSplineInfo(
    out int Order,
    out int NumPoles,
    out int NumKnots,
    out bool IsRational,
    out bool IsPeriodic,
    out bool IsClosed);

  /// <summary>Get the data defining this B-spline.</summary>
  /// <param name="Poles">
  ///     <summary>Input/output Double that specifies the poles of the B-Spline.</summary>
  /// </param>
  /// <param name="Knots">
  ///     <summary>Input/output Double that specifies the knots of the B-Spline.</summary>
  /// </param>
  /// <param name="Weights">
  ///     <summary>Input/output Double that specifies the B-spline's weights.</summary>
  /// </param>
  /// <returns />
  [DispId(67124658)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetBSplineData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Poles, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Knots, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Weights);

  /// <summary>Sets the definition data of the spline.</summary>
  /// <param name="Order">
  ///     <summary>Input Long array of two elements that specifies the order of the spline in U and V respectively.</summary>
  /// </param>
  /// <param name="Poles">
  ///     <summary>Input/output Double that specifies the poles of the B-Spline.</summary>
  /// </param>
  /// <param name="Knots">
  ///     <summary>Input/output Double that specifies the knots of the B-Spline.</summary>
  /// </param>
  /// <param name="Weights">
  ///     <summary>Input/output Double that specifies the B-spline's weights.</summary>
  /// </param>
  /// <param name="IsPeriodic">
  ///     <summary>Input Boolean that specifies whether the B-Spline is periodic.</summary>
  /// </param>
  /// <returns />
  [DispId(67124659)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutBSplineInfoAndData(
    [In] int Order,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Poles,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Knots,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Weights,
    [In] bool IsPeriodic);

  [DispId(67124660)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point2d get_PoleAtIndex([In] int Index);

  [DispId(67124660)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void set_PoleAtIndex([In] int Index, [MarshalAs(UnmanagedType.Interface), In] Point2d _param2);

  /// <summary>Gets the Curve2dEvaluator for this curve.</summary>
  [DispId(67124661)]
  Curve2dEvaluator Evaluator { [DispId(67124661), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Creates a copy of this BSplineCurve2d object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original BSplineCurve2d object.</summary>
  /// <returns />
  [DispId(67124662)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BSplineCurve2d Copy();

  /// <summary>Creates a new curve by extracting a portion of an existing curve.</summary>
  /// <param name="StartParam">
  ///     <summary>Input Double that specifies the starting parameter of where the new curve is extracted.</summary>
  /// </param>
  /// <param name="EndParam">
  ///     <summary>Input Double that specifies the ending parameter of where the new curve is extracted.</summary>
  /// </param>
  /// <returns />
  [DispId(67124663)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BSplineCurve2d ExtractPartial([In] double StartParam, [In] double EndParam);

  /// <summary>Creates two new curves that are the result of splitting this curve at the specified point. The original curve is left unchanged.</summary>
  /// <param name="SplitParam">
  ///     <summary>Input Double that specifies the parameter where the curve is to be split.</summary>
  /// </param>
  /// <param name="CurveOne">
  ///     <summary>Output BSplineCurve2d that is the portion of the curve from the start of the curve to the split parameter location.</summary>
  /// </param>
  /// <param name="CurveTwo">
  ///     <summary>Output BSplineCurve2d that is the portion of the curve from the split parameter location to the end of the curve.</summary>
  /// </param>
  /// <returns />
  [DispId(67124664)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Split([In] double SplitParam, [MarshalAs(UnmanagedType.Interface)] out BSplineCurve2d CurveOne, [MarshalAs(UnmanagedType.Interface)] out BSplineCurve2d CurveTwo);
}
