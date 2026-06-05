// Decompiled with JetBrains decompiler
// Type: Inventor.EllipticalArc2d
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The EllipticalArc2d object. The object created is a transient mathematical object and is not displayed graphically.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("C173A095-012F-11D5-8DEA-0010B541CAA8")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface EllipticalArc2d
{
  /// <summary>Get the data defining this elliptical arc.</summary>
  /// <param name="Center">
  ///     <summary>Input/output Double that specifies the elliptical arc's center.</summary>
  /// </param>
  /// <param name="MajorAxis">
  ///     <summary>Input/output Double that specifies major axis.</summary>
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
  [DispId(67127553)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetEllipticalArcData(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Center,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] MajorAxis,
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
  [DispId(67127554)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutEllipticalArcData(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Center,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] MajorAxis,
    [In] double MajorRadius,
    [In] double MinorRadius,
    [In] double StartAngle,
    [In] double SweepAngle);

  /// <summary>Specifies the center point for the arc.</summary>
  [DispId(67127555)]
  Point2d Center { [DispId(67127555), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67127555), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the major axis for the ellipse.</summary>
  [DispId(67127556)]
  UnitVector2d MajorAxis { [DispId(67127556), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67127556), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the major radius for the ellipse.</summary>
  [DispId(67127557)]
  double MajorRadius { [DispId(67127557), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67127557), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the minor radius for the ellipse.</summary>
  [DispId(67127558)]
  double MinorRadius { [DispId(67127558), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67127558), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the start angle for the arc.</summary>
  [DispId(67127559)]
  double StartAngle { [DispId(67127559), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67127559), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the sweep angle from the start angle for the arc.</summary>
  [DispId(67127560)]
  double SweepAngle { [DispId(67127560), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67127560), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the start point for the arc.</summary>
  [DispId(67127561)]
  Point2d StartPoint { [DispId(67127561), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the end point for the arc.</summary>
  [DispId(67127562)]
  Point2d EndPoint { [DispId(67127562), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the Curve2DEvaluator for the arc.</summary>
  [DispId(67127563)]
  Curve2dEvaluator Evaluator { [DispId(67127563), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Creates a copy of this EllipticalArc2d object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original EllipticalArc2d object.</summary>
  /// <returns />
  [DispId(67127564)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  EllipticalArc2d Copy();
}
