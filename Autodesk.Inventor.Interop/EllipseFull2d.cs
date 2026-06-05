// Decompiled with JetBrains decompiler
// Type: Inventor.EllipseFull2d
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The EllipseFull2d object. The object is a transient mathematical object and is not displayed graphically.</summary>
[Guid("49CB4BB8-872A-11D3-8524-0060B0F0B5B7")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface EllipseFull2d
{
  /// <summary>Get the data defining this ellipse.</summary>
  /// <param name="Center">
  ///     <summary>Input/output Double that specifies the entity's center.</summary>
  /// </param>
  /// <param name="MajorAxis">
  ///     <summary>Input/output Double that specifies major axis.</summary>
  /// </param>
  /// <param name="MinorMajorRatio">
  ///     <summary>Output Double that specifies the ratio of the minor and major axes of the ellipse.</summary>
  /// </param>
  /// <returns />
  [DispId(67115953)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetEllipseFullData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Center, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] MajorAxis, out double MinorMajorRatio);

  /// <summary>Method that sets the data defining this ellipse.</summary>
  /// <param name="Center">
  ///     <summary>Input/output Double that specifies the Ellipse's center.</summary>
  /// </param>
  /// <param name="MajorAxis">
  ///     <summary>Input/output Double that specifies the Ellipse's major axis.</summary>
  /// </param>
  /// <param name="MinorMajorRatio">
  ///     <summary>Input Double that specifies the ratio of the minor and major axes of the Ellipse.</summary>
  /// </param>
  /// <returns />
  [DispId(67115954)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutEllipseFullData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Center, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] MajorAxis, [In] double MinorMajorRatio);

  /// <summary>Specifies the center of the ellipse.</summary>
  [DispId(67115955)]
  Point2d Center { [DispId(67115955), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67115955), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the direction of the major axis of the ellipse.</summary>
  [DispId(67115956)]
  Vector2d MajorAxisVector { [DispId(67115956), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67115956), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the ratio of the minor and major axes of the ellipse.</summary>
  [DispId(67115957)]
  double MinorMajorRatio { [DispId(67115957), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67115957), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the Curve2dEvaluator for this ellipse.</summary>
  [DispId(67115958)]
  Curve2dEvaluator Evaluator { [DispId(67115958), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Creates a copy of this EllipseFull2d object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original EllipseFull2d object.</summary>
  /// <returns />
  [DispId(67115959)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  EllipseFull2d Copy();
}
