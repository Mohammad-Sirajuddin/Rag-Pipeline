// Decompiled with JetBrains decompiler
// Type: Inventor.BOMView
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The BOMView object represents a view (or an ordering scheme) of the BOM.</summary>
[Guid("5538440B-E168-4C38-B817-56F50B538C96")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface BOMView
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent BOM object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  BOM Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the GUID that represents the last saved revision of this BOMView.</summary>
  [DispId(100674305)]
  string RevisionId { [DispId(100674305), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that gets the name of the BOMView.</summary>
  [DispId(100674306)]
  string Name { [DispId(100674306), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Method that saves the BOM as viewed in this BOM view to an external file.</summary>
  /// <param name="FileName">
  ///     <summary>Input string that specifies the file name to export the BOM to.</summary>
  /// </param>
  /// <param name="FileFormat">
  ///     <summary>Input FileFormatEnum that specifies the file format to save to.</summary>
  /// </param>
  /// <param name="Options">
  ///     <summary>Optional input String that specifies the 'Table Name' for kMicrosoftExcel file formats. This is the name of the Excel sheet. If not provided, the name of the file is used as the sheet name. For other formats, this argument is ignored.</summary>
  /// </param>
  /// <returns />
  [DispId(100674308)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Export([MarshalAs(UnmanagedType.BStr), In] string FileName, [In] FileFormatEnum FileFormat, [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);

  /// <summary>Property that gets the BOMRows enumerator object containing the top level BOM rows.</summary>
  [DispId(100674313)]
  BOMRowsEnumerator BOMRows { [DispId(100674313), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the BOM View type. Possible return values are kModelDataBOMViewType (for the 'raw' view), kStructuredBOMViewType (for the structured view) and kPartsOnlyBOMViewType (for the parts-only view).</summary>
  [DispId(100674314)]
  BOMViewTypeEnum ViewType { [DispId(100674314), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the name of the iAssembly member that the BOM view is based on.</summary>
  [DispId(100674315)]
  string iAssemblyMemberName { [DispId(100674315), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(100674315), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Method that renumbers all rows in the BOM view. If the BOMRowsToRenumber argument is provided, only those rows are renumbered. Applies only to structured and parts only views. This method returns a failure for the model data BOM view.</summary>
  /// <param name="StartValue">
  ///     <summary>Optional input long that specifies the start value for renumbering. If not specified, this value defaults to 1.</summary>
  /// </param>
  /// <param name="Increment">
  ///     <summary>Optional input long that specifies the increment to use for renumbering. If not specified, this value defaults to 1.</summary>
  /// </param>
  /// <param name="BOMRowsToRenumber">
  ///     <summary>Optional input ObjectCollection of BOMRow objects. If not supplied, all rows in the BOMView are renumbered. If provided, only the input rows are renumbered.</summary>
  /// </param>
  /// <returns />
  [DispId(100674316)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Renumber([In] int StartValue = 1, [In] int Increment = 1, [MarshalAs(UnmanagedType.Struct), In, Optional] object BOMRowsToRenumber);

  /// <summary>Method that changes the sort order of items in the BOM view. Applies only to structured and parts only views. This method returns a failure for the model data BOM view.</summary>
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
  [DispId(100674317)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Sort(
    [MarshalAs(UnmanagedType.BStr), In] string PrimaryColumnTitle,
    [In] bool PrimaryColumnAscending = true,
    [MarshalAs(UnmanagedType.BStr), In] string SecondaryColumnTitle = "",
    [In] bool SecondaryColumnAscending = true,
    [MarshalAs(UnmanagedType.BStr), In] string TertiaryColumnTitle = "",
    [In] bool TertiaryColumnAscending = true);

  /// <summary>Method that changes the sort order of items in the BOM view. Applies only to structured and parts only views. This method returns a failure for the model data BOM view.</summary>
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
  /// <param name="SortByString">
  ///     <summary>Optional input Boolean that specifies whether to sort the columns by string. This defaults to False to indicate the columns are sorted numerically.</summary>
  /// </param>
  /// <returns />
  [DispId(100674318)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Sort2(
    [MarshalAs(UnmanagedType.BStr), In] string PrimaryColumnTitle,
    [In] bool PrimaryColumnAscending = true,
    [MarshalAs(UnmanagedType.BStr), In] string SecondaryColumnTitle = "",
    [In] bool SecondaryColumnAscending = true,
    [MarshalAs(UnmanagedType.BStr), In] string TertiaryColumnTitle = "",
    [In] bool TertiaryColumnAscending = true,
    [In] bool SortByString = true);

  /// <summary>Gets the name of the model state member that the BOM view is based on.</summary>
  [DispId(100674319)]
  string ModelStateMemberName { [DispId(100674319), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }
}
