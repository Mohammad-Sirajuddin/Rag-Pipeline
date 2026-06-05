// Decompiled with JetBrains decompiler
// Type: Inventor.Vector
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The Vector object. For more information, see the Transient Geometry overview.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[DefaultMember("GetVectorData")]
[Guid("CB69F174-558E-11D3-B793-0060B0F159EF")]
[ComImport]
public interface Vector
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
  [DispId(67111474)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutVectorData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Coords);

  /// <summary>Specifies the X coordinate of the vector. If not supplied, the X value will default to 0.</summary>
  [DispId(67111475)]
  double X { [DispId(67111475), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67111475), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the Y coordinate of the vector. If not supplied, the Y value will default to 0.</summary>
  [DispId(67111476)]
  double Y { [DispId(67111476), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67111476), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the Z coordinate of the vector. If not supplied, the Z value will default to 0.</summary>
  [DispId(67111477)]
  double Z { [DispId(67111477), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67111477), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Transform this vector by the specified matrix.</summary>
  /// <param name="Matrix">
  ///     <summary>Input Matrix object that specifies the position and orientation of the occurrence.</summary>
  /// </param>
  /// <returns />
  [DispId(67111478)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void TransformBy([MarshalAs(UnmanagedType.Interface), In] Matrix Matrix);

  /// <summary>Scale this vector by the specified scale factor.</summary>
  /// <param name="Scale">
  ///     <summary>Input Double that specifies the scale.</summary>
  /// </param>
  /// <returns />
  [DispId(67111479)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ScaleBy([In] double Scale);

  /// <summary>Add the specified vector to this vector.</summary>
  /// <param name="Argument">
  ///     <summary>Input &lt;link Inventor::Vector, Vector&gt; to add.</summary>
  /// </param>
  /// <returns />
  [DispId(67111480)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AddVector([MarshalAs(UnmanagedType.Interface), In] Vector Argument);

  /// <summary>Subtract the specified vector from this vector.</summary>
  /// <param name="Argument">
  ///     <summary>Input &lt;link Inventor::Vector, Vector&gt; to subtract.</summary>
  /// </param>
  /// <returns />
  [DispId(67111481)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SubtractVector([MarshalAs(UnmanagedType.Interface), In] Vector Argument);

  /// <summary>Determines the angle between this vector and the specified vector.</summary>
  /// <param name="Argument">
  ///     <summary>Input &lt;link Inventor::Vector, Vector&gt; used for comparison.</summary>
  /// </param>
  /// <returns />
  [DispId(67111498)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double AngleTo([MarshalAs(UnmanagedType.Interface), In] Vector Argument);

  /// <summary>Normalize this vector to result in a length equal to 1.0.</summary>
  /// <returns />
  [DispId(67111499)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Normalize();

  /// <summary>Get the length of this vector.</summary>
  [DispId(67111500)]
  double Length { [DispId(67111500), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Determine if this vector is parallel to the specified vector.</summary>
  /// <param name="Argument">
  ///     <summary>Input &lt;link Inventor::Vector, Vector&gt; used for comparison.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Input Double that specifies the tolerance to be used when determining whether the vectors are parallel.</summary>
  /// </param>
  /// <returns />
  [DispId(67111501)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsParallelTo([MarshalAs(UnmanagedType.Interface), In] Vector Argument, [In] double Tolerance = 0.0);

  /// <summary>Determine if this vector is perpendicular to the specified vector.</summary>
  /// <param name="Argument">
  ///     <summary>Input &lt;link Inventor::Vector, Vector&gt; used for comparison.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Input Double that specifies the tolerance to be used when determining whether the vectors are perpendicular.</summary>
  /// </param>
  /// <returns />
  [DispId(67111502)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsPerpendicularTo([MarshalAs(UnmanagedType.Interface), In] Vector Argument, [In] double Tolerance = 0.0);

  /// <summary>Compare this vector for equality to the specified vector.</summary>
  /// <param name="Argument">
  ///     <summary>Input &lt;link Inventor::Vector, Vector&gt; used for comparison.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Input Double that specifies the tolerance to be used when determining whether the vectors are equal.</summary>
  /// </param>
  /// <returns />
  [DispId(67111503)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsEqualTo([MarshalAs(UnmanagedType.Interface), In] Vector Argument, [In] double Tolerance = 0.0);

  /// <summary>Determine the dot product of this vector to the specified vector.</summary>
  /// <param name="Argument">
  ///     <summary>Input &lt;link Inventor::Vector, Vector&gt; used for comparison.</summary>
  /// </param>
  /// <returns />
  [DispId(67111504 /*0x04000A50*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double DotProduct([MarshalAs(UnmanagedType.Interface), In] Vector Argument);

  /// <summary>Determine the cross product between this vector and the specified vector.</summary>
  /// <param name="Argument">
  ///     <summary>Input &lt;link Inventor::Vector, Vector&gt; used for comparison.</summary>
  /// </param>
  /// <returns />
  [DispId(67111505)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Vector CrossProduct([MarshalAs(UnmanagedType.Interface), In] Vector Argument);

  /// <summary>Get the unit vector equivalent of this vector normalized.</summary>
  /// <returns />
  [DispId(67111506)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  UnitVector AsUnitVector();

  /// <summary>Creates a copy of this Vector object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original Vector object.</summary>
  /// <returns />
  [DispId(67111507)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Vector Copy();
}
