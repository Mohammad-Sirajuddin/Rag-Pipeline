// Decompiled with JetBrains decompiler
// Type: Inventor.Centerlines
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

/// <summary>The Centerlines collection object provides access to all the centerlines on a sheet.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("3DC9DC2A-8A78-43BE-BDB5-E6F1162980BB")]
[ComImport]
public interface Centerlines : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  Centerline this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new centerline. The centerline created with this method is kRegularCenterline type.</summary>
  /// <param name="CenterEntities">
  ///     <summary>Input ObjectCollection object that contains the set of entities that define the points the centerline passes through. Valid objects for input are GeometryIntent objects that reference circular or elliptical drawing curves, GeometryIntent objects that reference the end or midpoint of linear drawing curves, and center marks. Providing two points will result in a linear centerline. Providing three points will result in a circular centerline. Providing more than three points will result in a linear or a circular centerline depending on whether all of the input points lie on a circle.</summary>
  /// </param>
  /// <param name="CentermarkStyle">
  ///     <summary>Object that specifies the center mark style to use for the centerline. If not specified, the style defined by the active standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Object that specifies the layer to use for the centerline. If not specified, the layer defined by the active standard is used.</summary>
  /// </param>
  /// <param name="Closed">
  ///     <summary>Input Boolean that is only used in the case of a circular centerline. This indicates if it should be closed or not.</summary>
  /// </param>
  /// <returns />
  [DispId(117479425)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Centerline Add(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection CenterEntities,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object CentermarkStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer,
    [In] bool Closed = false);

  /// <summary>Method that creates a new bisector centerline. The centerline created with this method is kBisectorCenterline type.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input GeometryIntent that defines the first entity to bisect. This can be a line or a circular entity.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input GeometryIntent that defines the second entity to bisect. If the first entity was a line then this must also be a line. If the first entity was a circular entity then this must be a circular entity that is concentric to the first entity.</summary>
  /// </param>
  /// <param name="CentermarkStyle">
  ///     <summary>Object that specifies the center mark style to use for the centerline. If not specified, the style defined by the active standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Object that specifies the layer to use for the centerline. If not specified, the layer defined by the active standard is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117479426)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Centerline AddBisector(
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent EntityOne,
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent EntityTwo,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object CentermarkStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);

  /// <summary>Method that creates a center line that represents the work feature within the drawing view.</summary>
  /// <param name="WorkFeature">
  ///                 <summary>Specifies the work feature to create the center line for. This can be a WorkAxis or WorkPlane object. In the case of a WorkPlane object, the work plane must be oriented so it is perpendicular to the plane of the sheet, (only the edge of the work plane is visible within that view). If an work plane is provided that does not meet this criteria the method will fail.
  /// When working with an assembly the input WorkAxis or WorkPlane must always be with respect to the top-level. This means that work points or axes that exist within the parts or sub-assemblies must be represented by WorkAxisProxy or WorkPlaneProxy objects.</summary>
  ///             </param>
  /// <param name="DrawingView">
  ///     <summary>Specifies the drawing view to create the centerline within.</summary>
  /// </param>
  /// <param name="CentermarkStyle">
  ///     <summary>Object that specifies the center mark style to use for the centerline. If not specified, the style defined by the active standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Object that specifies the layer to use for the centerline. If not specified, the layer defined by the active standard is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117479427)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Centerline AddByWorkFeature(
    [MarshalAs(UnmanagedType.IDispatch), In] object WorkFeature,
    [MarshalAs(UnmanagedType.Interface), In] DrawingView DrawingView,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object CentermarkStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);

  /// <summary>Method that creates a new centerline pattern. The centerline created with this method is kCenteredPatternCenterline type.</summary>
  /// <param name="PatternCenter">
  ///     <summary>Input GeometryIntent that defines the a circular or elliptical drawing curve that defines the center of the pattern.</summary>
  /// </param>
  /// <param name="CenterEntities">
  ///     <summary>Input ObjectCollection object that contains the set of entities that define the points the centerline passes through. Valid objects for input are GeometryIntent objects that reference circular or elliptical drawing curves, and center marks.</summary>
  /// </param>
  /// <param name="CentermarkStyle">
  ///     <summary>Object that specifies the center mark style to use for the centerline. If not specified, the style defined by the active standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Object that specifies the layer to use for the centerline. If not specified, the layer defined by the active standard is used.</summary>
  /// </param>
  /// <param name="Closed">
  ///     <summary>Input Boolean that indicates if the centerline should be closed or not.</summary>
  /// </param>
  /// <returns />
  [DispId(117479428)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Centerline AddCenteredPattern(
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent PatternCenter,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection CenterEntities,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object CentermarkStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer,
    [In] bool Closed = false);
}
