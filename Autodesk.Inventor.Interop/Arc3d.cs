// Decompiled with JetBrains decompiler
// Type: Inventor.Arc3d
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The Arc3d object is a mathematical representation of a 3d arc.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("744FFECE-189A-4ACC-8BCF-8F959D5E4EAE")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface Arc3d
{
  /// <summary>Get the data defining this arc.</summary>
  /// <param name="Center">
  ///     <summary>Input/output Double that specifies the arc's center.</summary>
  /// </param>
  /// <param name="AxisVector">
  ///     <summary>Input/output Double that specifies axis vector.</summary>
  /// </param>
  /// <param name="RefVector">
  ///     <summary>Input/output Double that specifies the reference vector.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Output Double that specifies the radius of the arc.</summary>
  /// </param>
  /// <param name="StartAngle">
  ///     <summary>Input Double that specifies the elliptical arc's start angle.</summary>
  /// </param>
  /// <param name="SweepAngle">
  ///     <summary>Output Double that specifies the arc's sweep angle.</summary>
  /// </param>
  /// <returns />
  [DispId(67130113)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetArcData(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Center,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] AxisVector,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] RefVector,
    out double Radius,
    out double StartAngle,
    out double SweepAngle);

  /// <summary>Method that sets the data defining this arc.</summary>
  /// <param name="Center">
  ///     <summary>Input/output Double that specifies the arc's center.</summary>
  /// </param>
  /// <param name="AxisVector">
  ///     <summary>Input/output Double that specifies axis vector.</summary>
  /// </param>
  /// <param name="RefVector">
  ///     <summary>Input/output Double that specifies the reference vector.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Input Double that specifies the radius of the arc.</summary>
  /// </param>
  /// <param name="StartAngle">
  ///     <summary>Input Double that specifies the arc's start angle.</summary>
  /// </param>
  /// <param name="SweepAngle">
  ///     <summary>Input Double that specifies the arc's sweep angle.</summary>
  /// </param>
  /// <returns />
  [DispId(67130114)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutArcData(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Center,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] AxisVector,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] RefVector,
    [In] double Radius,
    [In] double StartAngle,
    [In] double SweepAngle);

  /// <summary>Specifies the center point for this arc.</summary>
  [DispId(67130115)]
  Point Center { [DispId(67130115), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67130115), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the normal for this arc.</summary>
  [DispId(67130116)]
  UnitVector Normal { [DispId(67130116), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67130116), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the reference vector for this arc.</summary>
  [DispId(67130117)]
  UnitVector ReferenceVector { [DispId(67130117), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67130117), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the radius for this arc.</summary>
  [DispId(67130118)]
  double Radius { [DispId(67130118), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67130118), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the starting angle for this arc.</summary>
  [DispId(67130119)]
  double StartAngle { [DispId(67130119), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67130119), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the sweep angle from the start angle for this arc.</summary>
  [DispId(67130120)]
  double SweepAngle { [DispId(67130120), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67130120), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that gets the start point of the arc.</summary>
  [DispId(67130121)]
  Point StartPoint { [DispId(67130121), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the end point of the arc.</summary>
  [DispId(67130122)]
  Point EndPoint { [DispId(67130122), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that gets the CurveEvaluator for this arc.</summary>
  [DispId(67130123)]
  CurveEvaluator Evaluator { [DispId(67130123), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Creates a copy of this Arc3d object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original Arc3d object.</summary>
  /// <returns />
  [DispId(67130124)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Arc3d Copy();
}
