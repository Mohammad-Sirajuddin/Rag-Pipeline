// Decompiled with JetBrains decompiler
// Type: Inventor.HoleTables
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

/// <summary>The HoleTables collection object represents all the hole tables on a sheet.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("8C0B72C6-CFC6-4B2D-8A89-1DE890D9F65B")]
[ComImport]
public interface HoleTables : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  HoleTable this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new hole table by including all holes in the input drawing view. Only those feature types specified in the input (or the default) hole table style will be included. The newly created HoleTable is returned.</summary>
  /// <param name="DrawingView">
  ///     <summary>Input DrawingView object that specifies the drawing view for which the hole table is to be created.</summary>
  /// </param>
  /// <param name="PlacementPoint">
  ///     <summary>Input Point2d object that specifies the position of the top left corner of the table on the sheet.</summary>
  /// </param>
  /// <param name="HoleTableStyle">
  ///     <summary>Optional input HoleTableStyle object that specifies the hole table style to use for the table. If not specified, the default style specified by the standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Optional input Layer object that specifies the layer to use for the table. If not specified, the default layer specified by the standard is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117469697)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HoleTable Add(
    [MarshalAs(UnmanagedType.Interface), In] DrawingView DrawingView,
    [MarshalAs(UnmanagedType.Interface), In] Point2d PlacementPoint,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object HoleTableStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);

  /// <summary>Method that creates a new hole table by including only the specified holes. The newly created HoleTable is returned.</summary>
  /// <param name="Holes">
  ///     <summary>Input ObjectCollection which specifies the holes to create the table with. The collection may contain DrawingCurve objects that represent hole features or circular extrude cuts, or Centermark objects (which include recovered punch centers). All the holes must belong to the same drawing view, else an error will occur.</summary>
  /// </param>
  /// <param name="PlacementPoint">
  ///     <summary>Input Point2d object that specifies the position of the top left corner of the table on the sheet.</summary>
  /// </param>
  /// <param name="HoleTableStyle">
  ///     <summary>Optional input HoleTableStyle object that specifies the hole table style to use for the table. If not specified, the default style specified by the standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Optional input Layer object that specifies the layer to use for the table. If not specified, the default layer specified by the standard is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117469698)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HoleTable AddSelected(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection Holes,
    [MarshalAs(UnmanagedType.Interface), In] Point2d PlacementPoint,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object HoleTableStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);

  /// <summary>Method that creates a new hole table by including only the holes that are of the specified type in the input drawing view. The newly created HoleTable is returned.</summary>
  /// <param name="DrawingView">
  ///     <summary>Input DrawingView object that specifies the drawing view for which the hole table is to be created.</summary>
  /// </param>
  /// <param name="PlacementPoint">
  ///     <summary>Input Point2d object that specifies the position of the top left corner of the table on the sheet.</summary>
  /// </param>
  /// <param name="IncludeDrilledHoleFeatures">
  ///     <summary>Input Boolean that specifies whether to include drilled hole features.</summary>
  /// </param>
  /// <param name="IncludeCounterBoreHoleFeatures">
  ///     <summary>Input Boolean that specifies whether to include counterbored hole features.</summary>
  /// </param>
  /// <param name="IncludeCounterSinkHoleFeatures">
  ///     <summary>Input Boolean that specifies whether to include countersunk hole features.</summary>
  /// </param>
  /// <param name="IncludeThreadedHoleFeatures">
  ///     <summary>Input Boolean that specifies whether to include threaded hole features.</summary>
  /// </param>
  /// <param name="IncludeCircularCuts">
  ///     <summary>Input Boolean that specifies whether to include circular extruded cuts. Circular cuts are recognized only as drilled thru or drilled blind holes, and do not include mid-plane extrusions.</summary>
  /// </param>
  /// <param name="IncludeCentermarks">
  ///     <summary>Input Boolean that specifies whether to include center marks. Center marks with visibility turned off are not included in the hole table.</summary>
  /// </param>
  /// <param name="IncludeRecoveredPunchCenters">
  ///     <summary>Input Boolean that specifies whether to include recovered punch center marks. Punch center marks with visibility turned off are not included in the hole table.</summary>
  /// </param>
  /// <param name="HoleTableStyle">
  ///     <summary>Optional input HoleTableStyle object that specifies the hole table style to use for the table. If not specified, the default style specified by the standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Optional input Layer object that specifies the layer to use for the table. If not specified, the default layer specified by the standard is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117469699)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HoleTable AddByFeatureType(
    [MarshalAs(UnmanagedType.Interface), In] DrawingView DrawingView,
    [MarshalAs(UnmanagedType.Interface), In] Point2d PlacementPoint,
    [In] bool IncludeDrilledHoleFeatures,
    [In] bool IncludeCounterBoreHoleFeatures,
    [In] bool IncludeCounterSinkHoleFeatures,
    [In] bool IncludeThreadedHoleFeatures,
    [In] bool IncludeCircularCuts,
    [In] bool IncludeCentermarks,
    [In] bool IncludeRecoveredPunchCenters,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object HoleTableStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);
}
