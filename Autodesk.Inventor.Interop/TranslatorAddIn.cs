// Decompiled with JetBrains decompiler
// Type: Inventor.TranslatorAddIn
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Object that represents an Translator AddIn inside Autodesk Inventor.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("6ECCBC87-A50D-11D4-8DE4-0010B541CAA8")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface TranslatorAddIn
{
  /// <summary>Gets the CLSID of the AddIn as the string used in the class moniker.</summary>
  [DispId(50336001)]
  string ClassIdString { [DispId(50336001), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the ProgID of the AddIn.</summary>
  [DispId(50336002)]
  string ProgId { [DispId(50336002), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the displayable name of the AddIn.</summary>
  [DispId(50336009)]
  string DisplayName { [DispId(50336009), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the short display name of the Add-in. Used in places to succinctly identify the AddIn inside Inventor's UI.</summary>
  [DispId(50336012)]
  string ShortDisplayName { [DispId(50336012), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the description of the AddIn.</summary>
  [DispId(50336010)]
  string Description { [DispId(50336010), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50336011)]
  bool StartUpEnabled { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50336011), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50336011), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50336013)]
  int Version { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50336013), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets whether the AddIn is hidden or not.</summary>
  [DispId(50336014)]
  bool Hidden { [DispId(50336014), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50336014), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether the AddIn is allowed to be unloaded by the user.</summary>
  [DispId(50336015)]
  bool UserUnloadable { [DispId(50336015), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50336015), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the constant that indicates the type of this AddIn.</summary>
  [DispId(50336003)]
  ApplicationAddInTypeEnum AddInType { [DispId(50336003), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets a Boolean flag indicating whether this AddIn is currently active in the session.</summary>
  [DispId(50336004)]
  bool Activated { [DispId(50336004), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the Add-in's automation interface (if any). Fails if the Add-in is currently inactive.</summary>
  [DispId(50336005)]
  object Automation { [DispId(50336005), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Creates and initializes the AddIn. No effect if AddIn already active.</summary>
  /// <returns />
  [DispId(50336006)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Activate();

  /// <summary>Invokes the shutdown sequence on the AddIn. No effect if AddIn inactive.</summary>
  /// <returns />
  [DispId(50336007)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Deactivate();

  /// <summary>Gets and sets the current data version of the AddIn.&amp;nbsp;This value corresponds to the 'Data Version' registry entry in the AddIn's registry hive.</summary>
  [DispId(50336016)]
  int DataVersion { [DispId(50336016), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50336016), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the license status of the AddIn.</summary>
  [DispId(50336017)]
  AddInLicenseStatusEnum LicenseStatus { [DispId(50336017), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns a GUID in string format that uniquely identifies this Add-in. This GUID is used as an identifier when creating Add-in specific objects such as user interface elements, client features, etc.</summary>
  [DispId(50336018)]
  string ClientId { [DispId(50336018), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent Application object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the full file name of the dll associated with this Add-in.</summary>
  [DispId(50336019)]
  string Location { [DispId(50336019), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the version of the user interface of the add-in. Incrementing this version results in all of the add-in"s UI getting cleaned up during Inventor start-up.</summary>
  [DispId(50336020)]
  int UserInterfaceVersion { [DispId(50336020), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets a constant indicating the load behavior (load time) of the add-in. This applies only if the LoadAutomatically property is set to True.</summary>
  [DispId(50336021)]
  AddInLoadBehaviorEnum LoadBehavior { [DispId(50336021), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets/Sets whether the add-in loads automatically based on the load behavior specified for the add-in.&amp;nbsp;If set to False, the add-in needs to be manually loaded by the user.</summary>
  [DispId(50336022)]
  bool LoadAutomatically { [DispId(50336022), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50336022), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that gets whether this translator supports opening files.</summary>
  [DispId(50343937 /*0x03003001*/)]
  bool SupportsOpen { [DispId(50343937 /*0x03003001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that gets whether this translator supports saving data to a file.</summary>
  [DispId(50343938 /*0x03003002*/)]
  bool SupportsSaveCopyAs { [DispId(50343938 /*0x03003002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50343939 /*0x03003003*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void DocumentTypesSupported([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4), In, Out] ref int[] DocumentTypes);

  /// <summary>Property that gets the semicolon-separated list of the native file extensions that this translator reads from and/or writes to.</summary>
  [DispId(50343940 /*0x03003004*/)]
  string FileExtensions { [DispId(50343940 /*0x03003004*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that gets the filter text string to be displayed in the file dialog for this translator.</summary>
  [DispId(50343941 /*0x03003005*/)]
  string FilterText { [DispId(50343941 /*0x03003005*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50343942 /*0x03003006*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool get_HasOpenOptions(
    [MarshalAs(UnmanagedType.Interface), In] DataMedium SourceData,
    [MarshalAs(UnmanagedType.Interface), In] TranslationContext Context,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap DefaultOptions);

  /// <summary>Show the open options for the specified data-source. This method is only called if True was returned from HasOpenOptions.</summary>
  /// <param name="SourceData">
  ///     <summary>Input DataMedium object that specifies the data source.</summary>
  /// </param>
  /// <param name="Context">
  ///     <summary>Input TranslationContext object that can be used to determine the context for the translation.</summary>
  /// </param>
  /// <param name="ChosenOptions">
  ///     <summary>Input NameValueMap that specifies the options chosen.</summary>
  /// </param>
  /// <returns />
  [DispId(50343943 /*0x03003007*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ShowOpenOptions(
    [MarshalAs(UnmanagedType.Interface), In] DataMedium SourceData,
    [MarshalAs(UnmanagedType.Interface), In] TranslationContext Context,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap ChosenOptions);

  /// <summary>Open the data specified by the data-source.</summary>
  /// <param name="SourceData">
  ///     <summary>Input DataMedium object that specifies the data source.</summary>
  /// </param>
  /// <param name="Context">
  ///     <summary>Input TranslationContext object that can be used to determine the context for the translation.</summary>
  /// </param>
  /// <param name="Options">
  ///     <summary>Input NameValueMap that specifies translation options.</summary>
  /// </param>
  /// <param name="TargetObject">
  ///     <summary>Output object in which to place the data from the data source.</summary>
  /// </param>
  /// <returns />
  [DispId(50343944 /*0x03003008*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Open(
    [MarshalAs(UnmanagedType.Interface), In] DataMedium SourceData,
    [MarshalAs(UnmanagedType.Interface), In] TranslationContext Context,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Options,
    [MarshalAs(UnmanagedType.IDispatch)] out object TargetObject);

  [DispId(50343945 /*0x03003009*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool get_HasSaveCopyAsOptions(
    [MarshalAs(UnmanagedType.IDispatch), In] object SourceObject,
    [MarshalAs(UnmanagedType.Interface), In] TranslationContext Context,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap DefaultOptions);

  /// <summary>Show the save options for the specified data-source. This method is only called if True was returned from HasSaveCopyAsOptions.</summary>
  /// <param name="SourceObject">
  ///     <summary>Input object that specifies the source of the data to show the save options for.</summary>
  /// </param>
  /// <param name="Context">
  ///     <summary>Input TranslationContext object that can be used to determine the context for the translation.</summary>
  /// </param>
  /// <param name="ChosenOptions">
  ///     <summary>Input NameValueMap that specifies the options chosen.</summary>
  /// </param>
  /// <returns />
  [DispId(50343946 /*0x0300300A*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ShowSaveCopyAsOptions(
    [MarshalAs(UnmanagedType.IDispatch), In] object SourceObject,
    [MarshalAs(UnmanagedType.Interface), In] TranslationContext Context,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap ChosenOptions);

  /// <summary>Save the document to the specified data-source.</summary>
  /// <param name="SourceObject">
  ///     <summary>Input object that specifies the source of the data to be saved.</summary>
  /// </param>
  /// <param name="Context">
  ///     <summary>Input TranslationContext object that can be used to determine the context for the translation.</summary>
  /// </param>
  /// <param name="Options">
  ///     <summary>Input NameValueMap that specifies translation options.</summary>
  /// </param>
  /// <param name="TargetData">
  ///     <summary>Input DataMedium object that specifies the medium of the data to be saved.</summary>
  /// </param>
  /// <returns />
  [DispId(50343947 /*0x0300300B*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SaveCopyAs(
    [MarshalAs(UnmanagedType.IDispatch), In] object SourceObject,
    [MarshalAs(UnmanagedType.Interface), In] TranslationContext Context,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Options,
    [MarshalAs(UnmanagedType.Interface), In] DataMedium TargetData);

  /// <summary>Gets/Sets a Boolean flag indicating whether this Translator is available to Inventor, regardless of whether it is loaded or not.</summary>
  [DispId(50343948 /*0x0300300C*/)]
  bool TranslatorAvailable { [DispId(50343948 /*0x0300300C*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50343948 /*0x0300300C*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Obtains the thumbnail, if any, for the given data-source. Could be a metafile handle (long) or the interface to a StdPicture object.</summary>
  /// <param name="SourceData">
  ///     <summary>Input DataMedium object that specifies the data source.</summary>
  /// </param>
  /// <returns />
  [DispId(50343949 /*0x0300300D*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Struct)]
  object GetThumbnail([MarshalAs(UnmanagedType.Interface), In] DataMedium SourceData);

  /// <summary>Property that returns semicolon-separated Inventor file types that this translator supports importing into. Example: ".iam;.ipt."</summary>
  [DispId(50343950 /*0x0300300E*/)]
  string SupportsImportInto { [DispId(50343950 /*0x0300300E*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns semicolon-separated Inventor file types that this translator supports opening into. Example: ".iam;.ipt."</summary>
  [DispId(50343951 /*0x0300300F*/)]
  string SupportsOpenInto { [DispId(50343951 /*0x0300300F*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns semicolon-separated Inventor file types that this translator supports saving from. Example: ".iam;.ipt."</summary>
  [DispId(50343952 /*0x03003010*/)]
  string SupportsSaveCopyAsFrom { [DispId(50343952 /*0x03003010*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }
}
