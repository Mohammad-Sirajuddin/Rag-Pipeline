// Decompiled with JetBrains decompiler
// Type: Inventor.SketchArcs3D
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

/// <summary>The SketchArcs3D object provides access to all the sketch arcs ( objects, including bends) in a 3D sketch and provides methods to create additional bends. See the article in the overviews section.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("4AF3870E-AB8B-4567-94B5-C1850D292111")]
[ComImport]
public interface SketchArcs3D : IEnumerable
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
  SketchArc3D this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new bend feature based on the two input lines.</summary>
  /// <param name="LineOne">
  ///     <summary>Input 3D sketch line. Note that LineOne and LineTwo should be constrained end to end.</summary>
  /// </param>
  /// <param name="LineTwo">
  ///     <summary>Input 3D sketch line. Note that LineOne and LineTwo should be constrained end to end.</summary>
  /// </param>
  /// <param name="BendRadius">
  ///     <summary>Optional input variant that defines the radius of the bend. If not supplied the auto bend radius defined in the document options is used. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(83938561)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchArc3D AddAsBend([MarshalAs(UnmanagedType.Interface), In] SketchLine3D LineOne, [MarshalAs(UnmanagedType.Interface), In] SketchLine3D LineTwo, [MarshalAs(UnmanagedType.Struct), In, Optional] object BendRadius);

  /// <summary>Method that creates a new sketch arc defined by a center point and two points defining the start and end. Method that creates a new sketch arc defined by a center point and two points defining the start and end.</summary>
  /// <param name="CenterPoint">
  ///     <summary>Input object that defines the center point. This can currently only be a Point object.</summary>
  /// </param>
  /// <param name="StartPoint">
  ///     <summary>Input object that defines the start point. This can be either a SketchPoint3D or Point object. In the case where a SketchPoint3D object is input, the start point of the arc will be attached to the sketch point.</summary>
  /// </param>
  /// <param name="EndPoint">
  ///     <summary>Input object that defines the end point. This can be either a SketchPoint3D or Point object. In the case where a SketchPoint3D object is input and the point lies on the arc, the end point of the arc will be attached to the sketch point.</summary>
  /// </param>
  /// <param name="Normal">
  ///     <summary>Optional input UnitVector that defines the normal direction for the arc. This is only required when the start, center and end points are collinear (i.e. the arc is a semi-circle). In other cases, the normal need not be provided, but if it is, it needs to be consistent with the input points.</summary>
  /// </param>
  /// <param name="CounterClockwise">
  ///     <summary>Optional input Boolean that defines whether the arc sweeps in a clockwise or counterclockwise direction between the start and end points. The default value is True which indicates a counterclockwise sweep direction.</summary>
  /// </param>
  /// <returns />
  [DispId(83938562)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchArc3D AddByCenterStartEndPoint(
    [MarshalAs(UnmanagedType.IDispatch), In] object CenterPoint,
    [MarshalAs(UnmanagedType.IDispatch), In] object StartPoint,
    [MarshalAs(UnmanagedType.IDispatch), In] object EndPoint,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Normal,
    [In] bool CounterClockwise = false);

  /// <summary>Method that creates a new sketch arc using the input point and angles.</summary>
  /// <param name="CenterPoint">
  ///     <summary>Input object that defines the center point. This can currently only be a Point object.</summary>
  /// </param>
  /// <param name="Normal">
  ///     <summary>Input UnitVector that defines the normal direction for the arc.</summary>
  /// </param>
  /// <param name="ReferenceVector">
  ///     <summary>Input UnitVector that defines the reference vector. The ReferenceVector is the direction that is used to measure the start and the end angles of the arc. In other words, the ReferenceVector represents the zero angle and the start and end angles are measure with respect to this vector.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Input Double that defines the radius of the arc in centimeters.</summary>
  /// </param>
  /// <param name="StartAngle">
  ///     <summary>Input Double that defines the start angle in radians. The start angle is defined with respect to the sketch x-axis.</summary>
  /// </param>
  /// <param name="SweepAngle">
  ///     <summary>Input Double that defines the sweep angle in radians. The sweep is in a counter-clockwise direction from the start.</summary>
  /// </param>
  /// <returns />
  [DispId(83938563)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchArc3D AddByCenterStartSweepAngle(
    [MarshalAs(UnmanagedType.IDispatch), In] object CenterPoint,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector Normal,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector ReferenceVector,
    [In] double Radius,
    [In] double StartAngle,
    [In] double SweepAngle);

  /// <summary>Method that creates a new sketch arc that passes through the three input points. All the points must lie on the same plane.</summary>
  /// <param name="StartPoint">
  ///     <summary>Input object that defines the start point. This can be either a SketchPoint3D or Point object. In the case where a SketchPoint3D object is input, that start point of the arc will be attached to the sketch point.</summary>
  /// </param>
  /// <param name="MidPoint">
  ///     <summary>Input Point object that defines a point along the arc.</summary>
  /// </param>
  /// <param name="EndPoint">
  ///     <summary>Input object that defines the end point. This can be either a SketchPoint3D or Point object. In the case where a SketchPoint3D object is input, that end point of the arc will be attached to the sketch point.</summary>
  /// </param>
  /// <returns />
  [DispId(83938564)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchArc3D AddByThreePoints([MarshalAs(UnmanagedType.IDispatch), In] object StartPoint, [MarshalAs(UnmanagedType.IDispatch), In] object MidPoint, [MarshalAs(UnmanagedType.IDispatch), In] object EndPoint);
}
