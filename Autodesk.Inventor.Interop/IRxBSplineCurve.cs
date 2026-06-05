// Decompiled with JetBrains decompiler
// Type: Inventor.IRxBSplineCurve
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[Guid("5DF86032-6B16-11D3-B794-0060B0F159EF")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComImport]
public interface IRxBSplineCurve
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetBSplineInfo(
    out uint pnOrder,
    out uint pnNumPoles,
    out uint pnNumKnots,
    out sbyte pbIsRational,
    out sbyte pbIsPeriodic,
    out sbyte pbIsClosed,
    out sbyte pbIsPlanar,
    [MarshalAs(UnmanagedType.LPArray, SizeConst = 3), Out] double[] pPlaneVector);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetBSplineData(
    [In] uint nPoles,
    [In] uint nKnots,
    [In] uint nWeights,
    out double pPoles,
    out double pKnots,
    [In, Out] ref double pWeights);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutBSplineInfoAndData(
    [In] uint nOrder,
    [In] uint nPoles,
    [In] uint nKnots,
    [In] uint nWeights,
    [In] sbyte bIsPeriodic,
    [In] ref double pPoles,
    [In] ref double pKnots,
    [In, Out] ref double pWeights);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  IRxPoint get_PoleAtIndex([In] uint nIndex);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void set_PoleAtIndex([In] uint nIndex, [MarshalAs(UnmanagedType.Interface), In] IRxPoint ppPoint);

  [DispId(67124485)]
  IRxCurveEvaluator Evaluator { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
