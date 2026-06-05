// Decompiled with JetBrains decompiler
// Type: Inventor.RevisionTables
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

/// <summary>The RevisionTables collection object represents all the revision history tables on a sheet and provides methods to create additional tables.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("DB2B25D3-66F3-47CC-9DBF-D6B7468EE76E")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface RevisionTables : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  RevisionTable this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new RevisionTable. The new created RevisionTable is returned.</summary>
  /// <param name="PlacementPoint">
  ///     <summary>Input Point2d object that specifies the placement point of the revision table on the sheet.</summary>
  /// </param>
  /// <returns />
  [DispId(117466369)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RevisionTable Add([MarshalAs(UnmanagedType.Interface), In] Point2d PlacementPoint);

  /// <summary>Creates a new RevisionTable object on the sheet.</summary>
  /// <param name="PlacementPoint">
  ///     <summary>Input Point2d object that specifies the placement point of the revision table on the sheet.</summary>
  /// </param>
  /// <param name="IsSheetScope">
  ///     <summary>Optional input Boolean that specifies the scope of the revision table - False indicates sheet scope and True indicates the entire drawing scope.</summary>
  /// </param>
  /// <param name="AutoIndex">
  ///     <summary>Optional input Boolean that specifies whether to automatically index revision rows. If set to False, the revision cells remain blank.  This value is ignored if a revision table of the same scope (drawing or sheet) has already been created.</summary>
  /// </param>
  /// <param name="AlphaIndex">
  ///     <summary>Optional input Boolean that specifies whether the automatic indexing should be alphanumeric or numeric. Numeric by default.  This value is ignored if AutoIndex is set to False or a revision table of the same scope (drawing or sheet) has already been created.</summary>
  /// </param>
  /// <param name="StartValue">
  ///     <summary>Optional input String that specifies the initial revision letter or number.  This value is ignored if AutoIndex is set to False or a revision table of the same scope (drawing or sheet) has already been created.</summary>
  /// </param>
  /// <param name="RevisionTableStyle">
  ///     <summary>Optional input RevisionTableStyle object that specifies the style to use for the table.  If not provided, the default style is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Optional input Layer object that specifies the layer to use for the revision table.  If not provided, the default layer is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117466370)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RevisionTable Add2(
    [MarshalAs(UnmanagedType.Interface), In] Point2d PlacementPoint,
    [In] bool IsSheetScope = false,
    [In] bool AutoIndex = true,
    [In] bool AlphaIndex = false,
    [MarshalAs(UnmanagedType.BStr), In] string StartValue = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object RevisionTableStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);
}
