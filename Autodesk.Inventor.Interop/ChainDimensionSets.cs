// Decompiled with JetBrains decompiler
// Type: Inventor.ChainDimensionSets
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

/// <summary>The ChainDimensionSets collection object provides access to all of the chain dimension sets on the sheet.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("C9D63CDD-B82A-4CD9-82EB-CE937569197E")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface ChainDimensionSets : IEnumerable
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  ChainDimensionSet this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that creates a chain dimension set using the specified geometries. Returns the newly created ChainDimensionSets object.</summary>
  /// <param name="GeometryIntents">
  ///     <summary>Input ObjectCollection containing GeometryIntent objects. The GeometryIntent objects specify the geometries to use for the dimension set. A GeometryIntent object can be created using the Sheet.CreateGeometryIntent method.</summary>
  /// </param>
  /// <param name="PlacementPoint">
  ///     <summary>Input Point2d object that specifies the placement point of the dimension set on the sheet.</summary>
  /// </param>
  /// <param name="DimensionType">
  ///     <summary>Input DimensionTypeEnum that specifies the dimension type. Valid values kHorizontalDimensionType, kVerticalDimensionType and kAlignedDimensionType. The value kAlignedDimensionType can be specified only if the first geometry specified in the input GeometryIntents collection represents a line which is not parallel to the x or y axes of the sheet. If kAlignedDimensionType is specified, the placement point decides the orientation of the dimension set.</summary>
  /// </param>
  /// <param name="DimensionStyle">
  ///     <summary>Optional input DimensionStyle object that specifies the dimension style to use for the dimension. If not specified, the style defined by the active standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Optional input Layer object that specifies the layer to use for the dimension. If not specified, the layer defined by the active standard is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117492993)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ChainDimensionSet Add(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection GeometryIntents,
    [MarshalAs(UnmanagedType.Interface), In] Point2d PlacementPoint,
    [In] DimensionTypeEnum DimensionType,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DimensionStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);

  /// <summary>Method that creates a chain dimension set based on the specified base dimension and using specified additional geometry. Returns the newly created ChainDimensionSet object.</summary>
  /// <param name="Dimensions">
  ///     <summary />
  /// </param>
  /// <param name="GeometryIntents">
  ///     <summary>Input ObjectCollection containing GeometryIntent objects. The GeometryIntent objects specify the geometries to use for the dimension set. A GeometryIntent object can be created using the Sheet.CreateGeometryIntent method.</summary>
  /// </param>
  /// <param name="DimensionStyle">
  ///     <summary>Optional input DimensionStyle object that specifies the dimension style to use for the dimension. If not specified, the style defined by the active standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Optional input Layer object that specifies the layer to use for the dimension. If not specified, the layer defined by the active standard is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117492994)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ChainDimensionSet AddUsingBaseDimension(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection Dimensions,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection GeometryIntents,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DimensionStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);
}
