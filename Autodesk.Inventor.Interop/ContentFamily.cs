// Decompiled with JetBrains decompiler
// Type: Inventor.ContentFamily
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The ContentFamily object represents a content center family and provides access to the information associated with a family.</summary>
[Guid("30E22548-6DE0-43B7-A8EE-E379A9C86F7D")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface ContentFamily
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that creates a member part for the specified table row. The full filename of the created member is returned. If the creation fails the FailureReason argument indicates the reason for failure.</summary>
  /// <param name="Row">
  ///     <summary>Input Variant that specifies which row to use to create the member. The row index can be specified by a Long (row index), a ContentTableRow object, or the internal name of a ContentTableRow object.</summary>
  /// </param>
  /// <param name="FailureReason">
  ///     <summary>Output MemberManagerErrorsEnum that indicates the reason for failure, if the creation of the member did fail.</summary>
  /// </param>
  /// <param name="FailureMessage">
  ///     <summary>Output String that contains a message describing the reason for failure, if the creation of the member did fail. If it didn"t fail this will return an empty String.</summary>
  /// </param>
  /// <param name="Refresh">
  ///     <summary>Optional Input ContentMemberRefreshEnum that specifies the behavior to use if the member already exists locally. kUseDefaultRefreshSetting indicates that the method should use whatever the default setting is as set by the user using the "Content Center" tab of the Application options dialog. kRefreshOutOfDateParts indicates that if the part already exists in the local cache and is out of date if it should be replaced with an up to date version of the part. kDoNotRefreshOutOfDateParts indicates that the existing part will be used and not overridden.</summary>
  /// </param>
  /// <param name="Custom">
  ///     <summary>Optional Input Boolean that indicates if this part should be created as a custom or standard part. A value of True indicates it will be a custom member.</summary>
  /// </param>
  /// <param name="FileName">
  ///     <summary>Optional Input String that defines the filename of the resulting member. This argument is only used in the case of a custom family (ContentFamily.IsCustom is true) and is ignored for a standard family. In the case of a custom factory the filename must be specified and is not optional.</summary>
  /// </param>
  /// <param name="CustomInput">
  ///     <summary>Optional input NameValueMap that specifies the input to use for the custom input. If the family is custom and this is not supplied, the default values for custom values are used. For each input value you use the NameValueMap to specify the Column ID as the name and the custom value as the new value . If the factory is not a custom factory this argument is ignored.</summary>
  /// </param>
  /// <param name="Options">
  ///     <summary>Optional Input NameValueMap that specifies additional options for this method. This is not currently being used.</summary>
  /// </param>
  /// <returns />
  [DispId(50421761)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string CreateMember(
    [MarshalAs(UnmanagedType.Struct), In] object Row,
    out MemberManagerErrorsEnum FailureReason,
    [MarshalAs(UnmanagedType.BStr)] out string FailureMessage,
    [In] ContentMemberRefreshEnum Refresh = ContentMemberRefreshEnum.kUseDefaultRefreshSetting,
    [In] bool Custom = false,
    [MarshalAs(UnmanagedType.BStr), In] string FileName = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object CustomInput,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50421788)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetMemberFileName([MarshalAs(UnmanagedType.Struct), In] object Row, [In] bool Custom = false, [MarshalAs(UnmanagedType.Struct), In, Optional] object CustomInput);

  /// <summary>Gets/Sets the description of this family.</summary>
  [DispId(50421762)]
  string Description { [DispId(50421762), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50421762), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets/Sets the name of this family.</summary>
  [DispId(50421763)]
  string DisplayName { [DispId(50421763), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50421763), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Method that gets the specified custom data from the family. The custom data is returned if it exists or this method will fail if the specified custom data does not exist. You can use the HasCustomData property to determine if custom data exists.</summary>
  /// <param name="ClientId">
  ///     <summary>Input String that uniquely identifies the application that created the custom data. This is commonly the CLSID of the Add-In in a string form, e.g. "{C9A6C580-3817-11D0-BE4E-080036E87B02}", but it can be any string.</summary>
  /// </param>
  /// <param name="InternalName">
  ///     <summary>Input String value that specifies the unique name of the custom data to retrieve.</summary>
  /// </param>
  /// <param name="CustomData">
  ///     <summary>Output array of bytes containing the custom data.</summary>
  /// </param>
  /// <returns />
  [DispId(50421781)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetCustomData([MarshalAs(UnmanagedType.BStr), In] string ClientId, [MarshalAs(UnmanagedType.BStr), In] string InternalName, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1)] out byte[] CustomData);

  /// <summary>Property indicates if the family has the specified custom data. Returns True if the data exists.</summary>
  /// <param name="ClientId">
  ///     <summary>Input String that uniquely identifies the application that created the custom data. This is commonly the CLSID of the Add-In in a string form, e.g. "{C9A6C580-3817-11D0-BE4E-080036E87B02}", but can be any string.</summary>
  /// </param>
  /// <param name="InternalName">
  ///     <summary>Input String value that specifies the unique name of the custom data.</summary>
  /// </param>
  /// <returns />
  [DispId(50421780)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool HasCustomData([MarshalAs(UnmanagedType.BStr), In] string ClientId, [MarshalAs(UnmanagedType.BStr), In] string InternalName);

  /// <summary>Gets/Sets the name of the directory where family members are saved.</summary>
  [DispId(50421764)]
  string MemberDirectory { [DispId(50421764), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50421764), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that indicates if this library is writable or not. Returns True in the case where the library is modifiable.</summary>
  [DispId(50421765)]
  bool IsModifiable { [DispId(50421765), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets/Sets the manufacturer of the parts within this family.</summary>
  [DispId(50421766)]
  string Manufacturer { [DispId(50421766), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50421766), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Method that saves the changes that have been made to this family. This method fails if the family is not modifiable</summary>
  /// <returns />
  [DispId(50421767)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Save();

  /// <summary>Gets/Sets the standard this family is based on.</summary>
  [DispId(50421768)]
  string Standard { [DispId(50421768), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50421768), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets/Sets the standard organization this family is part of.</summary>
  [DispId(50421769)]
  string StandardOrganization { [DispId(50421769), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50421769), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets/Sets the standard revision this family is based on.</summary>
  [DispId(50421770)]
  string StandardRevision { [DispId(50421770), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50421770), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that returns the collection of columns for the table associated with this family.</summary>
  [DispId(50421771)]
  ContentTableColumns TableColumns { [DispId(50421771), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the collection of rows for the table associated with this family.</summary>
  [DispId(50421772)]
  ContentTableRows TableRows { [DispId(50421772), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets/Sets the image used for the thumbnail of this family.</summary>
  [ComAliasName("stdole.IPictureDisp")]
  [DispId(50421773)]
  stdole.IPictureDisp Thumbnail { [DispId(50421773), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: ComAliasName("stdole.IPictureDisp"), MarshalAs(UnmanagedType.Interface)] get; [DispId(50421773), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: ComAliasName("stdole.IPictureDisp"), MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the internal name of the ContentFamily. The internal name uniquely identifies this family with respect to other families in the library and it cannot be changed so it will remain consistent.</summary>
  [DispId(50421774)]
  string InternalName { [DispId(50421774), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the identifier for this object. This can be used with the GetContentObject method of the ContentCenter object to obtain this object at a later time.</summary>
  [DispId(50421775)]
  string ContentIdentifier { [DispId(50421775), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the internal name of the library this family is defined within.</summary>
  [DispId(50421776)]
  string LibraryInternalName { [DispId(50421776), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the display name of the library this family is defined within.</summary>
  [DispId(50421777)]
  string LibraryName { [DispId(50421777), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that indicates if this family is a custom or standard family. A custom family has at least one custom column and requires the additional input of the values for the custom columns and a filename when creating a member of the family.</summary>
  [DispId(50421778)]
  bool IsCustom { [DispId(50421778), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the constant that indicates what type of family this family is; kContentPartFamily or kContentFeatureFamily.</summary>
  [DispId(50421779)]
  ContentFamilyTypeEnum FamilyType { [DispId(50421779), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the column representing family file name values.</summary>
  [DispId(50421782)]
  ContentTableColumn FileNameColumn { [DispId(50421782), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50421783)]
  string TemplateFileName { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50421783), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50421784)]
  bool HasiMates { [DispId(50421784), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the family revision Id, which is a GUID in string format.</summary>
  [DispId(50421785)]
  string RevisionId { [DispId(50421785), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the column representing family designation values.</summary>
  [DispId(50421786)]
  ContentTableColumn DesignationColumn { [DispId(50421786), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a floating cell object that caller can use for iterating the table using indices. Set the Row and Column properties on the returned object to iterate through the table.</summary>
  [DispId(50421787)]
  ContentTableCell ActiveCell { [DispId(50421787), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
