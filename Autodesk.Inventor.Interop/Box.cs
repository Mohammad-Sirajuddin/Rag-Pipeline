// Decompiled with JetBrains decompiler
// Type: Inventor.Box
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The Box object is a mathematical utility object that represents a rectangular box whose faces are always parallel to the model XYZ planes. A common use of the Box object is as a means of passing the range box information of an entity and interacting with that range box.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("5DF86062-6B16-11D3-B794-0060B0F159EF")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface Box
{
  /// <summary>Get the data defining this Box.</summary>
  /// <param name="MinPoint">
  ///     <summary>Input Double array that sets the smallest coordinate values for the box.</summary>
  /// </param>
  /// <param name="MaxPoint">
  ///     <summary>Input Double array that sets the largest coordinate values for the box.</summary>
  /// </param>
  /// <returns />
  [DispId(67115313)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetBoxData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] MinPoint, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] MaxPoint);

  /// <summary>Method that sets the data defining this Box.</summary>
  /// <param name="MinPoint">
  ///     <summary>Input Double array that sets the smallest coordinate values for the box.</summary>
  /// </param>
  /// <param name="MaxPoint">
  ///     <summary>Input Double array that sets the largest coordinate values for the box.</summary>
  /// </param>
  /// <returns />
  [DispId(67115314)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutBoxData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] MinPoint, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] MaxPoint);

  /// <summary>Property that gets and sets the minimum corner of the box.</summary>
  [DispId(67115315)]
  Point MinPoint { [DispId(67115315), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67115315), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that gets and sets the maximum corner of the box.</summary>
  [DispId(67115316)]
  Point MaxPoint { [DispId(67115316), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67115316), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Extends the Box to include the specified point.</summary>
  /// <param name="Point">
  ///     <summary>Input Point object that specifies the coordinate to include in the box.</summary>
  /// </param>
  /// <returns />
  [DispId(67115317)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Extend([MarshalAs(UnmanagedType.Interface), In] Point Point);

  /// <summary>Expands the Box on all sides by the specified distance.</summary>
  /// <param name="Distance">
  ///     <summary>Input Double that defines the distance by which to expand the box.</summary>
  /// </param>
  /// <returns />
  [DispId(67115318)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Expand([In] double Distance);

  /// <summary>Determines whether the specified point is contained within this Box.</summary>
  /// <param name="Point">
  ///     <summary>Input Point object that specifies the coordinate to check.</summary>
  /// </param>
  /// <returns />
  [DispId(67115319)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool Contains([MarshalAs(UnmanagedType.Interface), In] Point Point);

  /// <summary>Determines whether this Box intersects the specified Box.&amp;nbsp;A return value of True indicates that the box do not intersect.</summary>
  /// <param name="Box">
  ///     <summary>Input Box object to compare.</summary>
  /// </param>
  /// <returns />
  [DispId(67115320)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsDisjoint([MarshalAs(UnmanagedType.Interface), In] Box Box);

  /// <summary>Creates a copy of this Box object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original Box object.</summary>
  /// <returns />
  [DispId(67115321)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Box Copy();
}
