// Decompiled with JetBrains decompiler
// Type: Inventor.IRxSurfaceEvaluator
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[Guid("5DF8606E-6B16-11D3-B794-0060B0F159EF")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComImport]
public interface IRxSurfaceEvaluator
{
  [DispId(67120642)]
  IRxBox RangeBox { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(67120643)]
  IRxBox2d ParamRangeRect { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetParamAtPoint(
    [In] uint nPoints,
    [In] ref double pPoints,
    [In, Out] ref double pGuessParams,
    [In, Out] ref double pMaxDeviations,
    [In, Out] ref double pParams,
    [In, Out] ref SolutionNatureEnum pSolTypes);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetPointAtParam([In] uint nParams, [In] ref double pParams, out double pPoints);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetNormal([In] uint nParams, [In] ref double pParams, out double pNormals);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetTangents([In] uint nParams, [In] ref double pParams, out double pUTangents, out double pVTangents);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetCurvatures(
    [In] uint nParams,
    [In] ref double pParams,
    [In, Out] ref double pMaxTangents,
    [In, Out] ref double pMaxCurvatures,
    [In, Out] ref double pMinCurvatures);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetDerivatives(
    [In] uint nParams,
    [In] ref double pParams,
    [In, Out] ref double pUPartials,
    [In, Out] ref double pVPartials,
    [In, Out] ref double pUUPartials,
    [In, Out] ref double pUVPartials,
    [In, Out] ref double pVVPartials,
    [In, Out] ref double pUUUPartials,
    [In, Out] ref double pVVVPartials);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  sbyte get_IsParamOnFace([MarshalAs(UnmanagedType.LPArray, SizeConst = 2), In] double[] pParams);

  [DispId(67120651)]
  double Area { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(67120652)]
  uint Continuity { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetParamAnomaly(
    [MarshalAs(UnmanagedType.LPArray, SizeConst = 2), Out] double[] pPeriodicityU,
    [MarshalAs(UnmanagedType.LPArray, SizeConst = 2), Out] double[] pPeriodicityV,
    out uint pnEndSingularityU,
    [MarshalAs(UnmanagedType.LPArray, SizeConst = 2), Out] double[] pSingularityU,
    out uint pnEndSingularityV,
    [MarshalAs(UnmanagedType.LPArray, SizeConst = 2), Out] double[] pSingularityV,
    [MarshalAs(UnmanagedType.LPArray, SizeConst = 2), Out] sbyte[] pUnboundedParam);

  [DispId(67120654)]
  sbyte IsExtrudedShape { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(67120655)]
  sbyte IsRevolvedShape { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
