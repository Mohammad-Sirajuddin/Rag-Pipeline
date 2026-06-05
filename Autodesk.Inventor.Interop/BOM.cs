// Decompiled with JetBrains decompiler
// Type: Inventor.BOM
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The BOM object represents the Bill Of Materials (BOM) data of a document.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("8AF6DB71-B75D-4D21-A837-4A6699E972BC")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface BOM
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent ComponentDefinition object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the GUID that represents the last saved revision of this BOM.</summary>
  [DispId(100673793)]
  string RevisionId { [DispId(100673793), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that gets the BOMViews collection object.</summary>
  [DispId(100673794)]
  BOMViews BOMViews { [DispId(100673794), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets whether the parts only BOM view is enabled.</summary>
  [DispId(100673795)]
  bool PartsOnlyViewEnabled { [DispId(100673795), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100673795), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Determines whether the BOM requires an update.</summary>
  [DispId(100673796)]
  bool RequiresUpdate { [DispId(100673796), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets whether the structured BOM view is enabled.</summary>
  [DispId(100673797)]
  bool StructuredViewEnabled { [DispId(100673797), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100673797), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that gets the part number row merge settings for the BOM.</summary>
  /// <param name="MergeEnabled">
  ///     <summary>Boolean that indicates whether the row merging based on part number match is enabled.</summary>
  /// </param>
  /// <param name="MergeExcludeList">
  ///     <summary>Array that returns the strings to exclude when merging based on part number match. This array will contain a minimum of one string ('').</summary>
  /// </param>
  /// <returns />
  [DispId(100673798)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetPartNumberMergeSettings(out bool MergeEnabled, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] MergeExcludeList);

  /// <summary>Method that sets the part number row merge settings for the BOM.</summary>
  /// <param name="MergeEnabled">
  ///     <summary>Boolean that indicates whether the row merging based on part number match is enabled.</summary>
  /// </param>
  /// <param name="MergeKeys">
  ///     <summary>Optional input array that contains the strings to exclude when merging based on part number match. If supplied, this array should contain a minimum of one string ('').</summary>
  /// </param>
  /// <returns />
  [DispId(100673799)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetPartNumberMergeSettings([In] bool MergeEnabled, [MarshalAs(UnmanagedType.Struct), In, Optional] object MergeKeys);

  /// <summary>Gets and sets whether the structured view is an 'all-level' or a 'first level only' view.</summary>
  [DispId(100673800)]
  bool StructuredViewFirstLevelOnly { [DispId(100673800), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100673800), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the delimiter to use for numbering.&amp;nbsp;This property applies only for an all-level structured view.</summary>
  [DispId(100673801)]
  string StructuredViewDelimiter { [DispId(100673801), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(100673801), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets and sets the minimum number of digits displayed in a 'first level only' structured view.</summary>
  [DispId(100673802)]
  int StructuredViewMinimumDigits { [DispId(100673802), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100673802), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>gets and sets the numbering scheme for a 'Parts Only' view.</summary>
  [DispId(100673803)]
  NumberingSchemeEnum PartsOnlyViewNumberingScheme { [DispId(100673803), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100673803), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the minimum number of digits displayed in a parts only view with the PartsOnlyViewNumberingScheme set to kNumericNumbering.</summary>
  [DispId(100673804)]
  int PartsOnlyViewMinimumDigits { [DispId(100673804), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100673804), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Import BOM column customization as XML file.</summary>
  /// <param name="FileName">
  ///     <summary>Input String that defines the name of an existing xml file that contains BOM customization information.</summary>
  /// </param>
  /// <returns />
  [DispId(100673805)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ImportBOMCustomization([MarshalAs(UnmanagedType.BStr), In] string FileName);

  /// <summary>Export BOM column customization as XML file.</summary>
  /// <param name="FileName">
  ///     <summary>Input String that defines the name of the xml file to write the BOM customization information to.</summary>
  /// </param>
  /// <returns />
  [DispId(100673806)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExportBOMCustomization([MarshalAs(UnmanagedType.BStr), In] string FileName);

  /// <summary>Gets the part number row merge settings for the BOM.</summary>
  /// <param name="MergeEnabled">
  ///     <summary>Output Boolean that indicates whether the row merging based on part number match is enabled.</summary>
  /// </param>
  /// <param name="MergeExcludeList">
  ///     <summary>Output array that returns the strings to exclude when merging based on part number match.  This array will contain a minimum of one string (“&lt;BLANK&gt;”).</summary>
  /// </param>
  /// <param name="MergeInstanceRows">
  ///     <summary>Output Boolean that indicates whether the merge instance rows is enabled or not.</summary>
  /// </param>
  /// <returns />
  [DispId(100673807)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetPartNumberMergeSettings2(
    out bool MergeEnabled,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] MergeExcludeList,
    out bool MergeInstanceRows);

  /// <summary>Sets the part number row merge settings for the BOM.</summary>
  /// <param name="MergeEnabled">
  ///     <summary>Input Boolean that indicates whether the row merging based on part number match is enabled.</summary>
  /// </param>
  /// <param name="MergeKeys">
  ///     <summary>Optional input array that contains the strings to exclude when merging based on part number match.  If supplied, this array should contain a minimum of one string (“&lt;BLANK&gt;”).</summary>
  /// </param>
  /// <param name="MergeInstanceRows">
  ///     <summary>Output Boolean that indicates whether the merge instance rows is enabled or not.</summary>
  /// </param>
  /// <returns />
  [DispId(100673808)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetPartNumberMergeSettings2([In] bool MergeEnabled, [MarshalAs(UnmanagedType.Struct), In, Optional] object MergeKeys, [MarshalAs(UnmanagedType.Struct), In, Optional] object MergeInstanceRows);

  /// <summary>Gets and sets whether to hide the suppressed components in BOM.</summary>
  [DispId(100673809)]
  bool HideSuppressedComponentsInBOM { [DispId(100673809), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100673809), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to renumber the items sequentially or not.</summary>
  [DispId(100673810)]
  bool RenumberItemsSequentially { [DispId(100673810), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100673810), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
