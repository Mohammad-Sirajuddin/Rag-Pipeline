// Decompiled with JetBrains decompiler
// Type: Inventor.UnitVector2d
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The UnitVector2d object. For more information, see the Transient Geometry overview.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("CB69F177-558E-11D3-B793-0060B0F159EF")]
[DefaultMember("GetUnitVectorData")]
[ComImport]
public interface UnitVector2d
{
  /// <summary>Get the data defining this unit vector.</summary>
  /// <param name="Coords">
  ///     <summary>Input/output Double that specifies the entity's coordinates.</summary>
  /// </param>
  /// <returns />
  [DispId(0)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetUnitVectorData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Coords);

  /// <summary>Method that sets the data defining this unit vector.</summary>
  /// <param name="Coords">
  ///     <summary>Input/output Double that specifies the entity's coordinates.</summary>
  /// </param>
  /// <returns />
  [DispId(67111858)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutUnitVectorData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Coords);

  /// <summary>Gets the X-component for this UnitVector2d.</summary>
  [DispId(67111859)]
  double X { [DispId(67111859), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67111859), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the Y-component for this UnitVector2d.</summary>
  [DispId(67111860)]
  double Y { [DispId(67111860), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67111860), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Transform this unit vector2d by the specified matrix.</summary>
  /// <param name="Value">
  ///     <summary>Matrix2d for transform.</summary>
  /// </param>
  /// <returns />
  [DispId(67111861)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void TransformBy([MarshalAs(UnmanagedType.Interface), In] Matrix2d Value);

  /// <summary>Determines the angle between this unit vector2d and the specified unit vector2d.</summary>
  /// <param name="Vector">
  ///     <summary>2nd vector to measure to.</summary>
  /// </param>
  /// <returns />
  [DispId(67111862)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double AngleTo([MarshalAs(UnmanagedType.Interface), In] UnitVector2d Vector);

  /// <summary>Determine if this unit vector2d is parallel to the specified unit vector2d.</summary>
  /// <param name="Vector">
  ///     <summary>Vector with which to test parallel status.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Tolerance for test.</summary>
  /// </param>
  /// <returns />
  [DispId(67111863)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsParallelTo([MarshalAs(UnmanagedType.Interface), In] UnitVector2d Vector, [In] double Tolerance = 0.0);

  /// <summary>Determine if this unit vector2d is perpendicular to the specified unit vector2d.</summary>
  /// <param name="Vector">
  ///     <summary>Vector with which to test perpendicular status.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Tolerance for test.</summary>
  /// </param>
  /// <returns />
  [DispId(67111864)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsPerpendicularTo([MarshalAs(UnmanagedType.Interface), In] UnitVector2d Vector, [In] double Tolerance = 0.0);

  /// <summary>Compare this unit vector2d for equality to the specified unit vector2d.</summary>
  /// <param name="Vector">
  ///     <summary>Vector to compare to.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Tolerance for comparison.</summary>
  /// </param>
  /// <returns />
  [DispId(67111865)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsEqualTo([MarshalAs(UnmanagedType.Interface), In] UnitVector2d Vector, [In] double Tolerance = 0.0);

  /// <summary>Determine the dot product of this unit vector2d to the specified unit vector2d.</summary>
  /// <param name="Vector">
  ///     <summary>2nd vector to use to calculate dot product.</summary>
  /// </param>
  /// <returns />
  [DispId(67111866)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double DotProduct([MarshalAs(UnmanagedType.Interface), In] UnitVector2d Vector);

  /// <summary>Get the vector2d equivalent of this unit vector2d.</summary>
  /// <returns />
  [DispId(67111867)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Vector2d AsVector();

  /// <summary>Creates a copy of this UnitVector2d object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original UnitVector2d object.</summary>
  /// <returns />
  [DispId(67111868)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  UnitVector2d Copy();
}
