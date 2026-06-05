// Decompiled with JetBrains decompiler
// Type: Inventor.EllipticalCylinder
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The EllipticalCylinder object. The object created is a transient mathematical object and is not displayed graphically.</summary>
[Guid("FA34A401-F063-11D3-B7A2-0060B0F159EF")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface EllipticalCylinder
{
  /// <summary>Get the data defining this elliptical cylinder.</summary>
  /// <param name="BasePoint">
  ///     <summary>Input/output Double that specifies base point.</summary>
  /// </param>
  /// <param name="AxisVector">
  ///     <summary>Input/output Double that specifies axis vector.</summary>
  /// </param>
  /// <param name="MajorAxis">
  ///     <summary>Input/output Double that specifies major axis.</summary>
  /// </param>
  /// <param name="MinorMajorRatio">
  ///     <summary>Output Double that specifies the ratio of the minor and major axes of the elliptical cylinder.</summary>
  /// </param>
  /// <returns />
  [DispId(67126145)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetEllipticalCylinderData(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] BasePoint,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] AxisVector,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] MajorAxis,
    out double MinorMajorRatio);

  /// <summary>Method that sets the data defining this elliptical cylinder.</summary>
  /// <param name="BasePoint">
  ///     <summary>Input/output Double that specifies base point.</summary>
  /// </param>
  /// <param name="AxisVector">
  ///     <summary>Input/output Double that specifies axis vector.</summary>
  /// </param>
  /// <param name="MajorAxis">
  ///     <summary>Input/output Double that specifies major axis.</summary>
  /// </param>
  /// <param name="MinorMajorRatio">
  ///     <summary>Input Double that specifies the ratio of the minor and major axes of the elliptical cylinder.</summary>
  /// </param>
  /// <returns />
  [DispId(67126146)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutEllipticalCylinderData(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] BasePoint,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] AxisVector,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] MajorAxis,
    [In] double MinorMajorRatio);

  /// <summary>Specifies the base of the elliptical cylinder.</summary>
  [DispId(67126147)]
  Point BasePoint { [DispId(67126147), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67126147), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the direction of the axis of the elliptical cylinder.</summary>
  [DispId(67126148)]
  UnitVector AxisVector { [DispId(67126148), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67126148), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the direction of the major axis of the elliptical cylinder.</summary>
  [DispId(67126149)]
  Vector MajorAxisVector { [DispId(67126149), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67126149), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the ratio of the minor and major axes of the elliptical cylinder.</summary>
  [DispId(67126150)]
  double MinorMajorRatio { [DispId(67126150), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67126150), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the surface evaluator for this elliptical cylinder.</summary>
  [DispId(67126151)]
  SurfaceEvaluator Evaluator { [DispId(67126151), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Creates a copy of this EllipticalCylinder object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original EllipticalCylinder object.</summary>
  /// <returns />
  [DispId(67126152)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  EllipticalCylinder Copy();
}
