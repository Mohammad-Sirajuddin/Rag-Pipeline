// Decompiled with JetBrains decompiler
// Type: Inventor.EllipticalArc
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The EllipticalArc object. The object created is a transient mathematical object and is not displayed graphically</summary>
[Guid("C1066E40-4E2F-45C2-A5AB-E2B4D1B84A1E")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface EllipticalArc
{
  /// <summary>Get the data defining this elliptical arc.</summary>
  /// <param name="Center">
  ///     <summary>Input/output Double that specifies the elliptical arc's center.</summary>
  /// </param>
  /// <param name="MajorAxis">
  ///     <summary>Input/output Double that specifies major axis.</summary>
  /// </param>
  /// <param name="MinorAxis">
  ///     <summary>Input/output Double that specifies minor axis.</summary>
  /// </param>
  /// <param name="MajorRadius">
  ///     <summary>Output Double that specifies major radius.</summary>
  /// </param>
  /// <param name="MinorRadius">
  ///     <summary>Output Double that specifies the minor radius.</summary>
  /// </param>
  /// <param name="StartAngle">
  ///     <summary>Output Double that specifies the elliptical arc's start angle. This angle is an elliptical angle, not a circular angle, unlike the user interface which uses circular angles in all cases. To convert from an elliptical angle to a circular angle CircAngle = atn( tan(EllipAngle) * MinorRadius / MajorRadius ) To convert from a circular angle to an elliptical angle EllipAngle = atn( tan(CircAngle) * MajorRadius / MinorRadius )</summary>
  /// </param>
  /// <param name="SweepAngle">
  ///     <summary>Output Double that specifies the elliptical arc's sweep angle. This angle is an elliptical angle, not a circular angle, unlike the user interface which uses circular angles in all cases. To convert from an elliptical angle to a circular angle CircAngle = atn( tan(EllipAngle) * MinorRadius / MajorRadius ) To convert from a circular angle to an elliptical angle EllipAngle = atn( tan(CircAngle) * MajorRadius / MinorRadius )</summary>
  /// </param>
  /// <returns />
  [DispId(67130369)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetEllipticalArcData(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Center,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] MajorAxis,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] MinorAxis,
    out double MajorRadius,
    out double MinorRadius,
    out double StartAngle,
    out double SweepAngle);

  /// <summary>Method that sets the data defining this elliptical arc.</summary>
  /// <param name="Center">
  ///     <summary>Input/output Double that specifies the elliptical arc's center.</summary>
  /// </param>
  /// <param name="MajorAxis">
  ///     <summary>Input/output Double that specifies major axis.</summary>
  /// </param>
  /// <param name="MinorAxis">
  ///     <summary>Input/output Double that specifies minor axis.</summary>
  /// </param>
  /// <param name="MajorRadius">
  ///     <summary>Input Double that specifies major radius.</summary>
  /// </param>
  /// <param name="MinorRadius">
  ///     <summary>Input Double that specifies the minor radius.</summary>
  /// </param>
  /// <param name="StartAngle">
  ///     <summary>Input Double that specifies the elliptical arc's start angle. This angle is an elliptical angle, not a circular angle, unlike the user interface which uses circular angles in all cases. To convert from an elliptical angle to a circular angle CircAngle = atn( tan(EllipAngle) * MinorRadius / MajorRadius ) To convert from a circular angle to an elliptical angle EllipAngle = atn( tan(CircAngle) * MajorRadius / MinorRadius )</summary>
  /// </param>
  /// <param name="SweepAngle">
  ///     <summary>Input Double that specifies the elliptical arc's sweep angle. This angle is an elliptical angle, not a circular angle, unlike the user interface which uses circular angles in all cases. To convert from an elliptical angle to a circular angle CircAngle = atn( tan(EllipAngle) * MinorRadius / MajorRadius ) To convert from a circular angle to an elliptical angle EllipAngle = atn( tan(CircAngle) * MajorRadius / MinorRadius )</summary>
  /// </param>
  /// <returns />
  [DispId(67130370)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutEllipticalArcData(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Center,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] MajorAxis,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] MinorAxis,
    [In] double MajorRadius,
    [In] double MinorRadius,
    [In] double StartAngle,
    [In] double SweepAngle);

  /// <summary>Specifies the center point for the arc.</summary>
  [DispId(67130371)]
  Point Center { [DispId(67130371), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67130371), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the major axis for the ellipse.</summary>
  [DispId(67130372)]
  UnitVector MajorAxis { [DispId(67130372), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67130372), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the minor axis for the ellipse.</summary>
  [DispId(67130373)]
  UnitVector MinorAxis { [DispId(67130373), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67130373), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the major radius for the ellipse.</summary>
  [DispId(67130374)]
  double MajorRadius { [DispId(67130374), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67130374), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the minor radius for the ellipse.</summary>
  [DispId(67130375)]
  double MinorRadius { [DispId(67130375), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67130375), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the start angle for the arc.</summary>
  [DispId(67130376)]
  double StartAngle { [DispId(67130376), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67130376), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the sweep angle from the start angle for the arc.</summary>
  [DispId(67130377)]
  double SweepAngle { [DispId(67130377), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67130377), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the start point for the arc.</summary>
  [DispId(67130378)]
  Point StartPoint { [DispId(67130378), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the end point for the arc.</summary>
  [DispId(67130379)]
  Point EndPoint { [DispId(67130379), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the CurveEvaluator for the arc.</summary>
  [DispId(67130380)]
  CurveEvaluator Evaluator { [DispId(67130380), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Creates a copy of this EllipticalArc object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original EllipticalArc object.</summary>
  /// <returns />
  [DispId(67130381)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  EllipticalArc Copy();
}
