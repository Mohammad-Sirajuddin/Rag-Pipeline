// Decompiled with JetBrains decompiler
// Type: Inventor.IRxBSplineSurface
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[Guid("5DF8609C-6B16-11D3-B794-0060B0F159EF")]
[ComImport]
public interface IRxBSplineSurface
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetBSplineInfo(
    [MarshalAs(UnmanagedType.LPArray, SizeConst = 2), Out] uint[] pnOrder,
    [MarshalAs(UnmanagedType.LPArray, SizeConst = 2), Out] uint[] pnNumPoles,
    [MarshalAs(UnmanagedType.LPArray, SizeConst = 2), Out] uint[] pnNumKnots,
    out sbyte pbIsRational,
    [MarshalAs(UnmanagedType.LPArray, SizeConst = 2), Out] sbyte[] pbIsPeriodic,
    [MarshalAs(UnmanagedType.LPArray, SizeConst = 2), Out] sbyte[] pbIsClosed,
    out sbyte pbIsPlanar,
    [MarshalAs(UnmanagedType.LPArray, SizeConst = 3), Out] double[] pPlaneVector);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetBSplineData(
    [In] uint nPoles,
    [In] uint nKnotsU,
    [In] uint nKnotsV,
    [In] uint nWeights,
    out double pPoles,
    out double pKnotsU,
    out double pKnotsV,
    [In, Out] ref double pWeights);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutBSplineInfoAndData(
    [MarshalAs(UnmanagedType.LPArray, SizeConst = 2), In] uint[] pnOrder,
    [In] uint nNumPolesUXV,
    [In] uint nKnotsU,
    [In] uint nKnotsV,
    [In] uint nWeights,
    [MarshalAs(UnmanagedType.LPArray, SizeConst = 2), In] sbyte[] pbIsPeriodic,
    [In] ref double pPoles,
    [In] ref double pKnotsU,
    [In] ref double pKnotsV,
    [In, Out] ref double pWeights);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  IRxPoint get_PoleAtIndex([In] uint nIndexU, [In] uint nIndexV);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void set_PoleAtIndex([In] uint nIndexU, [In] uint nIndexV, [MarshalAs(UnmanagedType.Interface), In] IRxPoint ppPoint);

  [DispId(67124229)]
  IRxSurfaceEvaluator Evaluator { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
