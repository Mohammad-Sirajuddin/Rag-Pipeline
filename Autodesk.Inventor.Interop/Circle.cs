// Decompiled with JetBrains decompiler
// Type: Inventor.Circle
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The mathematical Circle object, one of the transient geometry objects.</summary>
[Guid("49CB4BB5-872A-11D3-8524-0060B0F0B5B7")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface Circle
{
  /// <summary>Get the data defining this circle.</summary>
  /// <param name="Center">
  ///     <summary>Input/output Double that specifies the circle's center.</summary>
  /// </param>
  /// <param name="AxisVector">
  ///     <summary>Input/output Double that specifies axis vector.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Output Double that specifies the radius of the circle.</summary>
  /// </param>
  /// <returns />
  [DispId(67115569)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetCircleData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Center, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] AxisVector, out double Radius);

  /// <summary>Method that sets the data defining this circle.</summary>
  /// <param name="Center">
  ///     <summary>Input/output Double that specifies the circle's center.</summary>
  /// </param>
  /// <param name="AxisVector">
  ///     <summary>Input/output Double that specifies axis vector.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Input Double that specifies the radius of the circle.</summary>
  /// </param>
  /// <returns />
  [DispId(67115570)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutCircleData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Center, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] AxisVector, [In] double Radius);

  /// <summary>The center Point of the circle.</summary>
  [DispId(67115571)]
  Point Center { [DispId(67115571), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67115571), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>The normal of the circle.</summary>
  [DispId(67115572)]
  UnitVector Normal { [DispId(67115572), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67115572), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>The radius of the circle.</summary>
  [DispId(67115573)]
  double Radius { [DispId(67115573), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67115573), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the CurveEvaluator for this circle.</summary>
  [DispId(67115574)]
  CurveEvaluator Evaluator { [DispId(67115574), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Creates a copy of this Circle object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original Circle object.</summary>
  /// <returns />
  [DispId(67115575)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Circle Copy();
}
