// Decompiled with JetBrains decompiler
// Type: Inventor.Arc2d
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The Arc2d object is a mathematical representation of a 2d arc.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("C173A091-012F-11D5-8DEA-0010B541CAA8")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface Arc2d
{
  /// <summary>Get the data defining this arc.</summary>
  /// <param name="Center">
  ///     <summary>Input/output Double that specifies the arc's center.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Output Double that specifies the radius of the arc.</summary>
  /// </param>
  /// <param name="StartAngle">
  ///     <summary>Output Double that specifies the arc's start angle.</summary>
  /// </param>
  /// <param name="SweepAngle">
  ///     <summary>Output Double that specifies the arc's sweep angle.</summary>
  /// </param>
  /// <returns />
  [DispId(67127297)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetArcData(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Center,
    out double Radius,
    out double StartAngle,
    out double SweepAngle);

  /// <summary>Method that sets the data defining this arc.</summary>
  /// <param name="Center">
  ///     <summary>Input/output Double that specifies the arc's center.</summary>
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
  [DispId(67127298)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutArcData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Center, [In] double Radius, [In] double StartAngle, [In] double SweepAngle);

  /// <summary>Specifies the center point for this arc.</summary>
  [DispId(67127299)]
  Point2d Center { [DispId(67127299), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67127299), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the radius for this arc.</summary>
  [DispId(67127300)]
  double Radius { [DispId(67127300), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67127300), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the starting angle for this arc.</summary>
  [DispId(67127301)]
  double StartAngle { [DispId(67127301), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67127301), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the sweep angle from the start angle for this arc.</summary>
  [DispId(67127302)]
  double SweepAngle { [DispId(67127302), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67127302), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that gets the start point of the arc.</summary>
  [DispId(67127303)]
  Point2d StartPoint { [DispId(67127303), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the end point of the arc.</summary>
  [DispId(67127304)]
  Point2d EndPoint { [DispId(67127304), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the Curve2dEvaluator for this arc.</summary>
  [DispId(67127305)]
  Curve2dEvaluator Evaluator { [DispId(67127305), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Creates a copy of this Arc2d object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original Arc2d object.</summary>
  /// <returns />
  [DispId(67127306)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Arc2d Copy();
}
