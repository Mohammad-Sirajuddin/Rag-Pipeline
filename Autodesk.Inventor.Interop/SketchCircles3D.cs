// Decompiled with JetBrains decompiler
// Type: Inventor.SketchCircles3D
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.CustomMarshalers;

#nullable disable
namespace Inventor;

/// <summary>The SketchCircles3D object provides access to all the objects in a sketch. See the article in the overviews section.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("FA48B024-CC3B-458F-B0EB-6FE4CBEC35DD")]
[ComImport]
public interface SketchCircles3D : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  SketchCircle3D this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new sketch circle at a specified location and radius.</summary>
  /// <param name="CenterPoint">
  ///     <summary>Input object that defines the center point. This can currently only be a Point object.</summary>
  /// </param>
  /// <param name="Normal">
  ///     <summary>Input UnitVector that defines the normal of the circle.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Input Double that defines the radius of the circle in centimeters</summary>
  /// </param>
  /// <returns />
  [DispId(83940865)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchCircle3D AddByCenterRadius([MarshalAs(UnmanagedType.IDispatch), In] object CenterPoint, [MarshalAs(UnmanagedType.Interface), In] UnitVector Normal, [In] double Radius);

  /// <summary>Method that creates a new sketch circle passing through the three input points.</summary>
  /// <param name="StartPoint">
  ///     <summary>Input Point that defines the first point along the circle.</summary>
  /// </param>
  /// <param name="MidPoint">
  ///     <summary>Input Point that defines the second point along the circle.</summary>
  /// </param>
  /// <param name="EndPoint">
  ///     <summary>Input Point that defines the third point along the circle.</summary>
  /// </param>
  /// <returns />
  [DispId(83940866)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchCircle3D AddByThreePoints([MarshalAs(UnmanagedType.IDispatch), In] object StartPoint, [MarshalAs(UnmanagedType.IDispatch), In] object MidPoint, [MarshalAs(UnmanagedType.IDispatch), In] object EndPoint);
}
