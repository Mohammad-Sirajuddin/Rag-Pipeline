// Decompiled with JetBrains decompiler
// Type: Inventor.FileLocations
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Please Note =========================================================== While this object is still accessible, it is now hidden by default. Please use the Design Project APIs instead (see sample code below). Object that provides access to the current, active Project being used by Autodesk Inventor. A Project is an organization of 'file locations.'</summary>
[Guid("0BF73FD9-1253-11D3-B789-0060B0F159EF")]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface FileLocations
{
  /// <summary>Gets/Sets the Workspace directory for the Project.</summary>
  [DispId(50339585)]
  string Workspace { [DispId(50339585), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50339585), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(50339586)]
  bool _WorkspaceActive { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50339586), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50339586), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50339587)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _Locals(out int NumLocals, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In, Out] ref string[] Names, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In, Out] ref string[] Paths);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50339588)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _RemoveLocal([MarshalAs(UnmanagedType.BStr), In] string Name);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50339589)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _AddLocal([MarshalAs(UnmanagedType.BStr), In] string Name, [MarshalAs(UnmanagedType.BStr), In] string Path, [In] int Index);

  [DispId(50339590)]
  bool _LocalsActive { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50339590), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50339590), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Obtains the list of all workgroup paths along with their logical names.</summary>
  /// <param name="NumWorkGroups">
  ///     <summary>Output Long that specifies the number of workgroups.</summary>
  /// </param>
  /// <param name="Names">
  ///     <summary>Input/output String value that specifies the names of the workgroup paths.</summary>
  /// </param>
  /// <param name="Paths">
  ///     <summary>Input/output String that specifies the workgroups to add.</summary>
  /// </param>
  /// <returns />
  [DispId(50339591)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Workgroups(out int NumWorkGroups, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In, Out] ref string[] Names, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In, Out] ref string[] Paths);

  /// <summary>Method that removes a given Workgroup path, given its name.</summary>
  /// <param name="Name">
  ///     <summary>Input String that specifies the Workgroup's name.</summary>
  /// </param>
  /// <returns />
  [DispId(50339592)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemoveWorkgroup([MarshalAs(UnmanagedType.BStr), In] string Name);

  /// <summary>Adds a given Workgroup path with its name at a specific position in the list.</summary>
  /// <param name="Name">
  ///     <summary>Input String that specifies the work group path name.</summary>
  /// </param>
  /// <param name="Path">
  ///     <summary>Input String that specifies the work group path to add.</summary>
  /// </param>
  /// <param name="Index">
  ///     <summary>Input Long value that specifies the position in which to add the work group path name.</summary>
  /// </param>
  /// <returns />
  [DispId(50339593)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AddWorkgroup([MarshalAs(UnmanagedType.BStr), In] string Name, [MarshalAs(UnmanagedType.BStr), In] string Path, [In] int Index);

  [DispId(50339594)]
  bool _WorkgroupsActive { [DispId(50339594), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50339594), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Obtains the list of all Library paths along with their logical names.</summary>
  /// <param name="NumLibraries">
  ///     <summary>Output Long that specifies the number of libraries.</summary>
  /// </param>
  /// <param name="Names">
  ///     <summary>Input/output String value that specifies the names of the libraries.</summary>
  /// </param>
  /// <param name="Paths">
  ///     <summary>Input/output String that specifies the library paths to add.</summary>
  /// </param>
  /// <returns />
  [DispId(50339595)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Libraries(out int NumLibraries, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In, Out] ref string[] Names, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In, Out] ref string[] Paths);

  /// <summary>Method that removes a given Library path, given its name.</summary>
  /// <param name="Name">
  ///     <summary>Input String that specifies the name of the library.</summary>
  /// </param>
  /// <returns />
  [DispId(50339596)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemoveLibrary([MarshalAs(UnmanagedType.BStr), In] string Name);

  /// <summary>Adds a given library path with its name at a specific position in the list.</summary>
  /// <param name="Name">
  ///     <summary>Input String that specifies the name of the library.</summary>
  /// </param>
  /// <param name="Path">
  ///     <summary>Input String that specifies the library path to add.</summary>
  /// </param>
  /// <returns />
  [DispId(50339597)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AddLibrary([MarshalAs(UnmanagedType.BStr), In] string Name, [MarshalAs(UnmanagedType.BStr), In] string Path);

  [DispId(50339610)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string _GetLibraryVault([MarshalAs(UnmanagedType.BStr), In] string LibraryName);

  [DispId(50339611)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _SetLibraryVault([MarshalAs(UnmanagedType.BStr), In] string LibraryName, [MarshalAs(UnmanagedType.BStr), In] string VaultPath);

  /// <summary>Gets/Sets the directory in which to look for the Project Files that can be used in Inventor sessions.</summary>
  [DispId(50339598)]
  string FileLocationsFilesDir { [DispId(50339598), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50339598), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets/Sets the currently active Project File.</summary>
  [DispId(50339599)]
  string FileLocationsFile { [DispId(50339599), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50339599), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(50339600)]
  bool _CurrentSettingsDirty { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50339600), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50339601)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _ApplyCurrentSettings();

  [DispId(50339602)]
  bool _Dirty { [DispId(50339602), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50339603)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _Save();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50339604)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _SaveAs([MarshalAs(UnmanagedType.BStr), In] string LocationsFile);

  /// <summary>Finds the file location in which a given fully qualified filename will be found using the current resolution rules.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String value that specifies the full filename of the file to locate.</summary>
  /// </param>
  /// <param name="RepositoryName">
  ///     <summary>Output String that indicates the name of the repository in which the specified filename is located.</summary>
  /// </param>
  /// <param name="Type">
  ///     <summary>Output that defines the type of location.</summary>
  /// </param>
  /// <returns />
  [DispId(50339605)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void FindInLocations([MarshalAs(UnmanagedType.BStr), In] string FullFileName, [MarshalAs(UnmanagedType.BStr)] out string RepositoryName, out LocationTypeEnum Type);

  /// <summary>Finds the file location in which a given logical filename will be found using the current resolution rules.</summary>
  /// <param name="RelativeFileName">
  ///     <summary>Input String value that specifies the relative path and filename of the reference.</summary>
  /// </param>
  /// <param name="LibraryName">
  ///     <summary>Input String value that specifies the name of the library.</summary>
  /// </param>
  /// <param name="RepositoryName">
  ///     <summary>Output String that indicates the name of the repository in which the specified filename is located.</summary>
  /// </param>
  /// <param name="Type">
  ///     <summary>Output that defines the type of location.</summary>
  /// </param>
  /// <returns />
  [DispId(50339606)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void FindLogicalInLocations(
    [MarshalAs(UnmanagedType.BStr), In] string RelativeFileName,
    [MarshalAs(UnmanagedType.BStr), In] string LibraryName,
    [MarshalAs(UnmanagedType.BStr)] out string RepositoryName,
    out LocationTypeEnum Type);

  /// <summary>Method that obtains the list of all the project files available to Autodesk Inventor.</summary>
  /// <param name="NumProjectFiles">
  ///     <summary>Output Long that specifies the number of project files available.</summary>
  /// </param>
  /// <param name="ProjectFileNamePaths">
  ///     <summary>String containing the filenames of the project files available.</summary>
  /// </param>
  /// <returns />
  [DispId(50339607)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ProjectFiles(out int NumProjectFiles, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In, Out] ref string[] ProjectFileNamePaths);

  [DispId(50339608)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetVaultData(
    [MarshalAs(UnmanagedType.BStr)] out string VaultServer,
    [MarshalAs(UnmanagedType.BStr)] out string VaultName,
    [MarshalAs(UnmanagedType.BStr)] out string VaultProject,
    [MarshalAs(UnmanagedType.BStr)] out string StreamlineWatchFolder);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50339609)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetVaultData(
    [MarshalAs(UnmanagedType.BStr), In] string VaultServer,
    [MarshalAs(UnmanagedType.BStr), In] string VaultName,
    [MarshalAs(UnmanagedType.BStr), In] string VaultProject,
    [MarshalAs(UnmanagedType.BStr), In] string StreamlineWatchFolder);

  [DispId(50339612)]
  string ContentCenterPath { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50339612), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50339612), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(50339613)]
  string TemplatesPath { [DispId(50339613), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50339613), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(50339614)]
  string DesignDataPath { [DispId(50339614), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50339614), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(50339615)]
  string PresetsPath { [DispId(50339615), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50339615), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }
}
