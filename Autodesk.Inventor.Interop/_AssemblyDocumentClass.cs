// Decompiled with JetBrains decompiler
// Type: Inventor._AssemblyDocumentClass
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

[Guid("E60F81E1-49B3-11D0-93C3-7E0706000000")]
[ComSourceInterfaces("Inventor._VbaImplementationAssemblyEvents\0\0")]
[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[DefaultMember("Type")]
[ComImport]
public class _AssemblyDocumentClass : 
  AssemblyDocument,
  _AssemblyDocument,
  _VbaImplementationAssemblyEvents_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern _AssemblyDocumentClass();

  [DispId(0)]
  public virtual extern ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(50332172 /*0x0300020C*/)]
  public virtual extern DocumentTypeEnum DocumentType { [DispId(50332172 /*0x0300020C*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332161 /*0x03000201*/)]
  public virtual extern string DisplayName { [DispId(50332161 /*0x03000201*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50332161 /*0x03000201*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(50332261)]
  public virtual extern bool DisplayNameOverridden { [DispId(50332261), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332261), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50332236)]
  public virtual extern File File { [DispId(50332236), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332237)]
  public virtual extern string FullDocumentName { [DispId(50332237), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50332238)]
  public virtual extern bool Open { [DispId(50332238), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332239)]
  public virtual extern DocumentDescriptorsEnumerator ReferencedDocumentDescriptors { [DispId(50332239), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332240 /*0x03000250*/)]
  public virtual extern DocumentsEnumerator ReferencedDocuments { [DispId(50332240 /*0x03000250*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332241)]
  public virtual extern DocumentsEnumerator ReferencingDocuments { [DispId(50332241), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332242)]
  public virtual extern DocumentsEnumerator AllReferencedDocuments { [DispId(50332242), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332162 /*0x03000202*/)]
  public virtual extern string FullFileName { [DispId(50332162 /*0x03000202*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50332162 /*0x03000202*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(50332163 /*0x03000203*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void GetLocationFoundIn(
    [MarshalAs(UnmanagedType.BStr)] out string LocationName,
    out LocationTypeEnum LocationType);

  [DispId(50332164 /*0x03000204*/)]
  public virtual extern Views Views { [DispId(50332164 /*0x03000204*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332166 /*0x03000206*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void Activate();

  [DispId(50332167 /*0x03000207*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void Close([In] bool SkipSave = false);

  [DispId(50332165 /*0x03000205*/)]
  public virtual extern ClientViews ClientViews { [DispId(50332165 /*0x03000205*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332168 /*0x03000208*/)]
  public virtual extern bool Dirty { [DispId(50332168 /*0x03000208*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332168 /*0x03000208*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50332219)]
  public virtual extern bool Compacted { [DispId(50332219), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332169 /*0x03000209*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void Save();

  [DispId(50332262)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void Save2([In] bool SaveDependents = true, [MarshalAs(UnmanagedType.Struct), In, Optional] object DocumentsToSave);

  [DispId(50332170 /*0x0300020A*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void SaveAs([MarshalAs(UnmanagedType.BStr), In] string FileName, [In] bool SaveCopyAs);

  [DispId(50332268)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void SaveAsWithOptions([MarshalAs(UnmanagedType.BStr), In] string FileName, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Options);

  [DispId(50332171 /*0x0300020B*/)]
  public virtual extern DocumentEvents DocumentEvents { [DispId(50332171 /*0x0300020B*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332173 /*0x0300020D*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern bool HasPrivateStorage([MarshalAs(UnmanagedType.BStr), In] string StorageName);

  [DispId(50332174 /*0x0300020E*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern bool HasPrivateStream([MarshalAs(UnmanagedType.BStr), In] string StreamName);

  [DispId(50332175 /*0x0300020F*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.IUnknown)]
  public virtual extern object GetPrivateStorage([MarshalAs(UnmanagedType.BStr), In] string StorageName, [In] bool CreateIfNecessary);

  [DispId(50332176 /*0x03000210*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.IUnknown)]
  public virtual extern object GetPrivateStream([MarshalAs(UnmanagedType.BStr), In] string StreamName, [In] bool CreateIfNecessary);

  [DispId(50332177)]
  public virtual extern CommandIDEnum _DefaultCommand { [DispId(50332177), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332234)]
  public virtual extern string DefaultCommand { [DispId(50332234), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50332220)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  public virtual extern DocumentsEnumerator FindWhereUsed([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  [DispId(50332180)]
  public virtual extern ReferencedOLEFileDescriptors ReferencedOLEFileDescriptors { [DispId(50332180), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332264)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  public virtual extern ObjectsEnumerator get_ReferencedOLEFileDescriptors2(
    [In] OLEDocumentTypeEnum ReferenceType = OLEDocumentTypeEnum.kOLEDocumentUnknownObject);

  [DispId(50332181)]
  public virtual extern ReferencedOpaqueFileDescriptors ReferencedOpaqueFileDescriptors { [DispId(50332181), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332182)]
  public virtual extern int FileSaveCounter { [DispId(50332182), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332201)]
  public virtual extern SoftwareVersion SoftwareVersionCreated { [DispId(50332201), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332202)]
  public virtual extern SoftwareVersion SoftwareVersionSaved { [DispId(50332202), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332185)]
  public virtual extern bool ReservedForWrite { [DispId(50332185), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332186)]
  public virtual extern bool ReservedForWriteByMe { [DispId(50332186), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332186), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50332187)]
  public virtual extern string ReservedForWriteName { [DispId(50332187), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50332188)]
  public virtual extern string ReservedForWriteLogin { [DispId(50332188), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50332189)]
  public virtual extern int ReservedForWriteVersion { [DispId(50332189), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332190)]
  public virtual extern DateTime ReservedForWriteTime { [DispId(50332190), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332227)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void RevertReservedForWriteByMe();

  [DispId(50332228)]
  public virtual extern bool IsModifiable { [DispId(50332228), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332191)]
  public virtual extern PropertySets PropertySets { [DispId(50332191), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332210)]
  public virtual extern AttributeManager AttributeManager { [DispId(50332210), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332246)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void PutInternalNameAndRevisionId(
    [MarshalAs(UnmanagedType.BStr), In] string InternalNameToken,
    [MarshalAs(UnmanagedType.BStr), In] string RevisionIdToken,
    [MarshalAs(UnmanagedType.BStr)] out string InternalName,
    [MarshalAs(UnmanagedType.BStr)] out string RevisionId);

  [DispId(50332263)]
  public virtual extern string InternalName { [DispId(50332263), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50332222)]
  public virtual extern string RevisionId { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332222), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50332245)]
  public virtual extern string DatabaseRevisionId { [DispId(50332245), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50332194)]
  public virtual extern string SubType { [DispId(50332194), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50332194), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(50332203)]
  public virtual extern UnitsOfMeasure UnitsOfMeasure { [DispId(50332203), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332205)]
  public virtual extern bool RequiresUpdate { [DispId(50332205), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332206)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void Update();

  [DispId(50332235)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern bool Update2([In] bool AcceptErrorsAndContinue = true);

  [DispId(50332207)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void Rebuild();

  [DispId(50332249)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern bool Rebuild2([In] bool AcceptErrorsAndContinue = true);

  [DispId(50332208 /*0x03000230*/)]
  public virtual extern object ActivatedObject { [DispId(50332208 /*0x03000230*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(50332209)]
  public virtual extern PrintManager PrintManager { [DispId(50332209), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332211)]
  public virtual extern GraphicsDataSetsCollection GraphicsDataSetsCollection { [DispId(50332211), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332212)]
  public virtual extern RenderStyles RenderStyles { [DispId(50332212), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332215)]
  public virtual extern BrowserPanes BrowserPanes { [DispId(50332215), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332216)]
  public virtual extern ReferenceKeyManager ReferenceKeyManager { [DispId(50332216), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332218)]
  public virtual extern SelectSet SelectSet { [DispId(50332218), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332265)]
  public virtual extern SelectionPreferences SelectionPreferences { [DispId(50332265), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332223)]
  public virtual extern InventorVBAProject VBAProject { [DispId(50332223), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332225)]
  public virtual extern CommandTypesEnum DisabledCommandTypes { [DispId(50332225), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332225), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50332226)]
  public virtual extern DocumentSubType DocumentSubType { [DispId(50332226), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [ComAliasName("stdole.IPictureDisp")]
  [DispId(50332229)]
  public virtual extern stdole.IPictureDisp Thumbnail { [DispId(50332229), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: ComAliasName("stdole.IPictureDisp"), MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332231)]
  public virtual extern CommandTypesEnum RecentChanges { [DispId(50332231), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332243)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void SetMissingAddInBehavior(
    [MarshalAs(UnmanagedType.BStr), In] string ClientId,
    [In] CommandTypesEnum DisabledCommandTypesEnum,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DisabledCommands);

  [DispId(50332244)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void GetMissingAddInBehavior(
    [MarshalAs(UnmanagedType.BStr)] out string ClientId,
    out CommandTypesEnum DisabledCommandTypesEnum,
    [MarshalAs(UnmanagedType.Interface)] out ObjectCollection DisabledCommands);

  [DispId(50332247)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  public virtual extern HighlightSet CreateHighlightSet();

  [DispId(50332248)]
  public virtual extern SelectionPriorityEnum SelectionPriority { [DispId(50332248), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332248), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50332250)]
  public virtual extern DocumentInterests DocumentInterests { [DispId(50332250), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332251)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void Migrate();

  [DispId(50332252)]
  public virtual extern bool NeedsMigrating { [DispId(50332252), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332253)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void ReleaseReference();

  [DispId(50332259)]
  public virtual extern ThumbnailSaveOptionEnum ThumbnailSaveOption { [DispId(50332259), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332260)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void SetThumbnailSaveOption(
    [In] ThumbnailSaveOptionEnum SaveOption,
    [MarshalAs(UnmanagedType.BStr), In] string ImageFullFileName = "");

  [DispId(2130706452)]
  public virtual extern AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332199)]
  public virtual extern int _SickNodesCount { [DispId(50332199), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332200)]
  public virtual extern int _ComatoseNodesCount { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332200), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332213)]
  public virtual extern string _PrimaryDeselGUID { [DispId(50332213), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50332214)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern bool get__IsTemplateUsed([MarshalAs(UnmanagedType.BStr), In] string TemplateGuid, [MarshalAs(UnmanagedType.BStr), In] string FileName);

  [DispId(50332224 /*0x03000240*/)]
  public virtual extern _DocPerformanceMonitor _DocPerformanceMonitor { [DispId(50332224 /*0x03000240*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332230)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void _XmlOutToFile([MarshalAs(UnmanagedType.BStr), In] string schemaXmlString, [MarshalAs(UnmanagedType.BStr), In] string outXmlFile);

  [DispId(50332254)]
  public virtual extern FileOwnershipEnum OwnershipType { [DispId(50332254), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332255)]
  public virtual extern _Document InventorDocument { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332255), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332256 /*0x03000260*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void LockSaveSet();

  [DispId(50332258)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void _VBAProjectChanged();

  [DispId(50332178)]
  public virtual extern DocumentsEnumerator ReferencedFiles { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332178), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332179)]
  public virtual extern ReferencedFileDescriptors ReferencedFileDescriptors { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332179), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332221)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void PutInternalName(
    [MarshalAs(UnmanagedType.BStr), In] string Name,
    [MarshalAs(UnmanagedType.BStr), In] string Number,
    [MarshalAs(UnmanagedType.BStr), In] string Custom,
    [MarshalAs(UnmanagedType.BStr)] out string InternalName);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332192 /*0x03000220*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void _PutInternalNameAndFileVersion(
    [MarshalAs(UnmanagedType.BStr), In] string Name,
    [MarshalAs(UnmanagedType.BStr), In] string Number,
    [MarshalAs(UnmanagedType.BStr), In] string Custom,
    [MarshalAs(UnmanagedType.BStr), In] string Revision,
    [MarshalAs(UnmanagedType.BStr)] out string InternalName,
    [MarshalAs(UnmanagedType.BStr)] out string FileVersion);

  [DispId(50332217)]
  public virtual extern HighlightSets HighlightSets { [DispId(50332217), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332257)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void _DeleteUnusedEmbeddings(
    [In] bool Preview,
    out int NumEmbeddings,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In, Out] ref string[] Embeddings);

  [DispId(50332193)]
  public virtual extern string _InternalName { [DispId(50332193), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50332266)]
  public virtual extern GraphicsDataSetsCollection NonTransactingGraphicsDataSetsCollection { [DispId(50332266), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332267)]
  public virtual extern ClientGraphicsCollection NonTransactingClientGraphicsCollection { [DispId(50332267), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332269)]
  public virtual extern string ModelStateName { [DispId(50332269), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50332270)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  public virtual extern ModelState get__MigrateLODToModelState([MarshalAs(UnmanagedType.Interface)] LevelOfDetailRepresentation lod);

  [DispId(50332271)]
  public virtual extern PropertySets FilePropertySets { [DispId(50332271), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332272 /*0x03000270*/)]
  public virtual extern string ExplicitName { [DispId(50332272 /*0x03000270*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50332273)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void MakeModelStateMemberModifiable();

  [DispId(50332274)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void SaveAs2([MarshalAs(UnmanagedType.BStr), In] string FullFileName, [In] bool SaveCopyAs, [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);

  [DispId(100663554 /*0x06000102*/)]
  public virtual extern AssemblyComponentDefinition ComponentDefinition { [DispId(100663554 /*0x06000102*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100663556 /*0x06000104*/)]
  public virtual extern ModelingSettings ModelingSettings { [DispId(100663556 /*0x06000104*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100663557 /*0x06000105*/)]
  public virtual extern SketchSettings SketchSettings { [DispId(100663557 /*0x06000105*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100663558 /*0x06000106*/)]
  public virtual extern Materials Materials { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(100663558 /*0x06000106*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100663560 /*0x06000108*/)]
  public virtual extern string DesignViewInfo { [DispId(100663560 /*0x06000108*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(100663561 /*0x06000109*/)]
  public virtual extern DisabledCommandList DisabledCommandList { [DispId(100663561 /*0x06000109*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100663562 /*0x0600010A*/)]
  public virtual extern EnvironmentManager EnvironmentManager { [DispId(100663562 /*0x0600010A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100663563 /*0x0600010B*/)]
  public virtual extern LightingStyle ActiveLightingStyle { [DispId(100663563 /*0x0600010B*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(100663563 /*0x0600010B*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  [DispId(100663564 /*0x0600010C*/)]
  public virtual extern LightingStyles LightingStyles { [DispId(100663564 /*0x0600010C*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100663565 /*0x0600010D*/)]
  public virtual extern string LevelOfDetailName { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(100663565 /*0x0600010D*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(100663566 /*0x0600010E*/)]
  public virtual extern ObjectVisibility ObjectVisibility { [DispId(100663566 /*0x0600010E*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100663576)]
  public virtual extern bool IsOpenExpress { [DispId(100663576), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100663576), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(100663580)]
  public virtual extern TextStylesEnumerator TextStyles { [DispId(100663580), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100663572)]
  public virtual extern bool IsOpenLightweight { [DispId(100663572), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(100663572), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(100663555 /*0x06000103*/)]
  public virtual extern AssemblyComponentDefinitions ComponentDefinitions { [DispId(100663555 /*0x06000103*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100663559 /*0x06000107*/)]
  public virtual extern bool _ExcludeFromBOM { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(100663559 /*0x06000107*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(100663559 /*0x06000107*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(100663567 /*0x0600010F*/)]
  public virtual extern DisplaySettings DisplaySettings { [DispId(100663567 /*0x0600010F*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100663568 /*0x06000110*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void GetSelectedObject(
    [MarshalAs(UnmanagedType.Interface), In] GenericObject Selection,
    out ObjectTypeEnum ObjectType,
    [MarshalAs(UnmanagedType.Interface)] out NameValueMap AdditionalData,
    [MarshalAs(UnmanagedType.Interface)] out ComponentOccurrence ContainingOccurrence,
    [MarshalAs(UnmanagedType.Struct), In, Out, Optional] ref object SelectedObject);

  [DispId(100663569)]
  public virtual extern Assets Assets { [DispId(100663569), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100663570)]
  public virtual extern AssetsEnumerator AppearanceAssets { [DispId(100663570), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100663571)]
  public virtual extern AssetsEnumerator MaterialAssets { [DispId(100663571), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100663575)]
  public virtual extern AssetsEnumerator PhysicalAssets { [DispId(100663575), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100663573)]
  public virtual extern OGSSceneNode TopOGSSceneNode { [DispId(100663573), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100663574)]
  public virtual extern CachedGraphicsStatusEnum CachedGraphicsStatus { [DispId(100663574), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(100663577)]
  public virtual extern bool IsEmbeddedDocument { [DispId(100663577), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(100663578)]
  public virtual extern _Document EmbeddingDocument { [DispId(100663578), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100663579)]
  public virtual extern string ActiveAnnotationsStandard { [DispId(100663579), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(100663579), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(100663581)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void ExecutePromptToChoose3daStyle();

  [DispId(100663582)]
  public virtual extern string AssociativeForeignFilename { [DispId(100663582), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(100663583)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void CheckAssemblyAndPromptOnError(out bool Result);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(100663584 /*0x06000120*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void _CleanMaterialProperty();
}
