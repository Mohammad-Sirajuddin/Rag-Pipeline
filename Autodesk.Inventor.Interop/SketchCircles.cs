// Decompiled with JetBrains decompiler
// Type: Inventor.SketchCircles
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

/// <summary>The SketchCircles object provides access to all the objects in a sketch and provides methods to create additional sketch circles. See the article in the overviews section.</summary>
[Guid("8006A038-ECC4-11D4-8DE9-0010B541CAA8")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface SketchCircles : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  SketchCircle this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new sketch circle at a specified location and radius.</summary>
  /// <param name="CenterPoint">
  ///     <summary>Input object that defines the center point. This can be either a SketchPoint or Point2d object. In the case where a SketchPoint object is input, the circle will be attached to the point.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Input Double that defines the radius of the circle in centimeters.</summary>
  /// </param>
  /// <returns />
  [DispId(83898369 /*0x05003001*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchCircle AddByCenterRadius([MarshalAs(UnmanagedType.IDispatch), In] object CenterPoint, [In] double Radius);

  /// <summary>Method that creates a new sketch circle passing through the three input points. The three points are any three points along the perimeter of the desired circle.</summary>
  /// <param name="PointOne">
  ///     <summary>Input that defines the first point along the circle.</summary>
  /// </param>
  /// <param name="PointTwo">
  ///     <summary>Input that defines the second point along the circle.</summary>
  /// </param>
  /// <param name="PointThree">
  ///     <summary>Input that defines the third point along the circle.</summary>
  /// </param>
  /// <returns />
  [DispId(83898370 /*0x05003002*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchCircle AddByThreePoints([MarshalAs(UnmanagedType.Interface), In] Point2d PointOne, [MarshalAs(UnmanagedType.Interface), In] Point2d PointTwo, [MarshalAs(UnmanagedType.Interface), In] Point2d PointThree);
}
