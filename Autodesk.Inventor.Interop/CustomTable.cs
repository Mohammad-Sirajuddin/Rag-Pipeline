// Decompiled with JetBrains decompiler
// Type: Inventor.CustomTable
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The CustomTable object allows the creation of user-defined tables with the specified number of rows and columns, headings, content, and so on. See the Custom Tables overview for more information.</summary>
[Guid("88F528C1-AE9A-457B-8A19-A6224F473A62")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface CustomTable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the Columns collection object.</summary>
  [DispId(117461249)]
  Columns Columns { [DispId(117461249), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the Rows collection object.</summary>
  [DispId(117461250)]
  Rows Rows { [DispId(117461250), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Specifies the position of the table.</summary>
  [DispId(117461251)]
  Point2d Position { [DispId(117461251), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117461251), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Specifies the title of the table.</summary>
  [DispId(117461252)]
  string Title { [DispId(117461252), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(117461252), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets and sets the placement position of the table heading.</summary>
  [DispId(117461253)]
  HeadingPlacementEnum HeadingPlacement { [DispId(117461253), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117461253), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the table format.</summary>
  [DispId(117461254)]
  TableFormat OverrideFormat { [DispId(117461254), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117461254), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that returns a Box2D object which contains the lower-left and upper-right corners of a rectangle that is guaranteed to enclose this object.</summary>
  [DispId(117461256)]
  Box2d RangeBox { [DispId(117461256), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that deletes the CustomTable.</summary>
  /// <returns />
  [DispId(117461255)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Method that generates and returns the reference key for this entity.</summary>
  /// <param name="ReferenceKey">
  ///     <summary>Input/output array of Bytes that contains the reference key.</summary>
  /// </param>
  /// <param name="KeyContext">
  ///     <summary>Input Long that specifies the key context. The key context must be supplied when working with any B-Rep entities (and SurfaceBody, FaceShell, Face, Edge, EdgeUse and Vertex objects). A key context is created using the CreateKeyContext method of the ReferenceKeyManager object. For all other object types, the key context argument is not used and is ignored if provided.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706454)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetReferenceKey([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] ReferenceKey, [In] int KeyContext = 0);

  /// <summary>Gets and sets the layer used by the table.</summary>
  [DispId(117461257)]
  Layer Layer { [DispId(117461257), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117461257), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Method that adds a link to the specified document. If a link to a foreign file type already exists, the link is replaced if the input is also a foreign file.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String that specifies the full file name of the file to add a link to.</summary>
  /// </param>
  /// <returns />
  [DispId(117461258)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AddLink([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Property that returns either a DocumentDescriptor object (for Inventor references) or a FileDescriptor object (for foreign file references). The property returns Nothing if no links have been specified for the table.</summary>
  [DispId(117461259)]
  object ReferencedDocumentDescriptor { [DispId(117461259), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets and sets whether to show the title of the table.</summary>
  [DispId(117461260)]
  bool ShowTitle { [DispId(117461260), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117461260), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the source type for this table.</summary>
  [DispId(117461261)]
  TableSourceTypeEnum TableSource { [DispId(117461261), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that renumbers all rows in the table. This method applies only to bend tables and returns an error for all other tables.</summary>
  /// <returns />
  [DispId(117461262)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Renumber();

  /// <summary>Gets and sets the absolute rotation angle of the table in radians.</summary>
  [DispId(117461263)]
  double Rotation { [DispId(117461263), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117461263), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the text style used for the title of the table.</summary>
  [DispId(117461264)]
  TextStyle TitleTextStyle { [DispId(117461264), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117461264), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the text style used for the column titles (headers).</summary>
  [DispId(117461265)]
  TextStyle ColumnHeaderTextStyle { [DispId(117461265), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117461265), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the text style used for the contents of the table.</summary>
  [DispId(117461266)]
  TextStyle DataTextStyle { [DispId(117461266), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117461266), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that returns the row gap.</summary>
  [DispId(117461267)]
  double RowGap { [DispId(117461267), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the spacing between the rows.</summary>
  [DispId(117461268)]
  LineSpacingEnum RowLineSpacing { [DispId(117461268), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117461268), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to split the table equally.</summary>
  [DispId(117461269)]
  bool WrapAutomatically { [DispId(117461269), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117461269), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether the sections of the table are moved to the left or right when the number of rows increase.</summary>
  [DispId(117461270)]
  bool WrapLeft { [DispId(117461270), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117461270), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the maximum number of rows per section.</summary>
  [DispId(117461271)]
  int MaximumRows { [DispId(117461271), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117461271), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the number of columns to wrap.</summary>
  [DispId(117461272)]
  int NumberOfSections { [DispId(117461272), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117461272), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the vertical direction of the table.</summary>
  [DispId(117461273)]
  TableDirectionEnum TableDirection { [DispId(117461273), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117461273), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that sorts the table.</summary>
  /// <param name="PrimaryColumnTitle">
  ///     <summary>Input string that specifies the primary column to use for the sorting. If the name of a non-existing column is provided, an error occurs.</summary>
  /// </param>
  /// <param name="PrimaryColumnAscending">
  ///     <summary>Optional input Boolean that specifies whether to sort from the lowest value to the highest or vice versa. If not specified, a default value of True is used indicating that the sorting will be from the lowest value to the highest.</summary>
  /// </param>
  /// <param name="SecondaryColumnTitle">
  ///     <summary>Optional input string that specifies the secondary column to use for the sorting. If the name of a non-existing column or the primary column is provided, an error occurs.</summary>
  /// </param>
  /// <param name="SecondaryColumnAscending">
  ///     <summary>Optional input Boolean that specifies whether to sort from the lowest value to the highest or vice versa. If not specified, a default value of True is used indicating that the sorting will be from the lowest value to the highest.</summary>
  /// </param>
  /// <param name="TertiaryColumnTitle">
  ///     <summary>Optional input string that specifies the tertiary column to use for the sorting. If the name of a non-existing column, the primary column or the secondary column is provided, an error occurs.</summary>
  /// </param>
  /// <param name="TertiaryColumnAscending">
  ///     <summary>Optional input Boolean that specifies whether to sort from the lowest value to the highest or vice versa. If not specified, a default value of True is used indicating that the sorting will be from the lowest value to the highest.</summary>
  /// </param>
  /// <returns />
  [DispId(117461274)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Sort(
    [MarshalAs(UnmanagedType.BStr), In] string PrimaryColumnTitle,
    [In] bool PrimaryColumnAscending = true,
    [MarshalAs(UnmanagedType.BStr), In] string SecondaryColumnTitle = "",
    [In] bool SecondaryColumnAscending = true,
    [MarshalAs(UnmanagedType.BStr), In] string TertiaryColumnTitle = "",
    [In] bool TertiaryColumnAscending = true);

  /// <summary>Method that saves the custom table to an external file.</summary>
  /// <param name="FileName">
  ///     <summary>Input string that specifies the file name to export the table to.</summary>
  /// </param>
  /// <param name="FileFormat">
  ///     <summary>Input FileFormatEnum that specifies the file format to save to.</summary>
  /// </param>
  /// <param name="Options">
  ///     <summary>Optional input NameValueMap object that specifies additional options for export. See Remarks for valid options:</summary>
  /// </param>
  /// <returns />
  [DispId(117461275)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Export([MarshalAs(UnmanagedType.BStr), In] string FileName, [In] FileFormatEnum FileFormat, [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);

  /// <summary>Gets and sets whether the bend direction is reversed.</summary>
  [DispId(117461276)]
  bool BendDirectionReversed { [DispId(117461276), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117461276), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that updates the custom table if it is out of date with respect to its linked files. The method returns a success and returns trivially if no update is required.</summary>
  /// <returns />
  [DispId(117461277)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Update();

  /// <summary>Gets and sets the style associated with this object.</summary>
  [DispId(117461278)]
  TableStyle Style { [DispId(117461278), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117461278), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Method that copies the table to another sheet, either within the same document or in another document.</summary>
  /// <param name="TargetSheet">
  ///     <summary>Input Sheet object that specifies the sheet to copy the custom table to.</summary>
  /// </param>
  /// <returns />
  [DispId(117461279)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CustomTable CopyTo([MarshalAs(UnmanagedType.Interface), In] Sheet TargetSheet);
}
