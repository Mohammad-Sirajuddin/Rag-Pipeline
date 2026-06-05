// Decompiled with JetBrains decompiler
// Type: Inventor.Cylinder
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The Cylinder object. The object created is a transient mathematical object and is not displayed graphically</summary>
[Guid("5DF860A2-6B16-11D3-B794-0060B0F159EF")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface Cylinder
{
  /// <summary>Get the data defining this cylinder.</summary>
  /// <param name="BasePoint">
  ///     <summary>Input/output Double that specifies the base point of the cylinder.</summary>
  /// </param>
  /// <param name="AxisVector">
  ///     <summary>Input/output Double that specifies axis vector.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Output Double that specifies the radius of the cylinder.</summary>
  /// </param>
  /// <returns />
  [DispId(67123201)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetCylinderData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] BasePoint, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] AxisVector, out double Radius);

  /// <summary>Method that sets the data defining this cylinder.</summary>
  /// <param name="BasePoint">
  ///     <summary>Input/output Double that specifies the base point of the cylinder.</summary>
  /// </param>
  /// <param name="AxisVector">
  ///     <summary>Input/output Double that specifies axis vector.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Input Double that specifies the radius of the cylinder.</summary>
  /// </param>
  /// <returns />
  [DispId(67123202)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutCylinderData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] BasePoint, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] AxisVector, [In] double Radius);

  /// <summary>Specifies the base of the cylinder.</summary>
  [DispId(67123203)]
  Point BasePoint { [DispId(67123203), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67123203), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the direction of the axis of the cylinder.</summary>
  [DispId(67123204)]
  UnitVector AxisVector { [DispId(67123204), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67123204), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the radius of the cylinder.</summary>
  [DispId(67123205)]
  double Radius { [DispId(67123205), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67123205), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the surface evaluator for this cylinder.</summary>
  [DispId(67123206)]
  SurfaceEvaluator Evaluator { [DispId(67123206), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Creates a copy of this Cylinder object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original Cylinder object.</summary>
  /// <returns />
  [DispId(67123207)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Cylinder Copy();
}
