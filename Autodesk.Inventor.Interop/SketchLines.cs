// Decompiled with JetBrains decompiler
// Type: Inventor.SketchLines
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

/// <summary>The SketchLines object provides access to all of the objects in a sketch and provides methods to create additional sketch lines. See the article in the overviews section.</summary>
[Guid("8006A018-ECC4-11D4-8DE9-0010B541CAA8")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface SketchLines : IEnumerable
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
  SketchLine this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new sketch line based on the two input points. The new sketch line is returned.</summary>
  /// <param name="StartPoint">
  ///     <summary>Input object that defines the start point of the line. This can be either a Point2d object defining an x-y point in space, or an existing SketchPoint object. If an existing sketch point is input, that point becomes the line's start point.</summary>
  /// </param>
  /// <param name="EndPoint">
  ///     <summary>Input object that defines the end point of the line. This can be either a Point2d object defining an x-y point in space, or an existing SketchPoint object. If an existing sketch point is input, that point becomes the line's end point.</summary>
  /// </param>
  /// <returns />
  [DispId(83896321)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchLine AddByTwoPoints([MarshalAs(UnmanagedType.IDispatch), In] object StartPoint, [MarshalAs(UnmanagedType.IDispatch), In] object EndPoint);

  /// <summary>Method that creates four lines to represent a rectangle where the diagonal corners of the rectangle are defined by the two input points and the rectangle is aligned with the sketch X and Y axes. The four new sketch lines are returned in an SketchEntitiesEnumerator object.</summary>
  /// <param name="CornerPointOne">
  ///     <summary>Input object that defines a corner of the rectangle. This can be a SketchPoint or a Point2d object. If an existing sketch point is input, the lines become connected to that point and the point becomes the corner point of the rectangle.</summary>
  /// </param>
  /// <param name="CornerPointTwo">
  ///     <summary>Input object that defines the diagonal corner of the rectangle. This can be a SketchPoint or a Point2d object. If an existing sketch point is input, the lines become connected to that point and the point becomes the corner point of the rectangle.</summary>
  /// </param>
  /// <returns />
  [DispId(83896322)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchEntitiesEnumerator AddAsTwoPointRectangle([MarshalAs(UnmanagedType.IDispatch), In] object CornerPointOne, [MarshalAs(UnmanagedType.IDispatch), In] object CornerPointTwo);

  /// <summary>Method that creates four lines to represent a rectangle where the base of the rectangle is defined by two points and the height is defined by a third point. The input points for the base can be either Point2d objects defining an X-Y point in space, or an existing SketchPoint object.</summary>
  /// <param name="BasePointOne">
  ///     <summary>Input object that defines the first base point of the rectangle. Either a SketchPoint or Point2d object can be used. If an existing sketch point is input, that lines become connected to the point.</summary>
  /// </param>
  /// <param name="BasePointTwo">
  ///     <summary>Input object that defines the second base point of the rectangle. Either a SketchPoint or Point2d object can be used. If an existing sketch point is input, the lines become connected to the point.</summary>
  /// </param>
  /// <param name="HeightPoint">
  ///     <summary>Input Point2d object that defines the height of the rectangle. The point can be anywhere in space and the height of the rectangle is computed by finding the shortest distance of this point to an infinite line defined by the two base points.</summary>
  /// </param>
  /// <returns />
  [DispId(83896323)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchEntitiesEnumerator AddAsThreePointRectangle(
    [MarshalAs(UnmanagedType.IDispatch), In] object BasePointOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object BasePointTwo,
    [MarshalAs(UnmanagedType.Interface), In] Point2d HeightPoint);

  /// <summary>Method that creates four lines to represent a rectangle where the center of the rectangle is defined by a point and the corner of the rectangle is defined by the second point and the rectangle is aligned with the sketch x and y axes.&amp;nbsp;The input points can be either Point2d objects defining an x-y point in space, or an existing SketchPoint object.&amp;nbsp;If an existing sketch point is input, the lines will become connected to that point.&amp;nbsp;The created sketch lines are returned in a SketchEntitiesEnumerator object.&amp;nbsp;This includes the four lines representing the rectangle and the two internal construction lines.</summary>
  /// <param name="CenterPoint">
  ///     <summary>Input object that specifies the center of the rectangle. This can either be a SketchPoint or a Point2d object.</summary>
  /// </param>
  /// <param name="CornerPoint">
  ///     <summary>Input object that specifies a corner of the rectangle. This can either be a SketchPoint or a Point2d object.</summary>
  /// </param>
  /// <returns />
  [DispId(83896325)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchEntitiesEnumerator AddAsTwoPointCenteredRectangle([MarshalAs(UnmanagedType.IDispatch), In] object CenterPoint, [MarshalAs(UnmanagedType.IDispatch), In] object CornerPoint);

  /// <summary>Method that creates four lines to represent a rectangle where the center of the rectangle is defined by a point, the length and orientation is defined by a second point, and the width defined by a third point.</summary>
  /// <param name="CenterPoint">
  ///     <summary>Input object that specifies the center of the rectangle. This can either be a SketchPoint or a Point2d object.</summary>
  /// </param>
  /// <param name="EdgePoint">
  ///     <summary>Input object that specifies a point on the edge of the rectangle that defines the orientation and length of the rectangle.</summary>
  /// </param>
  /// <param name="WidthPoint">
  ///     <summary>Input Point2d that defines the width of the rectangle.</summary>
  /// </param>
  /// <returns />
  [DispId(83896326)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchEntitiesEnumerator AddAsThreePointCenteredRectangle(
    [MarshalAs(UnmanagedType.IDispatch), In] object CenterPoint,
    [MarshalAs(UnmanagedType.IDispatch), In] object EdgePoint,
    [MarshalAs(UnmanagedType.Interface), In] Point2d WidthPoint);

  /// <summary>Method that creates a polygon with up to 120 sides. The sketch lines representing the polygon are returned.</summary>
  /// <param name="NumberOfSides">
  ///     <summary>Input Long that specifies the number of sides of the polygon. If a value lesser than 3 or greater than 120 is provided, the method returns an error.</summary>
  /// </param>
  /// <param name="CenterPoint">
  ///     <summary>Input object that specifies the center of the polygon. This can either be a SketchPoint or a Point2d object.</summary>
  /// </param>
  /// <param name="CircumferencePoint">
  ///     <summary>Input object that specifies a point on the circumference of the circle that inscribes or circumscribes the polygon. This can either be a SketchPoint or a Point2d object.</summary>
  /// </param>
  /// <param name="Inscribed">
  ///     <summary>Input Boolean that specifies whether the specified CircumferencePoint is on a circle that inscribes or circumscribes the polygon.</summary>
  /// </param>
  /// <returns />
  [DispId(83896324)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchEntitiesEnumerator AddAsPolygon(
    [In] int NumberOfSides,
    [MarshalAs(UnmanagedType.IDispatch), In] object CenterPoint,
    [MarshalAs(UnmanagedType.IDispatch), In] object CircumferencePoint,
    [In] bool Inscribed);
}
