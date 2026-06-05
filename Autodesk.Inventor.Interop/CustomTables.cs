// Decompiled with JetBrains decompiler
// Type: Inventor.CustomTables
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

/// <summary>The CustomTables object contains the collection of objects for a given Sheet. See the Custom Tables overview for more information.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("2A6C1D0D-FAF8-4A31-A9FB-39761F36F814")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface CustomTables : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  CustomTable this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new CustomTable. The new created CustomTable is returned.</summary>
  /// <param name="Title">
  ///     <summary>String that specifies the title (or the header) of the table.</summary>
  /// </param>
  /// <param name="PlacementPoint">
  ///     <summary>Input Point2d object that defines the placement point of the table.</summary>
  /// </param>
  /// <param name="NumberOfColumns">
  ///     <summary>Input Long that specifies the number of columns in the table.</summary>
  /// </param>
  /// <param name="NumberOfRows">
  ///     <summary>Input Long that specifies the number of rows in the table.</summary>
  /// </param>
  /// <param name="ColumnTitles">
  ///     <summary>Array of Strings that specifies the titles of the columns. The number of strings should be equal to the number of columns, else an error will occur.</summary>
  /// </param>
  /// <param name="Contents">
  ///     <summary>Optional input String array that specifies the contents of the table. The number of Strings must match the number of cells in the table, else an error will occur. This array of String is used to sequentially populate each row of the table.</summary>
  /// </param>
  /// <param name="ColumnWidths">
  ///     <summary>Optional input array of Doubles that specifies the width of the columns. The number of doubles specified must be equal to the number of columns, else an error will occur. If not specified, a default value is used.</summary>
  /// </param>
  /// <param name="RowHeights">
  ///     <summary>Optional input array of Doubles that specifies the height of the rows. The number of doubles specified must be equal to the number of rows, else an error will occur. If not specified, a default value is used.</summary>
  /// </param>
  /// <param name="MoreInfo">
  ///     <summary>Optional input NameValueMap that specifies additional information for the table creation. This argument is currently ignored.</summary>
  /// </param>
  /// <returns />
  [DispId(117460993 /*0x07005001*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CustomTable Add(
    [MarshalAs(UnmanagedType.BStr), In] string Title,
    [MarshalAs(UnmanagedType.Interface), In] Point2d PlacementPoint,
    [In] int NumberOfColumns,
    [In] int NumberOfRows,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In, Out] ref string[] ColumnTitles,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Contents,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ColumnWidths,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object RowHeights,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object MoreInfo);

  /// <summary>Method that creates a TableFormat object.</summary>
  /// <returns />
  [DispId(117460994 /*0x07005002*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TableFormat CreateTableFormat();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(117460995 /*0x07005003*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CustomTable AddBendTable(
    [MarshalAs(UnmanagedType.BStr), In] string SheetMetalFileName,
    [MarshalAs(UnmanagedType.Interface), In] Point2d PlacementPoint,
    [MarshalAs(UnmanagedType.BStr), In] string Title = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Columns,
    [In] bool BendIDNumericFormat = true,
    [MarshalAs(UnmanagedType.BStr), In] string BendIDPrefix = "");

  /// <summary>Method that creates a new bend table. The newly created CustomTable is returned.</summary>
  /// <param name="SheetMetalFileName">
  ///     <summary>Input String that specifies the full file name of the sheet metal file or the DrawingView object to create the bend table from.  The input file name or DrawingView object must be that of a sheet metal file with at least one flat pattern created in it, else an error will occur.</summary>
  /// </param>
  /// <param name="PlacementPoint">
  ///     <summary>Input Point2d object that defines the placement point of the table on the sheet.</summary>
  /// </param>
  /// <param name="Options">
  ///                 <summary>Optional input NameValueMap that specifies more options to create the bend table. Valid options are:
  /// 
  /// Name = “Title”. Value = String that specifies the title (or the header) of the table.
  /// 
  /// Name = “Columns”. Value = Array of Strings that specifies the columns of the bend table.  The strings can be any or all of the following in any order: “BEND ID”, “BEND DIRECTION”, “BEND ANGLE”, “BEND RADIUS”，“BEND ALT RADIUS”  and “ BEND KFACTOR”.  If not specified, the default columns “BEND ID”, “BEND DIRECTION”, “BEND ANGLE” and “BEND RADIUS” are created.
  /// 
  /// Name = “BendIDNumericFormat”. Value = Boolean that specifies whether the format of the Bend ID is alphabetic or numeric.  If not specified, a value of True is used indicating that numeric format will be used.
  /// 
  /// Name = “BendIDPrefix”. Value = String that specifies a prefix for the Bend IDs.</summary>
  ///             </param>
  /// <returns />
  [DispId(117460999 /*0x07005007*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CustomTable AddBendTableWithOptions(
    [MarshalAs(UnmanagedType.BStr), In] string SheetMetalFileName,
    [MarshalAs(UnmanagedType.Interface), In] Point2d PlacementPoint,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);

  /// <summary>Method that creates a new configuration (iPart/iAssembly) table. The newly created CustomTable is returned.</summary>
  /// <param name="ConfigurationFileName">
  ///     <summary>Input String that specifies the full file name of the configuration file to create the configuration table from. The file can be an iPart, an iAssembly, or a Presentation file which contains views of an iPart or an iAssembly.</summary>
  /// </param>
  /// <param name="PlacementPoint">
  ///     <summary>Input Point2d object that defines the placement point of the table on the sheet.</summary>
  /// </param>
  /// <param name="Title">
  ///     <summary>Optional input String that specifies the title (or the header) of the table.</summary>
  /// </param>
  /// <param name="Columns">
  ///     <summary>Optional input array of Strings that specifies the columns of the configuration table. The strings specified must be the headings of the columns from the iPart or the iAssembly (obtained using iPartTableColumn.Heading or iAssemblyTableColumn.Heading properties). If not specified, only the 'Member' column is used to create the table.</summary>
  /// </param>
  /// <returns />
  [DispId(117460996 /*0x07005004*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CustomTable AddConfigurationTable(
    [MarshalAs(UnmanagedType.BStr), In] string ConfigurationFileName,
    [MarshalAs(UnmanagedType.Interface), In] Point2d PlacementPoint,
    [MarshalAs(UnmanagedType.BStr), In] string Title = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Columns);

  /// <summary>Method that creates a new custom table based on an excel file. The newly created CustomTable is returned.</summary>
  /// <param name="ExcelFileName">
  ///     <summary>Input String that specifies the full file name of the excel file.</summary>
  /// </param>
  /// <param name="PlacementPoint">
  ///     <summary>Input Point2d object that defines the placement point of the table on the sheet.</summary>
  /// </param>
  /// <param name="Title">
  ///     <summary>Optional input String that specifies the title (or the header) of the table.</summary>
  /// </param>
  /// <param name="StartCell">
  ///     <summary>Optional input String that specifies the start cell of the data in the excel file. If not specified, the cell 'A2' is used as the start cell.</summary>
  /// </param>
  /// <param name="ColumnHeaderRow">
  ///     <summary>Optional input Long that specifies the header row in the excel file. If not specified, the first row in the excel file is assumed to be the header row.</summary>
  /// </param>
  /// <returns />
  [DispId(117460997 /*0x07005005*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CustomTable AddExcelTable(
    [MarshalAs(UnmanagedType.BStr), In] string ExcelFileName,
    [MarshalAs(UnmanagedType.Interface), In] Point2d PlacementPoint,
    [MarshalAs(UnmanagedType.BStr), In] string Title = "",
    [MarshalAs(UnmanagedType.BStr), In] string StartCell = "A2",
    [In] int ColumnHeaderRow = 1);

  /// <summary>Method that creates a new custom table based on a CSV (comma delimited) file. The newly created CustomTable is returned.</summary>
  /// <param name="CSVFileName">
  ///     <summary>Input String that specifies the full file name of the CSV (comma delimited) file.</summary>
  /// </param>
  /// <param name="PlacementPoint">
  ///     <summary>Input Point2d object that defines the placement point of the table on the sheet.</summary>
  /// </param>
  /// <param name="Title">
  ///     <summary>Optional input String that specifies the title (or the header) of the table.</summary>
  /// </param>
  /// <param name="UseFirstRowForHeaders">
  ///     <summary>Optional input Boolean that specifies whether to use the first row for column headers. If not specified, this argument defaults to True.</summary>
  /// </param>
  /// <returns />
  [DispId(117460998 /*0x07005006*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CustomTable AddCSVTable(
    [MarshalAs(UnmanagedType.BStr), In] string CSVFileName,
    [MarshalAs(UnmanagedType.Interface), In] Point2d PlacementPoint,
    [MarshalAs(UnmanagedType.BStr), In] string Title = "",
    [In] bool UseFirstRowForHeaders = true);
}
