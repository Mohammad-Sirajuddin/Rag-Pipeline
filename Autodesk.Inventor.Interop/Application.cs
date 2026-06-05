// Decompiled with JetBrains decompiler
// Type: Inventor.Application
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
[DefaultMember("Type")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("70109AA0-63C1-11D2-B78B-0060B0EC020B")]
[ComImport]
public interface Application
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets all the in-memory documents in a collection.</summary>
  [DispId(50331907 /*0x03000103*/)]
  Documents Documents { [DispId(50331907 /*0x03000103*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50331960)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetTemplateFile(
    [In] DocumentTypeEnum DocumentType,
    [In] SystemOfMeasureEnum SystemOfMeasure = SystemOfMeasureEnum.kDefaultSystemOfMeasure,
    [In] DraftingStandardEnum DraftingStandard = DraftingStandardEnum.kDefault_DraftingStandard,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DocumentSubType);

  /// <summary>Gets the object that encapsulates the version of the current software.</summary>
  [DispId(50331956)]
  SoftwareVersion SoftwareVersion { [DispId(50331956), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ApplicationEvents object. This object supports a set of events that are application-centric.</summary>
  [DispId(50331922)]
  ApplicationEvents ApplicationEvents { [DispId(50331922), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ModelingEvents object. This object supports a set of events that are common to parts and assemblies.</summary>
  [DispId(50332011)]
  ModelingEvents ModelingEvents { [DispId(50332011), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the SketchEvents object. This object supports a set of 2d and 3d sketch-related events that are common to parts, assemblies and drawings.</summary>
  [DispId(50332015)]
  SketchEvents SketchEvents { [DispId(50332015), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the StyleEvents object. This object supports a set of events that relate to styles.</summary>
  [DispId(50332019)]
  StyleEvents StyleEvents { [DispId(50332019), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the RepresentationEvents object. This object supports a set of events related to design view and positional representations that are assembly centric.</summary>
  [DispId(50332016 /*0x03000170*/)]
  RepresentationEvents RepresentationEvents { [DispId(50332016 /*0x03000170*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the AssemblyEvents object. This object supports a set of events that are assembly centric.</summary>
  [DispId(50332012)]
  AssemblyEvents AssemblyEvents { [DispId(50332012), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332067)]
  PublicationEvents _PublicationEvents { [DispId(50332067), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the FileAccessEvents object. This object supports a set of events that are fired as a result of a file being accessed.</summary>
  [DispId(50331924)]
  FileAccessEvents FileAccessEvents { [DispId(50331924), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the ModelStateEvents object.</summary>
  [DispId(50331928)]
  ModelStateEvents ModelStateEvents { [DispId(50331928), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50331939)]
  ObjectsEnumeratorByVariant Preferences { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50331939), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ApplicationAddIns object. This object provides access to the Add-Ins currently installed.</summary>
  [DispId(50331941)]
  ApplicationAddIns ApplicationAddIns { [DispId(50331941), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50331943)]
  FileLocations FileLocations { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50331943), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the TransactionManager object that controls all the database transactions taking place in the system.</summary>
  [DispId(50331944)]
  TransactionManager TransactionManager { [DispId(50331944), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the ChangeManager object. The ChangeManager object manages the processes involved in making changes to data and recording the change process.</summary>
  [DispId(50331991)]
  ChangeManager ChangeManager { [DispId(50331991), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50331951)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _ConstructInternalNameAndFileVersion(
    [MarshalAs(UnmanagedType.BStr), In] string Name,
    [MarshalAs(UnmanagedType.BStr), In] string Number,
    [MarshalAs(UnmanagedType.BStr), In] string Custom,
    [MarshalAs(UnmanagedType.BStr), In] string Revision,
    [MarshalAs(UnmanagedType.BStr)] out string InternalName,
    [MarshalAs(UnmanagedType.BStr)] out string FileVersion);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50331967)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CreateInternalName([MarshalAs(UnmanagedType.BStr), In] string Name, [MarshalAs(UnmanagedType.BStr), In] string Number, [MarshalAs(UnmanagedType.BStr), In] string Custom, [MarshalAs(UnmanagedType.BStr)] out string InternalName);

  /// <summary>Property that returns the Locale Id currently in use in Autodesk Inventor, along with a string name of the language. Calling GetLocaleInfo with the LocaleId should give you further information.</summary>
  [DispId(50331952 /*0x03000130*/)]
  int Locale { [DispId(50331952 /*0x03000130*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the language currently in use in Autodesk Inventor.</summary>
  [DispId(50331953)]
  string LanguageName { [DispId(50331953), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the object through which all transient geometry objects can be constructed.</summary>
  [DispId(50331959)]
  TransientGeometry TransientGeometry { [DispId(50331959), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the object through which all general transient objects are created.</summary>
  [DispId(50331961)]
  TransientObjects TransientObjects { [DispId(50331961), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets/sets the string that identifies the current user. Autodesk Inventor saves its own copy of this name per user and can thus be manipulated without affecting the rest of the OS.</summary>
  [DispId(50331965)]
  string UserName { [DispId(50331965), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50331965), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets the top-level automation pointer to VBA's IDE.</summary>
  [DispId(50331968 /*0x03000140*/)]
  object VBE { [DispId(50331968 /*0x03000140*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns Autodesk Inventor's VBA projects collection.</summary>
  [DispId(50331972)]
  InventorVBAProjects VBAProjects { [DispId(50331972), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the FileManager object.</summary>
  [DispId(50331982)]
  FileManager FileManager { [DispId(50331982), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Constructs and returns the IUnknown object for the specified ProgID or CLSID.</summary>
  /// <param name="ProgIDorCLSID">
  ///     <summary>The class ID (CLSID) or ProgID of the required IUknown object.</summary>
  /// </param>
  /// <returns />
  [DispId(50331987)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.IUnknown)]
  object GetInterfaceObject([MarshalAs(UnmanagedType.BStr), In] string ProgIDorCLSID);

  /// <summary>In 32-bit Autodesk Inventor, this method always returns the same object as GetInterfaceObject.</summary>
  /// <param name="ProgIDorCLSID">
  ///     <summary>_nt_</summary>
  /// </param>
  /// <returns />
  [DispId(50332022)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.IUnknown)]
  object GetInterfaceObject32([MarshalAs(UnmanagedType.BStr), In] string ProgIDorCLSID);

  /// <summary>Property that returns the AssemblyOptions object. The AssemblyOptions object provides access to various assembly related application level options. This is somewhat equivalent to the Assembly tab of the Application Options dialog.</summary>
  [DispId(50331988)]
  AssemblyOptions AssemblyOptions { [DispId(50331988), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the GeneralOptions object. The GeneralOptions object provides access to various application level options. This is somewhat equivalent to the General tab of the Application Options dialog.</summary>
  [DispId(50331989)]
  GeneralOptions GeneralOptions { [DispId(50331989), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the SketchOptions object. The SketchOptions object provides access to various 2D sketch related application level options. This is somewhat equivalent to the 2D Sketch portion on the Sketch tab of the Application Options dialog.</summary>
  [DispId(50331999)]
  SketchOptions SketchOptions { [DispId(50331999), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the PartOptions object. The PartOptions object provides access to various part related application level options. This is somewhat equivalent to the Part tab of the Application Options dialog.</summary>
  [DispId(50332006)]
  PartOptions PartOptions { [DispId(50332006), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the Sketch3DOptions object. The Sketch3DOptions object provides access to various 3D sketch related application level options. This is somewhat equivalent to the 3D Sketch portion on the Sketch tab of the Application Options dialog.</summary>
  [DispId(50332007)]
  Sketch3DOptions Sketch3DOptions { [DispId(50332007), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the DrawingOptions object. The DrawingOptions object provides access to various drawing related application level options. This is somewhat equivalent to the Drawing tab of the Application Options dialog.</summary>
  [DispId(50332021)]
  DrawingOptions DrawingOptions { [DispId(50332021), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the SaveOptions object. The SaveOptions object provides access to various save related application level options. This is somewhat equivalent to the Save tab of the Application Options dialog.</summary>
  [DispId(50332014)]
  SaveOptions SaveOptions { [DispId(50332014), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the FileOptions object. The FileOptions object provides access to various file related application level options. This is somewhat equivalent to the File tab of the Application Options dialog.</summary>
  [DispId(50331997)]
  FileOptions FileOptions { [DispId(50331997), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the Hardware Options.</summary>
  [DispId(50332010)]
  HardwareOptions HardwareOptions { [DispId(50332010), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ContentCenter object.</summary>
  [DispId(50331992)]
  ContentCenter ContentCenter { [DispId(50331992), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the iFeatureOptions object. The iFeatureOptions object provides access to various iFeature related application level options. This is somewhat equivalent to the iFeature tab of the Application Options dialog.</summary>
  [DispId(50332008)]
  iFeatureOptions iFeatureOptions { [DispId(50332008), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the NotebookOptions object. The NotebookOptions object provides access to various notebook related application level options. This is somewhat equivalent to the Notebook tab of the Application Options dialog.</summary>
  [DispId(50332009)]
  NotebookOptions NotebookOptions { [DispId(50332009), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the Display Options.</summary>
  [DispId(50332017)]
  DisplayOptions DisplayOptions { [DispId(50332017), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the MeasureTools object.</summary>
  [DispId(50332018)]
  MeasureTools MeasureTools { [DispId(50332018), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Constructs and returns the Internal Name and Revision Identifier</summary>
  /// <param name="InternalNameToken">
  ///     <summary>_nt_</summary>
  /// </param>
  /// <param name="RevisionIdToken">
  ///     <summary>_nt_</summary>
  /// </param>
  /// <param name="InternalName">
  ///     <summary>_nt_</summary>
  /// </param>
  /// <param name="RevisionId">
  ///     <summary>_nt_</summary>
  /// </param>
  /// <returns />
  [DispId(50332020)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ConstructInternalNameAndRevisionId(
    [MarshalAs(UnmanagedType.BStr), In] string InternalNameToken,
    [MarshalAs(UnmanagedType.BStr), In] string RevisionIdToken,
    [MarshalAs(UnmanagedType.BStr)] out string InternalName,
    [MarshalAs(UnmanagedType.BStr)] out string RevisionId);

  /// <summary>Property that returns the full path where Inventor/Apprentice is installed.</summary>
  [DispId(50332023)]
  string InstallPath { [DispId(50332023), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50332024)]
  string CurrentUserAppDataPath { [DispId(50332024), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50332025)]
  string AllUsersAppDataPath { [DispId(50332025), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the LanguageTools object.</summary>
  [DispId(50332026)]
  LanguageTools LanguageTools { [DispId(50332026), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Boolean property indicating whether Inventor has completed its initialization. This includes initialization of all the Add-ins loaded at startup.This property should be used in conjunction with the ApplicationEvents.OnReady event.</summary>
  [DispId(50331998)]
  bool Ready { [DispId(50331998), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the UnitsOfMeasure object.</summary>
  [DispId(50332029)]
  UnitsOfMeasure UnitsOfMeasure { [DispId(50332029), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the TransientBRep object.</summary>
  [DispId(50331917 /*0x0300010D*/)]
  TransientBRep TransientBRep { [DispId(50331917 /*0x0300010D*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Informs Inventor/Apprentice that a license should be retained for this instance of the application. Used to prevent idle detection from returning the seat license to the license pool. Requires a call to UnreserveLicense with the same ClientID to allow license reclamation to resume.</summary>
  /// <param name="ClientId">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50332031)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ReserveLicense([MarshalAs(UnmanagedType.BStr), In] string ClientId);

  /// <summary>Informs Inventor/Apprentice that normal seat license reclamation can resume. Use this method when extended processing for which a license was reserved completes. Do not use without a previous call to ReserveLicense using the same ClientID.</summary>
  /// <param name="ClientId">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50332032 /*0x03000180*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void UnreserveLicense([MarshalAs(UnmanagedType.BStr), In] string ClientId);

  /// <summary>Gets/Sets whether a file management AddIn is present.</summary>
  [DispId(50332033)]
  bool SupportsFileManagement { [DispId(50332033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the ErrorManager object. This object can be used to get errors that occurred during an API call, add to Inventor's errors or to display them.</summary>
  [DispId(50332035)]
  ErrorManager ErrorManager { [DispId(50332035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the ContentCenterOptions object.</summary>
  [DispId(50332036)]
  ContentCenterOptions ContentCenterOptions { [DispId(50332036), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the StylesManager object.</summary>
  [DispId(50332039)]
  StylesManager StylesManager { [DispId(50332039), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50331933)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool get__IsRegistryEntry([MarshalAs(UnmanagedType.BStr), In] string SubKey, [MarshalAs(UnmanagedType.BStr), In] string ValueName, [In] _RegistryHiveTypeEnum RegistryHive);

  [DispId(50331934)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Struct)]
  object get__RegistryEntry([MarshalAs(UnmanagedType.BStr), In] string SubKey, [MarshalAs(UnmanagedType.BStr), In] string ValueName, [In] _RegistryHiveTypeEnum RegistryHive);

  [DispId(50331935)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _SetRegistryEntry(
    [MarshalAs(UnmanagedType.BStr), In] string SubKey,
    [MarshalAs(UnmanagedType.BStr), In] string ValueName,
    [MarshalAs(UnmanagedType.Struct), In] object Value,
    [In] _RegistryHiveTypeEnum RegistryHive,
    [In] bool RefreshWithEntry);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50331936 /*0x03000120*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _DeleteRegistryEntry([MarshalAs(UnmanagedType.BStr), In] string SubKey, [MarshalAs(UnmanagedType.BStr), In] string ValueName, [In] _RegistryHiveTypeEnum RegistryHive);

  [DispId(50331947)]
  bool _CanReplayTranscript { [DispId(50331947), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50331948)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _ReplayTranscript([MarshalAs(UnmanagedType.BStr), In] string TranscriptFileName);

  [DispId(50332003)]
  bool _TranscriptAPIChanges { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332003), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332003), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50331966)]
  DebugInstrumentation _DebugInstrumentation { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50331966), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50331969)]
  object _TestIO { [DispId(50331969), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(50331969), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  [DispId(50331980)]
  _AppPerformanceMonitor _AppPerformanceMonitor { [DispId(50331980), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50331984 /*0x03000150*/)]
  bool _ForceMigrationOnOpen { [DispId(50331984 /*0x03000150*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50331984 /*0x03000150*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50331985)]
  bool _UpdateAnnotationsOnSheetActivate { [DispId(50331985), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50331993)]
  bool _HarvestStylesOnOpen { [DispId(50331993), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50331993), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332004)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _MigrateStylesLibrary([MarshalAs(UnmanagedType.BStr), In] string LibraryPath, [MarshalAs(UnmanagedType.BStr)] out string Result, out int NumLibraries);

  [DispId(50331994)]
  bool _PurgeStylesOnOpen { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50331994), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50331994), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332005)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _LogExceptionDump([In] ref int Value);

  [DispId(50331986)]
  TestManager TestManager { [DispId(50331986), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the design project manager object.</summary>
  [DispId(50332002)]
  DesignProjectManager DesignProjectManager { [DispId(50332002), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the Presentation Options.</summary>
  [DispId(50332048 /*0x03000190*/)]
  PresentationOptions PresentationOptions { [DispId(50332048 /*0x03000190*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets the library whose contents is listed in the appearances drop-down list in the QAT (Quick Access Toolbar)_at the top of the Inventor window.&amp;nbsp;The initial active appearance is defined by the active project.&amp;nbsp;Using this property you can override the project appearance.&amp;nbsp;When a new project is activated the active appearance will be determined by the activated project.</summary>
  [DispId(50332051)]
  AssetLibrary ActiveAppearanceLibrary { [DispId(50332051), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50332051), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the library whose contents is listed in the materials drop-down list in the QAT(Quick Access Toolbar) at the top of the Inventor window.</summary>
  [DispId(50332052)]
  AssetLibrary ActiveMaterialLibrary { [DispId(50332052), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50332052), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets AssetLibraries collection object. This collection provides access to the all of the appearance and material libraries.</summary>
  [DispId(50332053)]
  AssetLibraries AssetLibraries { [DispId(50332053), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the set of favorite assets. This includes both appearance and material assets.</summary>
  [DispId(50332054)]
  AssetsEnumerator FavoriteAssets { [DispId(50332054), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the units that are used in the user interface when working with materials.</summary>
  [DispId(50332055)]
  MaterialDisplayUnitsEnum MaterialDisplayUnits { [DispId(50332055), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332055), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the ColorScheme that is currently active.</summary>
  [DispId(50331995)]
  ColorScheme ActiveColorScheme { [DispId(50331995), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ColorSchemes object. The ColorSchemes object provides access to the color schemes. This is somewhat equivalent to the Colors tab of the Application Options dialog.</summary>
  [DispId(50331996)]
  ColorSchemes ColorSchemes { [DispId(50331996), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50331942)]
  iLogicOptions iLogicOptions { [DispId(50331942), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50331971)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _GetShapeManagerVersion(out int MajorVersion, out int MinorVersion, out int PointVersion);

  [DispId(50332001)]
  bool _SuppressFileDirtyEvents { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332001), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332001), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50431489)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string LicenseChallenge();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50431490)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void LicenseResponse([MarshalAs(UnmanagedType.BStr), In] string Response);

  [DispId(50331945)]
  string _TranscriptFileName { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50331945), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50431491)]
  ReferenceKeyEvents ReferenceKeyEvents { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50431491), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332056)]
  string _DefaultPrinter3DName { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332056), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50332056), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(50332064 /*0x030001A0*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool get__IsFileVersionSupported([MarshalAs(UnmanagedType.BStr), In] string FileName);

  [DispId(50332057)]
  bool _IsReplayingTranscript { [DispId(50332057), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332065)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool get__IsInventorFile([MarshalAs(UnmanagedType.BStr), In] string FileName);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332068)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool get__DefaultDocType([MarshalAs(UnmanagedType.BStr), In] string FileName, out DocumentTypeEnum Result);

  [DispId(50332066)]
  bool _IsTranscriptingOn { [DispId(50332066), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332066), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50332069)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool _CanMigrateCustomSettings(
    [In] CustomSettingsTypeEnum CustomSettingsType,
    [MarshalAs(UnmanagedType.BStr), In] string FromBuildIdentifier);

  [DispId(50332070)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool _MigrateCustomSettings([In] CustomSettingsTypeEnum CustomSettingsType, [MarshalAs(UnmanagedType.BStr), In] string FromBuildIdentifier);

  [DispId(50332071)]
  CustomDataEvents _CustomDataEvents { [DispId(50332071), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332072)]
  bool _LibraryDocumentModifiable { [DispId(50332072), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332072), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50332073)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PluginLicenseManager GetPluginLicenseManager(
    [MarshalAs(UnmanagedType.BStr), In] string ProductKey,
    [MarshalAs(UnmanagedType.BStr), In] string ProductVersion,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BrandingImagePath);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332074)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PluginLicenseManager GetPluginLicenseManager2([MarshalAs(UnmanagedType.BStr), In] string FeatureId, [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);

  /// <summary>Gets the active Document.</summary>
  [DispId(50331905 /*0x03000101*/)]
  _Document ActiveDocument { [DispId(50331905 /*0x03000101*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the current in-place editing document.</summary>
  [DispId(50332027)]
  _Document ActiveEditDocument { [DispId(50332027), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the type of the active document.</summary>
  [DispId(50331906 /*0x03000102*/)]
  DocumentTypeEnum ActiveDocumentType { [DispId(50331906 /*0x03000102*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the active view.</summary>
  [DispId(50331910 /*0x03000106*/)]
  View ActiveView { [DispId(50331910 /*0x03000106*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets all the open Views in a collection.</summary>
  [DispId(50331911 /*0x03000107*/)]
  ViewsEnumerator Views { [DispId(50331911 /*0x03000107*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Shuts down the application.</summary>
  /// <returns />
  [DispId(50331913 /*0x03000109*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Quit();

  /// <summary>Gets/Sets the caption on the Application's frame window.</summary>
  [DispId(50331914 /*0x0300010A*/)]
  string Caption { [DispId(50331914 /*0x0300010A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50331914 /*0x0300010A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Obtains the position and size of the application's main frame window.</summary>
  /// <param name="Top">
  ///     <summary>Output Long that specifies the top of the application's main frame window.</summary>
  /// </param>
  /// <param name="Left">
  ///     <summary>Output Long that specifies the left position of the application's main frame window.</summary>
  /// </param>
  /// <param name="Height">
  ///     <summary>Output that indicates how you are handling the event.</summary>
  /// </param>
  /// <param name="Width">
  ///     <summary>Output Long that specifies the width of the application's main frame window.</summary>
  /// </param>
  /// <returns />
  [DispId(50331915 /*0x0300010B*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetAppFrameExtents(out int Top, out int Left, out int Height, out int Width);

  /// <summary>Obtains the position and size of the Application's MDI client area.</summary>
  /// <param name="Top">
  ///     <summary />
  /// </param>
  /// <param name="Left">
  ///     <summary />
  /// </param>
  /// <param name="Height">
  ///     <summary />
  /// </param>
  /// <param name="Width">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50332162 /*0x03000202*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetMDIClientAreaExtents(out int Top, out int Left, out int Height, out int Width);

  /// <summary>Gets/Sets the visibility of this application.</summary>
  [DispId(50331916 /*0x0300010C*/)]
  bool Visible { [DispId(50331916 /*0x0300010C*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50331916 /*0x0300010C*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50331926)]
  bool IsCIPEnabled { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50331926), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50331927)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void WriteCIPWaypoint([MarshalAs(UnmanagedType.BStr), In] string WaypointData);

  [DispId(50332178)]
  string ADPSessionId { [DispId(50332178), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50332179)]
  string ADPDeviceId { [DispId(50332179), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the Application main window's HWND.</summary>
  [DispId(50331946)]
  int MainFrameHWND { [DispId(50331946), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the CommandManager object.</summary>
  [DispId(50331949)]
  CommandManager CommandManager { [DispId(50331949), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets/Sets the property that deals with the application's ability to add files to the MRU list.</summary>
  [DispId(50331925)]
  bool MRUEnabled { [DispId(50331925), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50331925), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the property that turns display of the application's MRU list on and off.</summary>
  [DispId(50332030)]
  bool MRUDisplay { [DispId(50332030), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332030), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the HelpManager object that provides access to the help-related activity taking place in the system.</summary>
  [DispId(50331950)]
  HelpManager HelpManager { [DispId(50331950), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets/Sets the Boolean flag that controls whether an operation will proceed without prompting (if that gets required...e.g.: error message dismissal). If Inventor is running visible, this property is FALSE by default.</summary>
  [DispId(50331954)]
  bool SilentOperation { [DispId(50331954), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50331954), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the object that is currently open for edit within the Autodesk Inventor user interface.</summary>
  [DispId(50331958)]
  object ActiveEditObject { [DispId(50331958), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets/Sets the Status Bar text in first pane of the Application's Main frame.</summary>
  [DispId(50331962)]
  string StatusBarText { [DispId(50331962), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50331962), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(50331963)]
  Environments Environments { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50331963), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50331979)]
  EnvironmentBaseCollection EnvironmentBaseCollection { [DispId(50331979), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50331964)]
  Environment ActiveEnvironment { [DispId(50331964), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets/Sets the distance between the top of the screen and top of the frame window.</summary>
  [DispId(50331973)]
  int Top { [DispId(50331973), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50331973), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the distance between the left edge of the screen and left edge of the frame window.</summary>
  [DispId(50331974)]
  int Left { [DispId(50331974), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50331974), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets Height edge of the frame window.</summary>
  [DispId(50331975)]
  int Height { [DispId(50331975), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50331975), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the Width the frame window.</summary>
  [DispId(50331976)]
  int Width { [DispId(50331976), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50331976), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the frame windows state.</summary>
  [DispId(50331978)]
  WindowsSizeEnum WindowState { [DispId(50331978), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50331978), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50331977)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Move([In] ref int Top, [In] ref int Left, [In] ref int Height, [In] ref int Width);

  /// <summary>Gets and sets whether the screen is updated (redrawn) during a series of actions. Turn off screen updating while a series of actions are performed so that the screen is not redrawn after each action. Remember to turn screen updating on to update the screen.</summary>
  [DispId(50332028)]
  bool ScreenUpdating { [DispId(50332028), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332028), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that creates a new FileDialog object. The FileDialog object is similar to the Microsoft common dialog control and allows you to reuse the Inventor open and save dialogs.</summary>
  /// <param name="Dialog">
  ///     <summary>Output FileDialog object.</summary>
  /// </param>
  /// <returns />
  [DispId(50331981)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CreateFileDialog([MarshalAs(UnmanagedType.Interface)] out FileDialog Dialog);

  /// <summary>Gets the UserInterfaceManager object. The UserInterfaceManager object is the starting point for UI and environment control, providing access to available environments, command bars, browsers, panel bars, toolbars etc.</summary>
  [DispId(50331990)]
  UserInterfaceManager UserInterfaceManager { [DispId(50331990), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the ThemeManager object.</summary>
  [DispId(50332169 /*0x03000209*/)]
  ThemeManager ThemeManager { [DispId(50332169 /*0x03000209*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332185)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  LicenseManager get_LicenseManager([MarshalAs(UnmanagedType.BStr), In] string __MIDL__Application0000);

  /// <summary>Method that creates a new ProgressBar object. The progress bar is not immediately displayed. Calling the UpdateProgress method for the first time causes the bar to display.</summary>
  /// <param name="DisplayInStatusBar">
  ///     <summary>Input Boolean that specifies whether the progress bar should be displayed in the status bar or as a dialog.</summary>
  /// </param>
  /// <param name="NumberOfSteps">
  ///     <summary>Input long that specifies the number of steps for the progress bar. The ProgressBar.UpdateProgress method should be called as many times as this value.</summary>
  /// </param>
  /// <param name="Title">
  ///     <summary>Input String that specifies the title for the progress bar.</summary>
  /// </param>
  /// <param name="AllowCancel">
  ///     <summary>Optional input Boolean that specifies whether the progress bar should display a cancel button for the user to cancel the operation. If specified to be True, the ProgressBar.OnCancel event is fired when the user chooses to cancel the operation. The client should abort their operation and close the progress bar when this event is fired.</summary>
  /// </param>
  /// <param name="HWND">
  ///     <summary>Optional input Long that specifies the hwnd of the parent dialog that is launching the progress bar. If not specified, the active Inventor application's hwnd is used. This argument is not applicable if the DisplayInStatusBar argument is set to True.</summary>
  /// </param>
  /// <returns />
  [DispId(50332034)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ProgressBar CreateProgressBar(
    [In] bool DisplayInStatusBar,
    [In] int NumberOfSteps,
    [MarshalAs(UnmanagedType.BStr), In] string Title,
    [In] bool AllowCancel = false,
    [In] int HWND = 0);

  /// <summary>Property that returns the FileUIEvents object. This object supports a set of events that are fired in reaction to certain user interface actions.</summary>
  [DispId(50331923)]
  FileUIEvents FileUIEvents { [DispId(50331923), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the object that fires the Camera related events.</summary>
  [DispId(50332040)]
  CameraEvents CameraEvents { [DispId(50332040), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332037)]
  bool FlythroughMode3Dx { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332037), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332037), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50332038)]
  bool CameraRollMode3Dx { [DispId(50332038), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332038), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the property that turns display of the application's Open Documents list on and off.</summary>
  [DispId(50332041)]
  bool OpenDocumentsDisplay { [DispId(50332041), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332041), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332042)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool Login();

  [DispId(50332043)]
  StatusEnum SubscriptionStatus { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332043), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the language code used to describe the current language being used by Inventor. The code is returned in the form of an EITF language code. The following codes can be returned by Inventor:
  /// Brazilian Portuguese: pt-BR
  /// Czech: cs-CZ
  /// English: en-US
  /// French: fr-FR
  /// German: de-DE
  /// Italian: it-IT
  /// Japanese: ja-JP
  /// Korean: ko-KR
  /// Polish: pl-PL
  /// Russian: ru-RU
  /// Simplified Chinese: zh-CN
  /// Spanish: es-ES
  /// Traditional Chinese: zh-TW </summary>
  [DispId(50332044)]
  string LanguageCode { [DispId(50332044), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332045)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ShowMyHomeWindow([MarshalAs(UnmanagedType.Struct), In, Optional] object ContentTypeOrURL);

  [DispId(50332047)]
  TutorialsManager TutorialsManager { [DispId(50332047), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332049)]
  WebViews WebViews { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332049), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332050)]
  WebView ActiveWebView { [DispId(50332050), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332160 /*0x03000200*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  StatusEnum GetSubscriptionEnablerStatus([MarshalAs(UnmanagedType.BStr), In] string VersionNumber);

  /// <summary>Read-only property that returns the WebBrowserDialogs collection object.</summary>
  [DispId(50332161 /*0x03000201*/)]
  WebBrowserDialogs WebBrowserDialogs { [DispId(50332161 /*0x03000201*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Creates a Factory Table dialog.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String that indicates the full filename of an ipart/iassembly document.</summary>
  /// </param>
  /// <returns />
  [DispId(50332163 /*0x03000203*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FactoryTableDialog CreateFactoryTableDialog([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Read-only property that indicates whether Application is in 3D print preview mode.</summary>
  [DispId(50332164 /*0x03000204*/)]
  bool IsIn3dPrintMode { [DispId(50332164 /*0x03000204*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332165 /*0x03000205*/)]
  bool AllowDataCollectionForAnalyticsPrograms { [DispId(50332165 /*0x03000205*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns an array of strings indicating the versions can be used to compare the commands with selected version.</summary>
  [DispId(50332166 /*0x03000206*/)]
  string[] AvailableComparisonVersions { [DispId(50332166 /*0x03000206*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] get; }

  /// <summary>Read-write property that gets and sets the comparison version for commands. When set a comparison version, the commands will show additional info against the version (like whether a command is introduced/updated later than the version). The AvailableComparison.</summary>
  [DispId(50332167 /*0x03000207*/)]
  string ComparisonVersion { [DispId(50332167 /*0x03000207*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50332167 /*0x03000207*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Method that refreshes the ribbon controls display when the comparison is set.</summary>
  /// <returns />
  [DispId(50332168 /*0x03000208*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RefreshRibbonForComparison();

  /// <summary>Read-only property that returns the active ViewFrame object.</summary>
  [DispId(50332176 /*0x03000210*/)]
  ViewFrame ActiveViewFrame { [DispId(50332176 /*0x03000210*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the ViewFramesEnumerator collection object.</summary>
  [DispId(50332177)]
  ViewFramesEnumerator ViewFrames { [DispId(50332177), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that exports the Application Options to an XML file.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String value to specify the full filename of the XML file to export the Application Options to.</summary>
  /// </param>
  /// <returns />
  [DispId(50332180)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExportApplicationOptions([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Method that imports the Application Options from an XML file.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String value to specify the full filename of the XML file to import the Application Options from.</summary>
  /// </param>
  /// <returns />
  [DispId(50332181)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ImportApplicationOptions([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Method that sets the Application Options using AutoCAD related settings.</summary>
  /// <returns />
  [DispId(50332182)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void UseAutoCADRelatedSettings();

  /// <summary>Method that sets the Application Options using Inventor Settings.</summary>
  /// <returns />
  [DispId(50332183)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void UseInventorSettings();

  /// <summary>Read-only property that returns ClientResourceMaps object.</summary>
  [DispId(50332184)]
  ClientResourceMaps ClientResourceMaps { [DispId(50332184), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that gets the MaterialX string from an Asset.</summary>
  /// <param name="Asset">
  ///     <summary>Input Asset object from  which to generate the MaterialX string.</summary>
  /// </param>
  /// <param name="converterOptions">
  ///     <summary>Optional input NameValueMap that specifies more info to determine how to get the materialx string. Currently this is ignored.</summary>
  /// </param>
  /// <returns />
  [DispId(50332186)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetMaterialXFromAsset([MarshalAs(UnmanagedType.Interface), In] Asset Asset, [MarshalAs(UnmanagedType.Struct), In, Optional] object converterOptions);

  /// <summary>Read-only property that returns whether a user has logged in the online services or not.</summary>
  [DispId(50332187)]
  bool LoggedIn { [DispId(50332187), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the login user Id(this is the same as the A360 oxygen Id). This returns empty string if has not logged in.</summary>
  [DispId(50332188)]
  string LoginUserId { [DispId(50332188), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Read-only property that returns the online services login user name. This returns empty string if has not logged in.</summary>
  [DispId(50332189)]
  string LoginUserName { [DispId(50332189), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }
}
