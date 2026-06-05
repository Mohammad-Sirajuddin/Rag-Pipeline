// Decompiled with JetBrains decompiler
// Type: Inventor.OrientedBox
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The OrientedBox object is a mathematical utility object that represents a rectangular box. Not like the Box object, the OrientedBox faces are not necessarily parallel to the model XY/XZ/YZ planes.</summary>
[Guid("556DCFA3-BD63-4B13-9C12-D99113AEAEFB")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface OrientedBox
{
  /// <summary>Method that returns the corner point and edges data that define this OrientedBox.</summary>
  /// <param name="CornerPoint">
  ///     <summary>Output Point object that defines a corner point of the oriented box.</summary>
  /// </param>
  /// <param name="DirectionOne">
  ///     <summary>Output Vector object that defines the first direction of the oriented box starting from the corner point.</summary>
  /// </param>
  /// <param name="DirectionTwo">
  ///     <summary>Output Vector object that defines the second direction of the oriented box starting from the corner point.</summary>
  /// </param>
  /// <param name="DirectionThree">
  ///     <summary>Output Vector object that defines the third direction of the oriented box starting from the corner point.</summary>
  /// </param>
  /// <returns />
  [DispId(67132417)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetOrientedBoxData(
    [MarshalAs(UnmanagedType.Interface)] out Point CornerPoint,
    [MarshalAs(UnmanagedType.Interface)] out Vector DirectionOne,
    [MarshalAs(UnmanagedType.Interface)] out Vector DirectionTwo,
    [MarshalAs(UnmanagedType.Interface)] out Vector DirectionThree);

  /// <summary>Method that sets the corner point and edges data that define this OrientedBox.</summary>
  /// <param name="CornerPoint">
  ///     <summary>Input Point object that defines a corner point of the oriented box.</summary>
  /// </param>
  /// <param name="DirectionOne">
  ///     <summary>Input Vector object that defines the first direction of the oriented box starting from the corner point.</summary>
  /// </param>
  /// <param name="DirectionTwo">
  ///     <summary>Input Vector object that defines the second edge of the oriented box starting from the corner point. If this vector is not perpendicular to the DirectionOne, an error will occur.</summary>
  /// </param>
  /// <param name="DirectionThree">
  ///     <summary>Input Vector object that defines the third edge of the oriented box starting from the corner point. If this vector is not perpendicular to the DirectionOne and DirectionTwo, an error will occur.</summary>
  /// </param>
  /// <returns />
  [DispId(67132418)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutOrientedBoxData(
    [MarshalAs(UnmanagedType.Interface), In] Point CornerPoint,
    [MarshalAs(UnmanagedType.Interface), In] Vector DirectionOne,
    [MarshalAs(UnmanagedType.Interface), In] Vector DirectionTwo,
    [MarshalAs(UnmanagedType.Interface), In] Vector DirectionThree);

  /// <summary>Read-write property that gets and sets the corner point for the OrientedBox object.</summary>
  [DispId(67132419)]
  Point CornerPoint { [DispId(67132419), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67132419), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the vector that defines the first direction and length of the OrientedBox object. When set this value, the new vector should be parallel to the current vector, otherwise an error will occur.</summary>
  [DispId(67132420)]
  Vector DirectionOne { [DispId(67132420), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67132420), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the vector that defines the second direction and length of the OrientedBox object. When set this value, the new vector should be parallel to the current vector, otherwise an error will occur.</summary>
  [DispId(67132421)]
  Vector DirectionTwo { [DispId(67132421), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67132421), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the vector that defines the third direction and length of the OrientedBox object. When set this value, the new vector should be parallel to the current vector, otherwise an error will occur.</summary>
  [DispId(67132422)]
  Vector DirectionThree { [DispId(67132422), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67132422), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Creates a copy of this OrientedBox object.</summary>
  /// <returns />
  [DispId(67132423)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  OrientedBox Copy();

  /// <summary>Determines whether the specified point is contained within this oriented box.</summary>
  /// <param name="Point">
  ///     <summary>Input Point object that specifies the coordinate to check.</summary>
  /// </param>
  /// <returns />
  [DispId(67132424)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool Contains([MarshalAs(UnmanagedType.Interface), In] Point Point);

  /// <summary>Determines whether this box does not intersect with the specified oriented box.</summary>
  /// <param name="OrientedBox">
  ///     <summary>Input OrientedBox object to compare.</summary>
  /// </param>
  /// <returns />
  [DispId(67132425)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsDisjoint([MarshalAs(UnmanagedType.Interface), In] OrientedBox OrientedBox);
}
