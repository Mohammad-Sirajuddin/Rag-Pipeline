// Decompiled with JetBrains decompiler
// Type: Inventor.OrdinateDimensionSets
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

/// <summary>The OrdinateDimensionSets collection object provides access to all of the ordinate dimension sets on the sheet.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("ACC86380-BE3B-48F1-A3D0-91E6ED2E2A82")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface OrdinateDimensionSets : IEnumerable
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  OrdinateDimensionSet this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates an ordinate dimension set and returns the newly created OrdinateDimensionSet object.</summary>
  /// <param name="GeometryIntents">
  ///                 <summary>Input ObjectCollection containing GeometryIntent objects. The GeometryIntent objects specify the geometries to use for the dimension. The first geometry in the collection is assumed to be the origin.
  /// A GeometryIntent object can be created using the Sheet.CreateGeometryIntent method.</summary>
  ///             </param>
  /// <param name="PlacementPoint">
  ///     <summary>Input Point2d object that specifies the placement point of the dimension set on the sheet.</summary>
  /// </param>
  /// <param name="DimensionType">
  ///     <summary>' Input DimensionTypeEnum that specifies the dimension type. Valid values kHorizontalDimensionType, kVerticalDimensionType and kAlignedDimensionType. See Remarks.</summary>
  /// </param>
  /// <param name="DimensionStyle">
  ///     <summary>Optional input DimensionStyle object that specifies the dimension style to use for the dimension. If not specified, the style defined by the active standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Optional input Layer object that specifies the layer to use for the dimension. If not specified, the layer defined by the active standard is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117489153)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  OrdinateDimensionSet Add(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection GeometryIntents,
    [MarshalAs(UnmanagedType.Interface), In] Point2d PlacementPoint,
    [In] DimensionTypeEnum DimensionType,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DimensionStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);
}
