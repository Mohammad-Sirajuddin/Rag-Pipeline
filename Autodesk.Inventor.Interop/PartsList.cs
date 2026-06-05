// Decompiled with JetBrains decompiler
// Type: Inventor.PartsList
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The PartsList object represents a parts list in a drawing sheet.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("A907AE87-A78F-11D5-8DF8-0010B541CAA8")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface PartsList
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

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

  /// <summary>Property that gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  Sheet Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the PartsListColumns collection object for this parts list table.</summary>
  [DispId(117444097 /*0x07000E01*/)]
  PartsListColumns PartsListColumns { [DispId(117444097 /*0x07000E01*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the PartsListRows collection object for this parts list table.</summary>
  [DispId(117444098 /*0x07000E02*/)]
  PartsListRows PartsListRows { [DispId(117444098 /*0x07000E02*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the title of the parts list.</summary>
  [DispId(117444099 /*0x07000E03*/)]
  string Title { [DispId(117444099 /*0x07000E03*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(117444099 /*0x07000E03*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets and sets whether the title is shown or not.</summary>
  [DispId(117444103 /*0x07000E07*/)]
  bool ShowTitle { [DispId(117444103 /*0x07000E07*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117444103 /*0x07000E07*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that deletes this PartsList.</summary>
  /// <returns />
  [DispId(117444100 /*0x07000E04*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  [DispId(117444101 /*0x07000E05*/)]
  DrawingView ParentView { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(117444101 /*0x07000E05*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the origin position of the table.</summary>
  [DispId(117444102 /*0x07000E06*/)]
  Point2d Position { [DispId(117444102 /*0x07000E06*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117444102 /*0x07000E06*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets whether the parts list wraps to the left.</summary>
  [DispId(117444104 /*0x07000E08*/)]
  bool WrapLeft { [DispId(117444104 /*0x07000E08*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117444104 /*0x07000E08*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the line spacing of the rows.</summary>
  [DispId(117444105 /*0x07000E09*/)]
  LineSpacingEnum RowLineSpacing { [DispId(117444105 /*0x07000E09*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117444105 /*0x07000E09*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the vertical direction of the table.</summary>
  [DispId(117444106 /*0x07000E0A*/)]
  TableDirectionEnum TableDirection { [DispId(117444106 /*0x07000E0A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117444106 /*0x07000E0A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the placement position of the table heading.</summary>
  [DispId(117444107 /*0x07000E0B*/)]
  HeadingPlacementEnum HeadingPlacement { [DispId(117444107 /*0x07000E0B*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117444107 /*0x07000E0B*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the type of numbering for the parts list. Possible values are kFirstLevelComponents and kPartsOnly.</summary>
  [DispId(117444110 /*0x07000E0E*/)]
  PartsListLevelEnum Level { [DispId(117444110 /*0x07000E0E*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the number of columns to wrap.</summary>
  [DispId(117444111 /*0x07000E0F*/)]
  int NumberOfSections { [DispId(117444111 /*0x07000E0F*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117444111 /*0x07000E0F*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to split the table equally.</summary>
  [DispId(117444114)]
  bool WrapAutomatically { [DispId(117444114), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117444114), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that saves the parts list to an external file.</summary>
  /// <param name="FileName">
  ///     <summary>Input string that specifies the file name to export the parts list to.</summary>
  /// </param>
  /// <param name="FileFormat">
  ///     <summary>Input that specifies the file format to save to.</summary>
  /// </param>
  /// <param name="Options">
  ///     <summary>Optional input NameValueMap object that specifies additional options for export. See Remarks for valid inputs.</summary>
  /// </param>
  /// <returns />
  [DispId(117444108 /*0x07000E0C*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Export([MarshalAs(UnmanagedType.BStr), In] string FileName, [In] PartsListFileFormatEnum FileFormat, [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(117444109 /*0x07000E0D*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Update();

  /// <summary>Method that renumbers all rows in the parts list.</summary>
  /// <returns />
  [DispId(117444112 /*0x07000E10*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Renumber();

  /// <summary>Property that returns the row gap. This value is obtained from the parts list style.</summary>
  [DispId(117444115)]
  double RowGap { [DispId(117444115), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the layer used by the parts list.</summary>
  [DispId(117444116)]
  Layer Layer { [DispId(117444116), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117444116), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Method that changes the sort order of items in the parts list.</summary>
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
  [DispId(117444113)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Sort(
    [MarshalAs(UnmanagedType.BStr), In] string PrimaryColumnTitle,
    [In] bool PrimaryColumnAscending = true,
    [MarshalAs(UnmanagedType.BStr), In] string SecondaryColumnTitle = "",
    [In] bool SecondaryColumnAscending = true,
    [MarshalAs(UnmanagedType.BStr), In] string TertiaryColumnTitle = "",
    [In] bool TertiaryColumnAscending = true);

  [DispId(117444118)]
  bool Converted { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(117444118), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117444118), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that gets the document referenced by this parts list.</summary>
  [DispId(117444119)]
  DocumentDescriptor ReferencedDocumentDescriptor { [DispId(117444119), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the maximum number of rows per section.</summary>
  [DispId(117444120)]
  int MaximumRows { [DispId(117444120), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117444120), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the numbering scheme used for a 'parts only' parts list. The property returns an error if this is not a 'parts only' parts list. Possible return values are kNumericNumbering, kLowercaseAlphaNumbering and kUppercaseAlphaNumbering.</summary>
  [DispId(117444121)]
  NumberingSchemeEnum NumberingScheme { [DispId(117444121), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Saves any overrides to the item values in the balloon to the model BOM.</summary>
  /// <returns />
  [DispId(117444122)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SaveItemOverridesToBOM();

  /// <summary>Gets and sets the names of the iPart/iAssembly members to include as columns in the parts list.</summary>
  [DispId(117444123)]
  string[] MembersToInclude { [DispId(117444123), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] get; [DispId(117444123), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Gets and sets whether to hide rows of zero quantity.</summary>
  [DispId(117444124)]
  bool HideZeroQuantityRows { [DispId(117444124), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117444124), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that copies the parts list to another sheet.</summary>
  /// <param name="TargetSheet">
  ///     <summary>Input Sheet object that specifies the sheet to copy the parts list to.</summary>
  /// </param>
  /// <returns />
  [DispId(117444125)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PartsList CopyTo([MarshalAs(UnmanagedType.Interface), In] Sheet TargetSheet);

  /// <summary>Gets and sets the text style used for the title of the parts list.</summary>
  [DispId(117444127)]
  TextStyle TitleTextStyle { [DispId(117444127), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117444127), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the text style used for the column titles (headers).</summary>
  [DispId(117444128 /*0x07000E20*/)]
  TextStyle ColumnHeaderTextStyle { [DispId(117444128 /*0x07000E20*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117444128 /*0x07000E20*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the text style used for the contents of the parts list.</summary>
  [DispId(117444129)]
  TextStyle DataTextStyle { [DispId(117444129), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117444129), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the absolute rotation angle of the parts list in radians.</summary>
  [DispId(117444126)]
  double Rotation { [DispId(117444126), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117444126), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns a Box2D object which contains the lower-left and upper-right corners of a rectangle that is guaranteed to enclose this object.</summary>
  [DispId(117444130)]
  Box2d RangeBox { [DispId(117444130), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the associated PartsListStyle object.</summary>
  [DispId(117444131)]
  PartsListStyle Style { [DispId(117444131), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117444131), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-only property that returns the filter settings for the parts list.</summary>
  [DispId(117444133)]
  PartsListFilterSettings FilterSettings { [DispId(117444133), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(117444117)]
  ReferencedFileDescriptor ReferencedFile { [DispId(117444117), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Changes the sort order of items in the parts list.</summary>
  /// <param name="PrimaryColumnTitle">
  ///     <summary />
  /// </param>
  /// <param name="PrimaryColumnAscending">
  ///     <summary />
  /// </param>
  /// <param name="SecondaryColumnTitle">
  ///     <summary />
  /// </param>
  /// <param name="SecondaryColumnAscending">
  ///     <summary />
  /// </param>
  /// <param name="TertiaryColumnTitle">
  ///     <summary />
  /// </param>
  /// <param name="TertiaryColumnAscending">
  ///     <summary />
  /// </param>
  /// <param name="SortByString">
  ///     <summary />
  /// </param>
  /// <param name="AutoSortOnUpdate">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(117444132)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Sort2(
    [MarshalAs(UnmanagedType.BStr), In] string PrimaryColumnTitle,
    [In] bool PrimaryColumnAscending = true,
    [MarshalAs(UnmanagedType.BStr), In] string SecondaryColumnTitle = "",
    [In] bool SecondaryColumnAscending = true,
    [MarshalAs(UnmanagedType.BStr), In] string TertiaryColumnTitle = "",
    [In] bool TertiaryColumnAscending = true,
    [In] bool SortByString = true,
    [In] bool AutoSortOnUpdate = false);
}
