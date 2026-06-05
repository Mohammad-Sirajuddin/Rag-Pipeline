// Decompiled with JetBrains decompiler
// Type: Inventor.SketchArcs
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

/// <summary>The SketchArcs object provides access to all the objects in a sketch and provides methods to create additional sketch arcs. See the article in the overviews section.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("8006A032-ECC4-11D4-8DE9-0010B541CAA8")]
[ComImport]
public interface SketchArcs : IEnumerable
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
  SketchArc this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new sketch arc defined by a center point and two points defining the start and end. The input points can be a combination of existing sketch points or Point2d objects. In the case where a sketch points is input, the arc will be attached to the sketch point. The sweep direction of the arc from the start to end point is determined by the CounterClockwise argument. The radius of the arc is determined by the start point. If the input for the start point is a sketch point, the arc will be tied to the sketch point. The second point, whether it is a sketch point or coordinate point defines the sweep of the arc. In the case where a sketch point is input and it is on the arc, the arc will be tied to the sketch point.</summary>
  /// <param name="CenterPoint">
  ///     <summary>Input object that defines the center point. This can be either a SketchPoint or Point2d object. In the case where a SketchPoint object is input, the center point of the arc will be attached to the sketch point.</summary>
  /// </param>
  /// <param name="StartPoint">
  ///     <summary>Input object that defines the start point. This can be either a SketchPoint or Point2d object. In the case where a SketchPoint object is input, the start point of the arc will be attached to the sketch point.</summary>
  /// </param>
  /// <param name="EndPoint">
  ///     <summary>Input object that defines the end point. This can be either a SketchPoint or Point2d object. In the case where a SketchPoint object is input and the point lies on the arc, the end point of the arc will be attached to the sketch point.</summary>
  /// </param>
  /// <param name="CounterClockwise">
  ///     <summary>Optional input Boolean that defines whether the arc sweeps in a clockwise or counterclockwise direction between the start and end points. The default value is True which indicates a counterclockwise sweep direction.</summary>
  /// </param>
  /// <returns />
  [DispId(83897345)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchArc AddByCenterStartEndPoint(
    [MarshalAs(UnmanagedType.IDispatch), In] object CenterPoint,
    [MarshalAs(UnmanagedType.IDispatch), In] object StartPoint,
    [MarshalAs(UnmanagedType.IDispatch), In] object EndPoint,
    [In] bool CounterClockwise = true);

  /// <summary>Method that creates a new sketch arc using the input point and angles.</summary>
  /// <param name="CenterPoint">
  ///     <summary>Input object that defines the center point. This can be either a SketchPoint or Point2d object. In the case where a SketchPoint object is input, the center point of the arc will be attached to the sketch point.</summary>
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
  [DispId(83897346)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchArc AddByCenterStartSweepAngle(
    [MarshalAs(UnmanagedType.IDispatch), In] object CenterPoint,
    [In] double Radius,
    [In] double StartAngle,
    [In] double SweepAngle);

  /// <summary>Method that creates a new sketch arc that passes through the three input points.</summary>
  /// <param name="StartPoint">
  ///     <summary>Input object that defines the start point. This can be either a SketchPoint or Point2d object. In the case where a SketchPoint object is input, that start point of the arc will be attached to the sketch point.</summary>
  /// </param>
  /// <param name="MidPoint">
  ///     <summary>Input Point2d object that defines a point along the arc.</summary>
  /// </param>
  /// <param name="EndPoint">
  ///     <summary>Input object that defines the end point. This can be either a SketchPoint or Point2d object. In the case where a SketchPoint object is input, that end point of the arc will be attached to the sketch point.</summary>
  /// </param>
  /// <returns />
  [DispId(83897347)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchArc AddByThreePoints([MarshalAs(UnmanagedType.IDispatch), In] object StartPoint, [MarshalAs(UnmanagedType.Interface), In] Point2d MidPoint, [MarshalAs(UnmanagedType.IDispatch), In] object EndPoint);

  /// <summary>Method that creates a new sketch arc as a fillet between two sketch entities.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input sketch entity.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input sketch entity.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Input double that defines the radius of the arc in centimeters.</summary>
  /// </param>
  /// <param name="PointOnEntityOne">
  ///     <summary>Input that defines the point on the first entity on which to start the SketchArc.</summary>
  /// </param>
  /// <param name="PointOnEntityTwo">
  ///     <summary>Input that defines the point on the second entity on which to end the SketchArc.</summary>
  /// </param>
  /// <returns />
  [DispId(83897348)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchArc AddByFillet(
    [MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityOne,
    [MarshalAs(UnmanagedType.Interface), In] SketchEntity EntityTwo,
    [MarshalAs(UnmanagedType.Struct), In] object Radius,
    [MarshalAs(UnmanagedType.Interface), In] Point2d PointOnEntityOne,
    [MarshalAs(UnmanagedType.Interface), In] Point2d PointOnEntityTwo);
}
