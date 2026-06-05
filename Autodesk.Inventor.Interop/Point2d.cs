// Decompiled with JetBrains decompiler
// Type: Inventor.Point2d
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The Point2d object. The object created is a transient mathematical object and is not displayed graphically. Also, for more information see the Transient Geometry article in the overview section.</summary>
[Guid("CB69F173-558E-11D3-B793-0060B0F159EF")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[DefaultMember("GetPointData")]
[ComImport]
public interface Point2d
{
  /// <summary>Get the data defining this point.</summary>
  /// <param name="Coords">
  ///     <summary>Input/output Double that specifies the entity's coordinates.</summary>
  /// </param>
  /// <returns />
  [DispId(0)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetPointData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Coords);

  /// <summary>Method that sets the data defining this point.</summary>
  /// <param name="Coords">
  ///     <summary>Input/output Double that specifies the entity's coordinates.</summary>
  /// </param>
  /// <returns />
  [DispId(67111346)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutPointData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Coords);

  /// <summary>Specifies the X coordinate of the point. If not supplied, the X value will default to 0.</summary>
  [DispId(67111347)]
  double X { [DispId(67111347), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67111347), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the Y coordinate of the point. If not supplied, the Y value will default to 0.</summary>
  [DispId(67111348)]
  double Y { [DispId(67111348), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67111348), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that returns the distance between this point and the specified point.</summary>
  /// <param name="Point">
  ///     <summary>Point2d object that specifies the point to which the distance is to be returned.</summary>
  /// </param>
  /// <returns />
  [DispId(67111349)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double DistanceTo([MarshalAs(UnmanagedType.Interface), In] Point2d Point);

  /// <summary>Transform this point by the specified matrix.</summary>
  /// <param name="Matrix">
  ///     <summary>Input Matrix2d object that specifies the matrix to transform by.</summary>
  /// </param>
  /// <returns />
  [DispId(67111350)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void TransformBy([MarshalAs(UnmanagedType.Interface), In] Matrix2d Matrix);

  /// <summary>Translate this point by the specified vector.</summary>
  /// <param name="Vector">
  ///     <summary>Input Vector2d object that specifies the vector to translate by.</summary>
  /// </param>
  /// <returns />
  [DispId(67111351)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void TranslateBy([MarshalAs(UnmanagedType.Interface), In] Vector2d Vector);

  /// <summary>Gets the vector of translation between this point and the specified point.</summary>
  /// <param name="Point">
  ///     <summary>Input Point2d object that specifies the point.</summary>
  /// </param>
  /// <returns />
  [DispId(67111352)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Vector2d VectorTo([MarshalAs(UnmanagedType.Interface), In] Point2d Point);

  /// <summary>Compares this point for equality with the specified point.</summary>
  /// <param name="Point">
  ///     <summary>Input Point2d object that specifies the coordinate to compare.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Optional input Double that specifies the tolerance to be used when determining whether the points are equal.  If not specified the internal tolerance used by Inventor is used.</summary>
  /// </param>
  /// <returns />
  [DispId(67111353)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsEqualTo([MarshalAs(UnmanagedType.Interface), In] Point2d Point, [In] double Tolerance = 0.0);

  /// <summary>Creates a copy of this Point2d object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original Point2d object.</summary>
  /// <returns />
  [DispId(67111354)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point2d Copy();
}
