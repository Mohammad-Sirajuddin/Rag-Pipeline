// Decompiled with JetBrains decompiler
// Type: Inventor.EllipticalCone
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The EllipticalCone object. The object created is a transient mathematical object and is not displayed graphically.</summary>
[Guid("FA34A402-F063-11D3-B7A2-0060B0F159EF")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface EllipticalCone
{
  /// <summary>Get the data defining this elliptical cone.</summary>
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
  ///     <summary>Output Double that specifies the ratio of the minor and major axes of the elliptical cone.</summary>
  /// </param>
  /// <param name="HalfAngle">
  ///     <summary>Output Double that specifies the half-angle value for the elliptical cone.</summary>
  /// </param>
  /// <param name="IsExpanding">
  ///     <summary>Output Boolean that specifies whether the radius of the cone is expanding or not, in the direction of the axis vector.</summary>
  /// </param>
  /// <returns />
  [DispId(67126145)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetEllipticalConeData(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] BasePoint,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] AxisVector,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] MajorAxis,
    out double MinorMajorRatio,
    out double HalfAngle,
    out bool IsExpanding);

  /// <summary>Method that sets the data defining this elliptical cone.</summary>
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
  ///     <summary>Input Double that specifies the ratio of the minor and major axes of the elliptical cone.</summary>
  /// </param>
  /// <param name="HalfAngle">
  ///     <summary>Input Double that specifies the half-angle value for the elliptical cone.</summary>
  /// </param>
  /// <param name="IsExpanding">
  ///     <summary>Input Boolean that specifies whether the radius of the cone is expanding or not, in the direction of the axis vector.</summary>
  /// </param>
  /// <returns />
  [DispId(67126146)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutEllipticalConeData(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] BasePoint,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] AxisVector,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] MajorAxis,
    [In] double MinorMajorRatio,
    [In] double HalfAngle,
    [In] bool IsExpanding);

  /// <summary>Specifies the base of the elliptical cone.</summary>
  [DispId(67126147)]
  Point BasePoint { [DispId(67126147), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67126147), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the direction of the axis of the elliptical cone.</summary>
  [DispId(67126148)]
  UnitVector AxisVector { [DispId(67126148), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67126148), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the direction of the major axis of the elliptical cone.</summary>
  [DispId(67126149)]
  Vector MajorAxisVector { [DispId(67126149), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67126149), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the ratio of the minor and major axes of the elliptical cone.</summary>
  [DispId(67126150)]
  double MinorMajorRatio { [DispId(67126150), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67126150), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the taper angle of the elliptical cone. This is the angle measured from the axis to the side of the elliptical cone.</summary>
  [DispId(67126151)]
  double HalfAngle { [DispId(67126151), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67126151), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies whether the taper of the elliptical cone is expanding outwards or inwards in the direction of the axis vector. If True and the HalfAngle is positive, then the elliptical cone is expanding outward along the axis vector.</summary>
  [DispId(67126152)]
  bool IsExpanding { [DispId(67126152), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67126152), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the surface evaluator for this elliptical cone.</summary>
  [DispId(67126153)]
  SurfaceEvaluator Evaluator { [DispId(67126153), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Creates a copy of this EllipticalCone object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original EllipticalCone object.</summary>
  /// <returns />
  [DispId(67126410)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  EllipticalCone Copy();
}
