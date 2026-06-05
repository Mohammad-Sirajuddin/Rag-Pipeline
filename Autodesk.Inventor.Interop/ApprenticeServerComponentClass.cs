// Decompiled with JetBrains decompiler
// Type: Inventor.ApprenticeServerComponentClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FCanCreate)]
[ClassInterface(ClassInterfaceType.None)]
[Guid("C343ED84-A129-11D3-B799-0060B0F159EF")]
[ComImport]
public class ApprenticeServerComponentClass : 
  ApprenticeServer,
  ApprenticeServerComponent,
  IRxApprenticeServer,
  IPersistFile
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public extern ApprenticeServerComponentClass();

  [DispId(2130706435 /*0x7F000003*/)]
  public virtual extern ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50341122)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  public virtual extern ApprenticeServerDocument Open([MarshalAs(UnmanagedType.BStr), In] string FullDocumentName);

  [DispId(50341158)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  public virtual extern ApprenticeServerDocument OpenWithOptions(
    [MarshalAs(UnmanagedType.BStr), In] string FullDocumentName,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Options);

  [DispId(50341123)]
  public virtual extern ApprenticeServerDocument Document { [DispId(50341123), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50341124)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void Close();

  [DispId(50341166)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void Close2([In] bool ForceDependentsToClose = false);

  [DispId(50341125)]
  public virtual extern FileLocations FileLocations { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50341125), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50341126)]
  public virtual extern FileSaveAs FileSaveAs { [DispId(50341126), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50341131)]
  public virtual extern ApplicationAddIns ApplicationAddIns { [DispId(50341131), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50341127)]
  public virtual extern bool MultiUsersEnabled { [DispId(50341127), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50341127), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50341148)]
  public virtual extern MultiUserModeEnum MultiUserMode { [DispId(50341148), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50341148), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50341149)]
  public virtual extern bool MultiUserExternallyManaged { [DispId(50341149), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50341149), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50341134)]
  public virtual extern SoftwareVersion SoftwareVersion { [DispId(50341134), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50341137)]
  public virtual extern string UserName { [DispId(50341137), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50341137), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(50341135)]
  public virtual extern TransientGeometry TransientGeometry { [DispId(50341135), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50341136)]
  public virtual extern bool DisplayAffinity { [DispId(50341136), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50341136), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50341147)]
  public virtual extern FileManager FileManager { [DispId(50341147), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50341151)]
  public virtual extern FileOptions FileOptions { [DispId(50341151), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50341152)]
  public virtual extern int Locale { [DispId(50341152), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50341156)]
  public virtual extern DisplayOptions DisplayOptions { [DispId(50341156), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50341157)]
  public virtual extern HardwareOptions HardwareOptions { [DispId(50341157), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50341159)]
  public virtual extern string InstallPath { [DispId(50341159), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50341163)]
  public virtual extern DesignProjectManager DesignProjectManager { [DispId(50341163), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50341160)]
  public virtual extern string CurrentUserAppDataPath { [DispId(50341160), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50341161)]
  public virtual extern string AllUsersAppDataPath { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50341161), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50341162)]
  public virtual extern TransientObjects TransientObjects { [DispId(50341162), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50341145)]
  public virtual extern FileAccessEvents FileAccessEvents { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50341145), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50341164)]
  public virtual extern ReferenceKeyEvents ReferenceKeyEvents { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50341164), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50341138)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern bool get__IsRegistryEntry(
    [MarshalAs(UnmanagedType.BStr), In] string SubKey,
    [MarshalAs(UnmanagedType.BStr), In] string ValueName,
    [In] _RegistryHiveTypeEnum RegistryHive);

  [DispId(50341139)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Struct)]
  public virtual extern object get__RegistryEntry(
    [MarshalAs(UnmanagedType.BStr), In] string SubKey,
    [MarshalAs(UnmanagedType.BStr), In] string ValueName,
    [In] _RegistryHiveTypeEnum RegistryHive);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50341140)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void _SetRegistryEntry(
    [MarshalAs(UnmanagedType.BStr), In] string SubKey,
    [MarshalAs(UnmanagedType.BStr), In] string ValueName,
    [MarshalAs(UnmanagedType.Struct), In] object Value,
    [In] _RegistryHiveTypeEnum RegistryHive,
    [In] bool RefreshWithEntry);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50341141)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void _DeleteRegistryEntry(
    [MarshalAs(UnmanagedType.BStr), In] string SubKey,
    [MarshalAs(UnmanagedType.BStr), In] string ValueName,
    [In] _RegistryHiveTypeEnum RegistryHive);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50341143)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void _DisplayHelpTopic([MarshalAs(UnmanagedType.BStr), In] string FileName, [MarshalAs(UnmanagedType.BStr), In] string TopicName);

  [DispId(50341144)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void _DisplayHelpContext([MarshalAs(UnmanagedType.BStr), In] string FileName, [In] int Context);

  [DispId(50341142)]
  public virtual extern DebugInstrumentation _DebugInstrumentation { [DispId(50341142), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50341146)]
  public virtual extern _AppPerformanceMonitor _AppPerformanceMonitor { [DispId(50341146), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50341155)]
  public virtual extern bool IndirectReferences { [DispId(50341155), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50341155), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50341150)]
  public virtual extern TestManager TestManager { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50341150), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50341153)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern bool _GetStylesLibraryLockStatus([MarshalAs(UnmanagedType.BStr), In] string StylesLibraryLocation);

  [DispId(50341154)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void _SetStylesLibraryLockStatus([MarshalAs(UnmanagedType.BStr), In] string FileName, [In] bool bLock);

  [DispId(50341165)]
  public virtual extern HelpManager HelpManager { [DispId(50341165), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  public virtual extern IRxComponentDocument IRxApprenticeServer_Open([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  public virtual extern IRxComponentDocument IRxApprenticeServer_Document { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApprenticeServer_Close();

  public virtual extern IRxFileAndReferences FileAndReferences { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  public virtual extern IRxFileLocations IRxApprenticeServer_FileLocations { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  public virtual extern IRxFileSaveAs IRxApprenticeServer_FileSaveAs { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  public virtual extern sbyte IRxApprenticeServer_MultiUsersEnabled { [TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void _MinimizeFileSize([MarshalAs(UnmanagedType.BStr), In] string FullFileName, [In] int NumVersionsToKeep);

  public virtual extern int _NumberOfVersionsKept { [TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void _FileAlreadyOpen(
    [MarshalAs(UnmanagedType.BStr), In] string FullFileName,
    out sbyte pbAlreadyOpen,
    out sbyte pbOpenInThisProcess);

  public virtual extern int _MajorVersion { [TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  public virtual extern int _MinorVersion { [TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  public virtual extern IRxTransientGeometry IRxApprenticeServer_TransientGeometry { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void GetClassID(out Guid pClassID);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IsDirty();

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void Load([MarshalAs(UnmanagedType.LPWStr), In] string pszFileName, [In] uint dwMode);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void Save([MarshalAs(UnmanagedType.LPWStr), In] string pszFileName, [In] int fRemember);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void SaveCompleted([MarshalAs(UnmanagedType.LPWStr), In] string pszFileName);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void GetCurFile([MarshalAs(UnmanagedType.LPWStr)] out string ppszFileName);
}
