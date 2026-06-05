// Decompiled with JetBrains decompiler
// Type: Inventor.RevisionTable
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>This object represent a revision table.</summary>
[Guid("644AE247-EFBA-49FA-9F55-384CA82DB549")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface RevisionTable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent object of this RevisionTable.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  Sheet Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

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

  /// <summary>Gets/Sets the title of the RevisionTable.</summary>
  [DispId(117466625)]
  string Title { [DispId(117466625), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(117466625), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets/Sets the position of the RevisionTable on the sheet.</summary>
  [DispId(117466626)]
  Point2d Position { [DispId(117466626), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117466626), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Method that deletes the RevisionTable.</summary>
  /// <returns />
  [DispId(117466627)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Property that returns the RevisionTableColumns collection object.</summary>
  [DispId(117466628)]
  RevisionTableColumns RevisionTableColumns { [DispId(117466628), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the RevisionTableRows collection object.</summary>
  [DispId(117466629)]
  RevisionTableRows RevisionTableRows { [DispId(117466629), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the layer used by the revision table.</summary>
  [DispId(117466630)]
  Layer Layer { [DispId(117466630), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117466630), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that returns a Box2D object which contains the lower-left and upper-right corners of a rectangle that is guaranteed to enclose this object.</summary>
  [DispId(117466631)]
  Box2d RangeBox { [DispId(117466631), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the style associated with this object.</summary>
  [DispId(117466632)]
  RevisionTableStyle Style { [DispId(117466632), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117466632), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets whether the scope of the revision table is the entire drawing or the parent sheet.</summary>
  [DispId(117466633)]
  bool IsSheetScope { [DispId(117466633), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the text style used for the column titles (headers).</summary>
  [DispId(117466634)]
  TextStyle ColumnHeaderTextStyle { [DispId(117466634), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117466634), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the text style used for the contents of the revision table.</summary>
  [DispId(117466635)]
  TextStyle DataTextStyle { [DispId(117466635), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117466635), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Saves the revision table to an external file.</summary>
  /// <param name="FileName">
  ///     <summary>Input string that specifies the file name to export the revision table to.</summary>
  /// </param>
  /// <param name="FileFormat">
  ///     <summary>Input FileFormatEnum that specifies the file format to save to.</summary>
  /// </param>
  /// <param name="Options">
  ///                 <summary>Optional input NameValueMap object that specifies additional options for export. Valid inputs are listed in the table below. NameValue TypeValid for export formats
  /// TableNameStringkMicrosoftExcel
  /// ExportedColumnsString containing semicolon separated column titlesAll
  /// IncludeTitleBooleankMicrosoftExcel, kTextFileCommaDelimited, kTextFileTabDelimited, kUnicodeTextFileCommaDelimited, kUnicodeTextFileTabDelimited
  /// StartingCellStringkMicrosoftExcel
  /// TemplateStringkMicrosoftExcel
  /// AutoFitColumnWidthBooleankMicrosoftExcel</summary>
  ///             </param>
  /// <returns />
  [DispId(117466636)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Export([MarshalAs(UnmanagedType.BStr), In] string FileName, [In] FileFormatEnum FileFormat, [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);

  /// <summary>Gets the heading gap.</summary>
  [DispId(117466637)]
  double HeadingGap { [DispId(117466637), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the location of the heading.</summary>
  [DispId(117466638)]
  HeadingPlacementEnum HeadingPlacement { [DispId(117466638), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117466638), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the maximum number of rows per section.</summary>
  [DispId(117466639)]
  int MaximumRows { [DispId(117466639), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117466639), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the number of columns to wrap.</summary>
  [DispId(117466640)]
  int NumberOfSections { [DispId(117466640), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117466640), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the absolute rotation angle of the revision table in radians.</summary>
  [DispId(117466641)]
  double Rotation { [DispId(117466641), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117466641), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the row gap.</summary>
  [DispId(117466642)]
  double RowGap { [DispId(117466642), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the spacing between the rows.</summary>
  [DispId(117466643)]
  LineSpacingEnum RowLineSpacing { [DispId(117466643), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117466643), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to show the title of the revision table.</summary>
  [DispId(117466644)]
  bool ShowTitle { [DispId(117466644), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117466644), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Changes the sort order of rows in the revision table.</summary>
  /// <param name="PrimaryColumnTitle">
  ///     <summary>Input string that specifies the primary column to use for the sorting.  If the name of a non-existing column is provided, an error occurs.</summary>
  /// </param>
  /// <param name="PrimaryColumnAscending">
  ///     <summary>Optional input Boolean that specifies whether to sort from the lowest value to the highest or vice versa.  If not specified, a default value of True is used indicating that the sorting will be from the lowest value to the highest.</summary>
  /// </param>
  /// <param name="SecondaryColumnTitle">
  ///     <summary>Optional input string that specifies the secondary column to use for the sorting.  If the name of a non-existing column or the primary column is provided, an error occurs.</summary>
  /// </param>
  /// <param name="SecondaryColumnAscending">
  ///     <summary>Optional input Boolean that specifies whether to sort from the lowest value to the highest or vice versa.  If not specified, a default value of True is used indicating that the sorting will be from the lowest value to the highest.</summary>
  /// </param>
  /// <param name="TertiaryColumnTitle">
  ///     <summary>Optional input string that specifies the tertiary column to use for the sorting.  If the name of a non-existing column, the primary column or the secondary column is provided, an error occurs.</summary>
  /// </param>
  /// <param name="TertiaryColumnAscending">
  ///     <summary>Optional input Boolean that specifies whether to sort from the lowest value to the highest or vice versa.  If not specified, a default value of True is used indicating that the sorting will be from the lowest value to the highest.</summary>
  /// </param>
  /// <returns />
  [DispId(117466645)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Sort(
    [MarshalAs(UnmanagedType.BStr), In] string PrimaryColumnTitle,
    [In] bool PrimaryColumnAscending = true,
    [MarshalAs(UnmanagedType.BStr), In] string SecondaryColumnTitle = "",
    [In] bool SecondaryColumnAscending = true,
    [MarshalAs(UnmanagedType.BStr), In] string TertiaryColumnTitle = "",
    [In] bool TertiaryColumnAscending = true);

  /// <summary>Gets and sets the direction of the table.</summary>
  [DispId(117466646)]
  TableDirectionEnum TableDirection { [DispId(117466646), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117466646), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the text style used for the title of the revision table.</summary>
  [DispId(117466647)]
  TextStyle TitleTextStyle { [DispId(117466647), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117466647), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets whether to split the table equally.</summary>
  [DispId(117466648)]
  bool WrapAutomatically { [DispId(117466648), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117466648), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether the sections of the revision table are moved to the left or right when the number of rows increase.</summary>
  [DispId(117466649)]
  bool WrapLeft { [DispId(117466649), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117466649), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether any edits made to the revision number cell in the active row are written back to either the Revision Number iProperty or sheet revision property (depending on the revision table scope).</summary>
  [DispId(117466650)]
  bool UpdatePropertyToRevisionNumber { [DispId(117466650), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117466650), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Copies the revision table to another sheet, sheet scope revision tables may not be copied.</summary>
  /// <param name="TargetSheet">
  ///     <summary>Input Sheet object that specifies the sheet to copy the revision table to.</summary>
  /// </param>
  /// <returns />
  [DispId(117466651)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RevisionTable CopyTo([MarshalAs(UnmanagedType.Interface), In] Sheet TargetSheet);
}
