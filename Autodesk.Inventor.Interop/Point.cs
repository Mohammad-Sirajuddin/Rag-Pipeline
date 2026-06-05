// Decompiled with JetBrains decompiler
// Type: Inventor.Point
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The Point object. The object is a transient mathematical object and is not displayed graphically. For more information see the Transient Geometry article in the overviews section.</summary>
[Guid("CB69F172-558E-11D3-B793-0060B0F159EF")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[DefaultMember("GetPointData")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface Point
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
  [DispId(67111218)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutPointData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Coords);

  /// <summary>Read-write proerty that gets and sets the X coordinate value.</summary>
  [DispId(67111219)]
  double X { [DispId(67111219), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67111219), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write proerty that gets and sets the Y coordinate value.</summary>
  [DispId(67111220)]
  double Y { [DispId(67111220), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67111220), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write proerty that gets and sets the Z coordinate value.</summary>
  [DispId(67111221)]
  double Z { [DispId(67111221), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67111221), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Transform this point by the specified matrix.</summary>
  /// <param name="Matrix">
  ///     <summary>Input Matrix object that specifies the matrix to transform by.</summary>
  /// </param>
  /// <returns />
  [DispId(67111222)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void TransformBy([MarshalAs(UnmanagedType.Interface), In] Matrix Matrix);

  /// <summary>Translate this point by the specified vector.</summary>
  /// <param name="Vector">
  ///     <summary>Input Vector object that specifies the vector to translate by.</summary>
  /// </param>
  /// <returns />
  [DispId(67111223)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void TranslateBy([MarshalAs(UnmanagedType.Interface), In] Vector Vector);

  /// <summary>Determine the distance between this point and the specified point.</summary>
  /// <param name="Point">
  ///     <summary>Input object that specifies the point.</summary>
  /// </param>
  /// <returns />
  [DispId(67111224)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double DistanceTo([MarshalAs(UnmanagedType.Interface), In] Point Point);

  /// <summary>Gets the vector of translation between this point and the specified point.</summary>
  /// <param name="Point">
  ///     <summary>Input object that specifies the point.</summary>
  /// </param>
  /// <returns />
  [DispId(67111225)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Vector VectorTo([MarshalAs(UnmanagedType.Interface), In] Point Point);

  /// <summary>Compares this point for equality with the specified point.</summary>
  /// <param name="Point">
  ///     <summary>Input Point object that specifies the coordinate to compare.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Input Double that specifies the tolerance to be used when determining whether the points are equal.</summary>
  /// </param>
  /// <returns />
  [DispId(67111226)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsEqualTo([MarshalAs(UnmanagedType.Interface), In] Point Point, [In] double Tolerance = 0.0);

  /// <summary>Creates a copy of this Point object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original Point object.</summary>
  /// <returns />
  [DispId(67111227)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point Copy();
}
