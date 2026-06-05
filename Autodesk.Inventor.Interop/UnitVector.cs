// Decompiled with JetBrains decompiler
// Type: Inventor.UnitVector
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The UnitVector object. For more information, see the Transient Geometry overview.</summary>
[Guid("CB69F176-558E-11D3-B793-0060B0F159EF")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[DefaultMember("GetUnitVectorData")]
[ComImport]
public interface UnitVector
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
  [DispId(67111730)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutUnitVectorData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Coords);

  /// <summary>Specifies the X coordinate of the vector. If not supplied, the X value will default to 0.</summary>
  [DispId(67111731)]
  double X { [DispId(67111731), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67111731), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the Y coordinate of the vector. If not supplied, the Y value will default to 0.</summary>
  [DispId(67111732)]
  double Y { [DispId(67111732), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67111732), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the Z coordinate of the vector. If not supplied, the Z value will default to 1.</summary>
  [DispId(67111733)]
  double Z { [DispId(67111733), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67111733), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Transform this vector by the specified matrix.</summary>
  /// <param name="Matrix">
  ///     <summary>Input Matrix object that specifies the matrix to transform the vector by.</summary>
  /// </param>
  /// <returns />
  [DispId(67111734)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void TransformBy([MarshalAs(UnmanagedType.Interface), In] Matrix Matrix);

  /// <summary>Determines the angle between this vector and the specified vector.</summary>
  /// <param name="Argument">
  ///     <summary>Input &lt;link Inventor::UnitVector, UnitVector&gt; used for comparison.</summary>
  /// </param>
  /// <returns />
  [DispId(67111735)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double AngleTo([MarshalAs(UnmanagedType.Interface), In] UnitVector Argument);

  /// <summary>Determine if this vector is parallel to the specified vector.</summary>
  /// <param name="Argument">
  ///     <summary>Input &lt;link Inventor::UnitVector, UnitVector&gt; used for comparison.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Input Double that specifies the tolerance to be used when determining whether the UnitVectors are parallel.</summary>
  /// </param>
  /// <returns />
  [DispId(67111736)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsParallelTo([MarshalAs(UnmanagedType.Interface), In] UnitVector Argument, [In] double Tolerance = 0.0);

  /// <summary>Determine if this vector is perpendicular to the specified vector.</summary>
  /// <param name="Argument">
  ///     <summary>Input &lt;link Inventor::UnitVector, UnitVector&gt; used for comparison.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Input Double that specifies the tolerance to be used when determining whether the vectors are perpendicular.</summary>
  /// </param>
  /// <returns />
  [DispId(67111737)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsPerpendicularTo([MarshalAs(UnmanagedType.Interface), In] UnitVector Argument, [In] double Tolerance = 0.0);

  /// <summary>Compare this unit vector for equality to the specified unit vector.</summary>
  /// <param name="Argument">
  ///     <summary>Input &lt;link Inventor::UnitVector, UnitVector&gt; used for comparison.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Input Double that specifies the tolerance to be used when determining whether the UnitVectors are equal.</summary>
  /// </param>
  /// <returns />
  [DispId(67111738)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsEqualTo([MarshalAs(UnmanagedType.Interface), In] UnitVector Argument, [In] double Tolerance = 0.0);

  /// <summary>Determine the dot product of this vector to the specified vector.</summary>
  /// <param name="Argument">
  ///     <summary>Input &lt;link Inventor::UnitVector, UnitVector&gt; used for comparison.</summary>
  /// </param>
  /// <returns />
  [DispId(67111739)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double DotProduct([MarshalAs(UnmanagedType.Interface), In] UnitVector Argument);

  /// <summary>Determine the cross product between this vector and the specified vector.</summary>
  /// <param name="Argument">
  ///     <summary>Input &lt;link Inventor::UnitVector, UnitVector&gt; used for comparison.</summary>
  /// </param>
  /// <returns />
  [DispId(67111740)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  UnitVector CrossProduct([MarshalAs(UnmanagedType.Interface), In] UnitVector Argument);

  /// <summary>Get the vector equivalent of this unit vector.</summary>
  /// <returns />
  [DispId(67111741)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Vector AsVector();

  /// <summary>Creates a copy of this UnitVector object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original UnitVector object.</summary>
  /// <returns />
  [DispId(67111742)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  UnitVector Copy();
}
