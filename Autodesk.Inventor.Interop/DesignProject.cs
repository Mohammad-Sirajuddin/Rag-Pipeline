// Decompiled with JetBrains decompiler
// Type: Inventor.DesignProject
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The DesignProject object represents an Inventor project file (.ipj).</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[DefaultMember("Type")]
[Guid("9A14B139-7101-40B1-BD92-B3F9870DC7F0")]
[ComImport]
public interface DesignProject
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the fully qualified file name for this design project.</summary>
  [DispId(50379009)]
  string FullFileName { [DispId(50379009), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50379010)]
  ContentCenterConfiguration ContentCenterConfiguration { [DispId(50379010), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets/Sets the status of the styles library access for the Design Project.</summary>
  [DispId(50379013)]
  StylesLibraryAccessEnum StylesLibraryAccess { [DispId(50379013), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50379013), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50379011)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _Activate();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50379012)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Save();

  [DispId(50379014)]
  IntentConfiguration IntentConfiguration { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50379014), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets the directory in which to look for the Content Center components.&amp;nbsp;If set, this value overrides the corresponding application option.&amp;nbsp;The ContentCenterPathOverridden property returns whether the path is overridden and provides the ability to clear the override.</summary>
  [DispId(50379015)]
  string ContentCenterPath { [DispId(50379015), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50379015), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets and sets whether the content center path is overridden by this project.&amp;nbsp;Setting the property to False clears the override and path in the application option is used.</summary>
  [DispId(50379016)]
  bool ContentCenterPathOverridden { [DispId(50379016), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50379016), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the creation time of the project file.</summary>
  [DispId(50379017)]
  DateTime CreationTime { [DispId(50379017), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50379017), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the directory in which to look for the Design Data such as styles.&amp;nbsp;If set, this value overrides the corresponding application option.&amp;nbsp;The DesignDataPathOverridden property returns whether the path is overridden and provides the ability to clear the override.</summary>
  [DispId(50379018)]
  string DesignDataPath { [DispId(50379018), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50379018), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets and sets whether the design data path is overridden by this project.&amp;nbsp;Setting the property to False clears the override and path in the application option is used.</summary>
  [DispId(50379019)]
  bool DesignDataPathOverridden { [DispId(50379019), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50379019), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns a ProjectPaths object that contains the list of frequently used paths and provides ability to add/remove paths.</summary>
  [DispId(50379020)]
  ProjectPaths FrequentlyUsedPaths { [DispId(50379020), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50379021)]
  string ImportedComponentsFolderName { [DispId(50379021), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50379021), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(50379022)]
  string ImportedTopLevelAssembliesFolderName { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50379022), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50379022), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Read-write property that gets and sets the full file name of another project to include in this project.&amp;nbsp;The search paths in the included file are included in the project. The project type of the included file overrides the setting in the project.&amp;nbsp;The property can be set to a null string to indicate that there are no included projects.</summary>
  [DispId(50379023)]
  string IncludedProject { [DispId(50379023), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50379023), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that returns a ProjectPaths object that contains the list of library paths and provides ability to add/remove paths.</summary>
  [DispId(50379024)]
  ProjectPaths LibraryPaths { [DispId(50379024), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the name for this design project.</summary>
  [DispId(50379025)]
  string Name { [DispId(50379025), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50379025), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets and sets the number of versions to store in the OldVersions folder for each file saved. The first time a file is saved.</summary>
  [DispId(50379026)]
  int OldVersionsToKeep { [DispId(50379026), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50379026), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the string identifying the owner of the project.</summary>
  [DispId(50379027)]
  string Owner { [DispId(50379027), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50379027), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that returns the parent DesignProjectManager object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  DesignProjectManager Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets the project type.&amp;nbsp;Setting the type to shared or semi-isolated requires workgroup(s) to be specified. Setting the type to a Vault project requires a workspace to be specified but no workgroups or included project should be specified.</summary>
  [DispId(50379028)]
  MultiUserModeEnum ProjectType { [DispId(50379028), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50379028), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets version of the project.</summary>
  [DispId(50379029)]
  string ReleaseId { [DispId(50379029), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50379029), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets and sets an array of strings specifying the shortcuts for the project.</summary>
  [DispId(50379030)]
  object Shortcuts { [DispId(50379030), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(50379030), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Read-write property that gets and sets the directory in which to look for the template files.&amp;nbsp;If set, this value overrides the corresponding application option.&amp;nbsp;The TemplatesPathOverridden property returns whether the path is overridden and provides the ability to clear the override.</summary>
  [DispId(50379031)]
  string TemplatesPath { [DispId(50379031), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50379031), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets and sets whether the templates path is overridden by this project.&amp;nbsp;Setting the property to False clears the override and path in the application option is used.</summary>
  [DispId(50379032)]
  bool TemplatesPathOverridden { [DispId(50379032), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50379032), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether duplicate file names are used in the project.</summary>
  [DispId(50379033)]
  bool UsingUniqueFileNames { [DispId(50379033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50379033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the vault name.&amp;nbsp;Applicable only if the ProjectType is set to kVaultMode.</summary>
  [DispId(50379034)]
  string VaultName { [DispId(50379034), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50379034), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets and sets the publish folder for Vault.&amp;nbsp;Applicable only if the ProjectType is set to kVaultMode.</summary>
  [DispId(50379035)]
  string VaultPublishPath { [DispId(50379035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50379035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets and sets the vault server.&amp;nbsp;Applicable only if the ProjectType is set to kVaultMode.</summary>
  [DispId(50379036)]
  string VaultServer { [DispId(50379036), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50379036), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets and sets the virtual folder for Vault.&amp;nbsp;Applicable only if the ProjectType is set to kVaultMode.</summary>
  [DispId(50379037)]
  string VaultVirtualPath { [DispId(50379037), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50379037), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that returns a ProjectPaths object that contains the list of workgroup paths and provides ability to add/remove paths.</summary>
  [DispId(50379038)]
  ProjectPaths WorkgroupPaths { [DispId(50379038), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the workspace folder for the project.</summary>
  [DispId(50379039)]
  string WorkspacePath { [DispId(50379039), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50379039), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Method that returns a custom section (in the form of an XML string) from the project file.</summary>
  /// <param name="Name">
  ///     <summary>Input String that specifies name of the custom section in the project file. If the section with the specified name is not found an error occurs. The following strings can be used to retrieve some of the built-in sections: 'ContentCenterConfig', 'VaultOptions', and 'AutodeskIntent.'</summary>
  /// </param>
  /// <returns />
  [DispId(50379040)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetCustomSection([MarshalAs(UnmanagedType.BStr), In] string Name);

  /// <summary>Method that returns a custom section (in the form of an XML string) from the included project file.</summary>
  /// <param name="Name">
  ///     <summary>Input String that specifies name of the custom section in the included project file. If the section with the specified name is not found or there is no included project, a null string is returned. The following strings can be used to retrieve some of the built-in sections: 'ContentCenterConfig', 'VaultOptions', and 'AutodeskIntent'.</summary>
  /// </param>
  /// <returns />
  [DispId(50379041)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetIncludedCustomSection([MarshalAs(UnmanagedType.BStr), In] string Name);

  /// <summary>Method that removes the DesignProject from the list of available project files. This does not delete the .ipj file on disk. This method fails if the project is currently active.</summary>
  /// <returns />
  [DispId(50379042)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Remove();

  /// <summary>Method that adds or modifies a custom section (in the form of an XML string) in the project file. If a section with the given name is found, the section is replaced, else the section is added.</summary>
  /// <param name="Name">
  ///     <summary>Input String that specifies name of the custom section in the project file. The name should be as unique and human-readable as possible. If a section with this name is found, the existing section is replaced with the input CustomSection string. If not found, a new section is created.</summary>
  /// </param>
  /// <param name="CustomSection">
  ///     <summary>Input String containing an XML string with custom data to be stored in the project file. The name of the section should be included in this XML string, for example 'ApplicationXYZProjectOptions'.</summary>
  /// </param>
  /// <returns />
  [DispId(50379043)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetCustomSection([MarshalAs(UnmanagedType.BStr), In] string Name, [MarshalAs(UnmanagedType.BStr), In] string CustomSection);

  /// <summary>Method that activates the DesignProject. This requires all the documents to be closed in Inventor.</summary>
  /// <param name="SetAsDefaultProject">
  ///     <summary>Optional input Boolean that specifies whether this project should be set as the default project for the next session of Inventor and Apprentice. If not specified, a value of True is used indicating the this project will be set as the default.</summary>
  /// </param>
  /// <returns />
  [DispId(50379044)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Activate([In] bool SetAsDefaultProject = true);

  /// <summary>Read-only property that returns the currently active appearance library.</summary>
  [DispId(50379045)]
  ProjectAssetLibrary ActiveAppearanceLibrary { [DispId(50379045), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the currently active material library.</summary>
  [DispId(50379046)]
  ProjectAssetLibrary ActiveMaterialLibrary { [DispId(50379046), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the collection of appearance libraries associated with this project.</summary>
  [DispId(50379047)]
  ProjectAssetLibraries AppearanceLibraries { [DispId(50379047), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the collection of material libraries associated with this project.</summary>
  [DispId(50379048)]
  ProjectAssetLibraries MaterialLibraries { [DispId(50379048), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the directory in which to look for the Presets path.&amp;nbsp;If set, this value overrides the corresponding directory.</summary>
  [DispId(50379049)]
  string PresetsPath { [DispId(50379049), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50379049), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets and sets whether the presets path is overridden by this project.&amp;nbsp;Setting the property to False clears the override and path in the application option is used.</summary>
  [DispId(50379050)]
  bool PresetsPathOverridden { [DispId(50379050), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50379050), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
