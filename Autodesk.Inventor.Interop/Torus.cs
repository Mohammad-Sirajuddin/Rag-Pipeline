// Decompiled with JetBrains decompiler
// Type: Inventor.Torus
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The Torus object. The object created is a transient mathematical object and is not displayed graphically.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("5DF860A4-6B16-11D3-B794-0060B0F159EF")]
[ComImport]
public interface Torus
{
  /// <summary>Get the data defining this torus.</summary>
  /// <param name="CenterPoint">
  ///     <summary>Input/output Double that specifies the center point.</summary>
  /// </param>
  /// <param name="AxisVector">
  ///     <summary>Input/output Double that specifies axis vector.</summary>
  /// </param>
  /// <param name="MajorRadius">
  ///     <summary>Output Double that specifies major radius.</summary>
  /// </param>
  /// <param name="MinorRadius">
  ///     <summary>Output Double that specifies the minor radius.</summary>
  /// </param>
  /// <returns />
  [DispId(67124017)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetTorusData(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] CenterPoint,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] AxisVector,
    out double MajorRadius,
    out double MinorRadius);

  /// <summary>Method that sets the data defining this torus.</summary>
  /// <param name="CenterPoint">
  ///     <summary>Input/output Double that specifies the center point.</summary>
  /// </param>
  /// <param name="AxisVector">
  ///     <summary>Input/output Double that specifies axis vector.</summary>
  /// </param>
  /// <param name="MajorRadius">
  ///     <summary>Input Double that specifies major radius.</summary>
  /// </param>
  /// <param name="MinorRadius">
  ///     <summary>Input Double that specifies the minor radius.</summary>
  /// </param>
  /// <returns />
  [DispId(67124018)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutTorusData(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] CenterPoint,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] AxisVector,
    [In] double MajorRadius,
    [In] double MinorRadius);

  /// <summary>Specifies the center of the torus.</summary>
  [DispId(67124019)]
  Point CenterPoint { [DispId(67124019), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67124019), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the direction of the axis of the torus.</summary>
  [DispId(67124020)]
  UnitVector AxisVector { [DispId(67124020), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67124020), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the major radius of the torus.</summary>
  [DispId(67124021)]
  double MajorRadius { [DispId(67124021), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67124021), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the minor radius of the torus.</summary>
  [DispId(67124022)]
  double MinorRadius { [DispId(67124022), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67124022), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the surface evaluator for this torus.</summary>
  [DispId(67124023)]
  SurfaceEvaluator Evaluator { [DispId(67124023), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Creates a copy of this Torus object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original Torus object.</summary>
  /// <returns />
  [DispId(67124024)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Torus Copy();
}
