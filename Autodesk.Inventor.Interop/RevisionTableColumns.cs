// Decompiled with JetBrains decompiler
// Type: Inventor.RevisionTableColumns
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

/// <summary>This collection object represents the column objects in a revision table.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("CBC02A91-4346-4459-8A47-C845B0A4051F")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface RevisionTableColumns : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  RevisionTableColumn this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new revision table column based on a property.</summary>
  /// <param name="PropertyType">
  ///     <summary>Input RevisionTablePropertyEnum that specifies the property type to associate with the column.  Valid values are kRevisionTableFileProperty, kRevisionTableCustomProperty, kRevisionTableDateProperty, kRevisionTableSheetProperty, kRevisionTableZoneProperty, kRevisionTableZoneSheetPropertyand kRevisionTableLtrProperty.  If kRevisionTableFileProperty is specified, the PropertySetId and PropertyIdentifier arguments are required.  If kRevisionTableCustomProperty is specified, the PropertyIdentifier argument is required.</summary>
  /// </param>
  /// <param name="PropertySetId">
  ///     <summary>Optional input String that specifies the internal name of the property set that contains the property. This is the FMTID associated with the property set.  This argument is ignored if the input PropertyType is not kRevisionTableFileProperty.</summary>
  /// </param>
  /// <param name="PropertyIdentifier">
  ///     <summary>Optional input Variant that identifies a property.  This could either be a Long value that specifies the PropId of a property within the specified property set or the name of a property.  Typically, a PropId should be specified when the input PropertyType is kRevisionTableFileProperty and a name should be specified when the input PropertyType is kRevisionTableCustomProperty.</summary>
  /// </param>
  /// <param name="TargetIndex">
  ///     <summary>Optional input Long that specifies the existing column next to which the new column will be inserted.  The valid range of values is 0 to the number of existing columns in the table.  A value of 0 will put the row at the end.  If not specified, a default value of 0 is used, indicating that the column will be added at the end.</summary>
  /// </param>
  /// <param name="InsertBefore">
  ///     <summary>Optional input Boolean indicating if the column should be inserted before or after the target index.  If not specified, a default value of True is used.  This argument is ignored if the value of TargetIndex is 0.</summary>
  /// </param>
  /// <returns />
  [DispId(117466881)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RevisionTableColumn Add(
    [In] RevisionTablePropertyEnum PropertyType,
    [MarshalAs(UnmanagedType.BStr), In] string PropertySetId = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object PropertyIdentifier,
    [In] int TargetIndex = 0,
    [In] bool InsertBefore = true);
}
