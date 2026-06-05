// Decompiled with JetBrains decompiler
// Type: Inventor.Cone
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The Cone object. The object is a transient mathematical object and is not displayed graphically.</summary>
[Guid("5DF860A3-6B16-11D3-B794-0060B0F159EF")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface Cone
{
  /// <summary>Get the data defining this cone.</summary>
  /// <param name="BasePoint">
  ///     <summary>Input/output Double that specifies the base point of the cone.</summary>
  /// </param>
  /// <param name="AxisVector">
  ///     <summary>Input/output Double that specifies axis vector.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Output Double that specifies the radius of the cone.</summary>
  /// </param>
  /// <param name="HalfAngle">
  ///     <summary>Output Double that specifies the half-angle value for the cone.</summary>
  /// </param>
  /// <param name="IsExpanding">
  ///     <summary>Output Boolean that specifies whether the radius of the cone is expanding or not, in the direction of the axis vector.</summary>
  /// </param>
  /// <returns />
  [DispId(67123505)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetConeData(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] BasePoint,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] AxisVector,
    out double Radius,
    out double HalfAngle,
    out bool IsExpanding);

  /// <summary>Method that sets the data defining this cone.</summary>
  /// <param name="BasePoint">
  ///     <summary>Input/output Double that specifies the base point of the cone.</summary>
  /// </param>
  /// <param name="AxisVector">
  ///     <summary>Input/output Double that specifies axis vector.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Input Double that specifies the radius of the cone.</summary>
  /// </param>
  /// <param name="HalfAngle">
  ///     <summary>Input Double that specifies the half-angle value for the cone.</summary>
  /// </param>
  /// <param name="IsExpanding">
  ///     <summary>Input Boolean that specifies whether the radius of the cone is expanding or not, in the direction of the axis vector.</summary>
  /// </param>
  /// <returns />
  [DispId(67123506)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutConeData(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] BasePoint,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] AxisVector,
    [In] double Radius,
    [In] double HalfAngle,
    [In] bool IsExpanding);

  /// <summary>Specifies the base of the cone.</summary>
  [DispId(67123507)]
  Point BasePoint { [DispId(67123507), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67123507), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the direction of the axis of the cone.</summary>
  [DispId(67123508)]
  UnitVector AxisVector { [DispId(67123508), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67123508), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the radius of the cone at the base point.</summary>
  [DispId(67123509)]
  double Radius { [DispId(67123509), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67123509), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the taper angle of the cone. This is the angle measured from the axis to the side of the cone.</summary>
  [DispId(67123510)]
  double HalfAngle { [DispId(67123510), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67123510), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Indicates whether the taper of the cone is expanding outwards or inwards in the direction of the axis vector. If True and the HalfAngle is positive, then the cone is expanding outward along the axis vector.</summary>
  [DispId(67123511)]
  bool IsExpanding { [DispId(67123511), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67123511), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the surface evaluator for this cone.</summary>
  [DispId(67123512)]
  SurfaceEvaluator Evaluator { [DispId(67123512), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Creates a copy of this Cone object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original Cone object.</summary>
  /// <returns />
  [DispId(67123513)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Cone Copy();
}
