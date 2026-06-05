// Decompiled with JetBrains decompiler
// Type: Inventor.InventorServerObject
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>InventorServer Object.</summary>
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("EF42229B-CAC3-488D-BCC4-C992FC7795AE")]
[DefaultMember("Type")]
[ComImport]
public interface InventorServerObject
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets all the in-memory documents in a collection.</summary>
  [DispId(50331907 /*0x03000103*/)]
  Documents Documents { [DispId(50331907 /*0x03000103*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50331960)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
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

  [DispId(50331928)]
  ModelStateEvents ModelStateEvents { [DispId(50331928), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50331939)]
  ObjectsEnumeratorByVariant Preferences { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50331939), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ApplicationAddIns object. This object provides access to the Add-Ins currently installed.</summary>
  [DispId(50331941)]
  ApplicationAddIns ApplicationAddIns { [DispId(50331941), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50331943)]
  FileLocations FileLocations { [DispId(50331943), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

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
  string CurrentUserAppDataPath { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332024), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50332025)]
  string AllUsersAppDataPath { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332025), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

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

  [DispId(50331936 /*0x03000120*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _DeleteRegistryEntry([MarshalAs(UnmanagedType.BStr), In] string SubKey, [MarshalAs(UnmanagedType.BStr), In] string ValueName, [In] _RegistryHiveTypeEnum RegistryHive);

  [DispId(50331947)]
  bool _CanReplayTranscript { [DispId(50331947), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50331948)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _ReplayTranscript([MarshalAs(UnmanagedType.BStr), In] string TranscriptFileName);

  [DispId(50332003)]
  bool _TranscriptAPIChanges { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332003), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332003), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50331966)]
  DebugInstrumentation _DebugInstrumentation { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50331966), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50331969)]
  object _TestIO { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50331969), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(50331969), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  [DispId(50331980)]
  _AppPerformanceMonitor _AppPerformanceMonitor { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50331980), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50331984 /*0x03000150*/)]
  bool _ForceMigrationOnOpen { [DispId(50331984 /*0x03000150*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50331984 /*0x03000150*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50331985)]
  bool _UpdateAnnotationsOnSheetActivate { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50331985), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50331993)]
  bool _HarvestStylesOnOpen { [DispId(50331993), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50331993), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50332004)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _MigrateStylesLibrary([MarshalAs(UnmanagedType.BStr), In] string LibraryPath, [MarshalAs(UnmanagedType.BStr)] out string Result, out int NumLibraries);

  [DispId(50331994)]
  bool _PurgeStylesOnOpen { [DispId(50331994), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50331994), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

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

  [DispId(50331995)]
  ColorScheme ActiveColorScheme { [DispId(50331995), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50331996)]
  ColorSchemes ColorSchemes { [DispId(50331996), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50331942)]
  iLogicOptions iLogicOptions { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50331942), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50331971)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _GetShapeManagerVersion(out int MajorVersion, out int MinorVersion, out int PointVersion);

  [DispId(50332001)]
  bool _SuppressFileDirtyEvents { [DispId(50332001), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332001), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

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
  string _TranscriptFileName { [DispId(50331945), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50431491)]
  ReferenceKeyEvents ReferenceKeyEvents { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50431491), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332056)]
  string _DefaultPrinter3DName { [DispId(50332056), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332056), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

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

  [DispId(50332068)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool get__DefaultDocType([MarshalAs(UnmanagedType.BStr), In] string FileName, out DocumentTypeEnum Result);

  [DispId(50332066)]
  bool _IsTranscriptingOn { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332066), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332066), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332069)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool _CanMigrateCustomSettings(
    [In] CustomSettingsTypeEnum CustomSettingsType,
    [MarshalAs(UnmanagedType.BStr), In] string FromBuildIdentifier);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332070)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool _MigrateCustomSettings([In] CustomSettingsTypeEnum CustomSettingsType, [MarshalAs(UnmanagedType.BStr), In] string FromBuildIdentifier);

  [DispId(50332071)]
  CustomDataEvents _CustomDataEvents { [DispId(50332071), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332072)]
  bool _LibraryDocumentModifiable { [DispId(50332072), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332072), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50332073)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PluginLicenseManager GetPluginLicenseManager(
    [MarshalAs(UnmanagedType.BStr), In] string ProductKey,
    [MarshalAs(UnmanagedType.BStr), In] string ProductVersion,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BrandingImagePath);

  [DispId(50332074)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PluginLicenseManager GetPluginLicenseManager2([MarshalAs(UnmanagedType.BStr), In] string FeatureId, [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);
}
