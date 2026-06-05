// Decompiled with JetBrains decompiler
// Type: Inventor.Circle2d
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The mathematical Circle2d object - one of the transient objects.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("49CB4BB6-872A-11D3-8524-0060B0F0B5B7")]
[ComImport]
public interface Circle2d
{
  /// <summary>Get the data defining this circle.</summary>
  /// <param name="Center">
  ///     <summary>Input/output Double that specifies the circle's center.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Output Double that specifies the radius of the circle.</summary>
  /// </param>
  /// <returns />
  [DispId(67115697)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetCircleData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Center, out double Radius);

  /// <summary>Method that sets the data defining this circle.</summary>
  /// <param name="Center">
  ///     <summary>Input/output Double that specifies the circle's center.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Input Double that specifies the radius of the circle.</summary>
  /// </param>
  /// <returns />
  [DispId(67115698)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutCircleData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Center, [In] double Radius);

  /// <summary>The center of the 2D circle.</summary>
  [DispId(67115699)]
  Point2d Center { [DispId(67115699), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67115699), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>The radius of the 2D circle.</summary>
  [DispId(67115700)]
  double Radius { [DispId(67115700), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67115700), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the Curve2dEvaluator for this circle.</summary>
  [DispId(67115701)]
  Curve2dEvaluator Evaluator { [DispId(67115701), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Creates a copy of this Circle2d object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original Circle2d object.</summary>
  /// <returns />
  [DispId(67115702)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Circle2d Copy();
}
