// Decompiled with JetBrains decompiler
// Type: Inventor.Vector2d
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The Vector2d object. For more information, see the Transient Geometry overview.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[DefaultMember("GetVectorData")]
[Guid("CB69F175-558E-11D3-B793-0060B0F159EF")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface Vector2d
{
  /// <summary>Get the data defining this vector.</summary>
  /// <param name="Coords">
  ///     <summary>Input/output Double that specifies the entity's coordinates.</summary>
  /// </param>
  /// <returns />
  [DispId(0)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetVectorData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Coords);

  /// <summary>Method that sets the data defining this vector.</summary>
  /// <param name="Coords">
  ///     <summary>Input/output Double that specifies the entity's coordinates.</summary>
  /// </param>
  /// <returns />
  [DispId(67111602)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutVectorData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Coords);

  /// <summary>Gets the X-component for this Vector2d.</summary>
  [DispId(67111603)]
  double X { [DispId(67111603), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67111603), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the Y-component for this Vector2d.</summary>
  [DispId(67111604)]
  double Y { [DispId(67111604), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67111604), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Transform this vector2d by the specified matrix.</summary>
  /// <param name="Value">
  ///     <summary>Matrix2d for transform.</summary>
  /// </param>
  /// <returns />
  [DispId(67111605)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void TransformBy([MarshalAs(UnmanagedType.Interface), In] Matrix2d Value);

  /// <summary>Scale this vector2d by the specified scale factor.</summary>
  /// <param name="Value">
  ///     <summary>Scale factor to use.</summary>
  /// </param>
  /// <returns />
  [DispId(67111606)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ScaleBy([In] double Value);

  /// <summary>Add the specified vector2d to this vector2d.</summary>
  /// <param name="Value">
  ///     <summary>Vector2d to add.</summary>
  /// </param>
  /// <returns />
  [DispId(67111607)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AddVector([MarshalAs(UnmanagedType.Interface), In] Vector2d Value);

  /// <summary>Subtract the specified vector2d from this vector2d.</summary>
  /// <param name="Value">
  ///     <summary>Vector2d to subtract.</summary>
  /// </param>
  /// <returns />
  [DispId(67111608)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SubtractVector([MarshalAs(UnmanagedType.Interface), In] Vector2d Value);

  /// <summary>Determines the angle between this vector2d and the specified vector2d.</summary>
  /// <param name="Vector">
  ///     <summary>Vector to measure to.</summary>
  /// </param>
  /// <returns />
  [DispId(67111609)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double AngleTo([MarshalAs(UnmanagedType.Interface), In] Vector2d Vector);

  /// <summary>Normalize this vector2d to result in a length equal to 1.0.</summary>
  /// <returns />
  [DispId(67111610)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Normalize();

  /// <summary>Get the length of this vector2d.</summary>
  [DispId(67111611)]
  double Length { [DispId(67111611), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Determine if this vector2d is parallel to the specified vector2d.</summary>
  /// <param name="Vector">
  ///     <summary>Vector to use for parallel test.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Tolerance value for test.</summary>
  /// </param>
  /// <returns />
  [DispId(67111612)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsParallelTo([MarshalAs(UnmanagedType.Interface), In] Vector2d Vector, [In] double Tolerance = 0.0);

  /// <summary>Determine if this vector2d is perpendicular to the specified vector2d.</summary>
  /// <param name="Vector">
  ///     <summary>Vector to use for perpendicular test.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Tolerance value for test.</summary>
  /// </param>
  /// <returns />
  [DispId(67111613)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsPerpendicularTo([MarshalAs(UnmanagedType.Interface), In] Vector2d Vector, [In] double Tolerance = 0.0);

  /// <summary>Compare this vector2d for equality to the specified vector2d.</summary>
  /// <param name="Vector">
  ///     <summary>Vector to compare to.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Tolerance for comparison.</summary>
  /// </param>
  /// <returns />
  [DispId(67111614)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsEqualTo([MarshalAs(UnmanagedType.Interface), In] Vector2d Vector, [In] double Tolerance = 0.0);

  /// <summary>Determine the dot product of this vector2d to the specified vector2d.</summary>
  /// <param name="Vector">
  ///     <summary>Vector with which to calculate the dot product.</summary>
  /// </param>
  /// <returns />
  [DispId(67111615)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double DotProduct([MarshalAs(UnmanagedType.Interface), In] Vector2d Vector);

  /// <summary>Get the unit vector2d equivalent of this vector2d normalized.</summary>
  /// <returns />
  [DispId(67111616 /*0x04000AC0*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  UnitVector2d AsUnitVector();

  /// <summary>Creates a copy of this Vector2d object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original Vector2d object.</summary>
  /// <returns />
  [DispId(67111617)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Vector2d Copy();
}
