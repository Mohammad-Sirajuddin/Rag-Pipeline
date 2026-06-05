// Decompiled with JetBrains decompiler
// Type: Inventor._PartDocumentClass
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

[DefaultMember("Type")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComSourceInterfaces("Inventor._VbaImplementationPartEvents\0\0")]
[Guid("4D29B490-49B2-11D0-93C3-7E0706000000")]
[ClassInterface(ClassInterfaceType.None)]
[ComImport]
public class _PartDocumentClass : PartDocument, _PartDocument, _VbaImplementationPartEvents_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern _PartDocumentClass();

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

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332268)]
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
  public virtual extern string RevisionId { [DispId(50332222), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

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

  [DispId(50332251)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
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
  public virtual extern int _SickNodesCount { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332199), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332200)]
  public virtual extern int _ComatoseNodesCount { [DispId(50332200), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332213)]
  public virtual extern string _PrimaryDeselGUID { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332213), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50332214)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern bool get__IsTemplateUsed([MarshalAs(UnmanagedType.BStr), In] string TemplateGuid, [MarshalAs(UnmanagedType.BStr), In] string FileName);

  [DispId(50332224 /*0x03000240*/)]
  public virtual extern _DocPerformanceMonitor _DocPerformanceMonitor { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332224 /*0x03000240*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332230)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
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

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332258)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void _VBAProjectChanged();

  [DispId(50332178)]
  public virtual extern DocumentsEnumerator ReferencedFiles { [DispId(50332178), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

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

  [DispId(50332192 /*0x03000220*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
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

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332270)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  public virtual extern ModelState get__MigrateLODToModelState([MarshalAs(UnmanagedType.Interface)] LevelOfDetailRepresentation lod);

  [DispId(50332271)]
  public virtual extern PropertySets FilePropertySets { [DispId(50332271), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332272 /*0x03000270*/)]
  public virtual extern string ExplicitName { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332272 /*0x03000270*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332273)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void MakeModelStateMemberModifiable();

  [DispId(50332274)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void SaveAs2([MarshalAs(UnmanagedType.BStr), In] string FullFileName, [In] bool SaveCopyAs, [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);

  [DispId(83886337 /*0x05000101*/)]
  public virtual extern bool SketchActive { [DispId(83886337 /*0x05000101*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(83886338 /*0x05000102*/)]
  public virtual extern PartComponentDefinition ComponentDefinition { [DispId(83886338 /*0x05000102*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886339 /*0x05000103*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void PutGraphicsLevelsOfDetail([In] int LevelsOfDetail);

  [DispId(83886341 /*0x05000105*/)]
  public virtual extern Materials Materials { [DispId(83886341 /*0x05000105*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886342 /*0x05000106*/)]
  public virtual extern RenderStyle ActiveRenderStyle { [DispId(83886342 /*0x05000106*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83886342 /*0x05000106*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  [DispId(83886343 /*0x05000107*/)]
  public virtual extern ModelingSettings ModelingSettings { [DispId(83886343 /*0x05000107*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886344 /*0x05000108*/)]
  public virtual extern SketchSettings SketchSettings { [DispId(83886344 /*0x05000108*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886345 /*0x05000109*/)]
  public virtual extern Sketch3DSettings Sketch3DSettings { [DispId(83886345 /*0x05000109*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886347 /*0x0500010B*/)]
  public virtual extern DisabledCommandList DisabledCommandList { [DispId(83886347 /*0x0500010B*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886348 /*0x0500010C*/)]
  public virtual extern EnvironmentManager EnvironmentManager { [DispId(83886348 /*0x0500010C*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886349 /*0x0500010D*/)]
  public virtual extern LightingStyle ActiveLightingStyle { [DispId(83886349 /*0x0500010D*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83886349 /*0x0500010D*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  [DispId(83886350 /*0x0500010E*/)]
  public virtual extern LightingStyles LightingStyles { [DispId(83886350 /*0x0500010E*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886351 /*0x0500010F*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void BatchEdit([MarshalAs(UnmanagedType.BStr), In] string BatchEditParams, out MemberManagerErrorsEnum Error);

  [DispId(83886352 /*0x05000110*/)]
  public virtual extern bool IsSubstitutePart { [DispId(83886352 /*0x05000110*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83886352 /*0x05000110*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(83886353)]
  public virtual extern ReferenceStatusEnum SubstitutePartStatus { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83886353), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(83886354)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern bool UpdateSubstitutePart([In] bool IgnoreErrors = true);

  [DispId(83886355)]
  public virtual extern ObjectVisibility ObjectVisibility { [DispId(83886355), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886340 /*0x05000104*/)]
  public virtual extern PartComponentDefinitions ComponentDefinitions { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83886340 /*0x05000104*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886346 /*0x0500010A*/)]
  public virtual extern bool _ExcludeFromBOM { [DispId(83886346 /*0x0500010A*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83886346 /*0x0500010A*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(83886356)]
  public virtual extern DisplaySettings DisplaySettings { [DispId(83886356), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886357)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void GetSelectedObject(
    [MarshalAs(UnmanagedType.Interface), In] GenericObject Selection,
    out ObjectTypeEnum ObjectType,
    [MarshalAs(UnmanagedType.Interface)] out NameValueMap AdditionalData,
    [MarshalAs(UnmanagedType.Interface)] out ComponentOccurrence ContainingOccurrence,
    [MarshalAs(UnmanagedType.Struct), In, Out, Optional] ref object SelectedObject);

  [DispId(83886358)]
  public virtual extern Assets Assets { [DispId(83886358), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886359)]
  public virtual extern AssetsEnumerator AppearanceAssets { [DispId(83886359), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886360)]
  public virtual extern AssetsEnumerator MaterialAssets { [DispId(83886360), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886364)]
  public virtual extern AssetsEnumerator PhysicalAssets { [DispId(83886364), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886361)]
  public virtual extern Asset ActiveAppearance { [DispId(83886361), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83886361), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  [DispId(83886362)]
  public virtual extern Asset ActiveMaterial { [DispId(83886362), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83886362), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  [DispId(83886363)]
  public virtual extern AppearanceSourceTypeEnum AppearanceSourceType { [DispId(83886363), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83886363), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] set; }

  [DispId(83886365)]
  public virtual extern string _Printer3DName { [DispId(83886365), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83886365), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(83886366)]
  public virtual extern bool IsEmbeddedDocument { [DispId(83886366), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(83886367)]
  public virtual extern _Document EmbeddingDocument { [DispId(83886367), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886368 /*0x05000120*/)]
  public virtual extern FlatPatternSettings FlatPatternSettings { [DispId(83886368 /*0x05000120*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886369)]
  public virtual extern string ActiveAnnotationsStandard { [DispId(83886369), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(83886369), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(83886370)]
  public virtual extern TextStylesEnumerator TextStyles { [DispId(83886370), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886371)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void ExecutePromptToChoose3daStyle();

  [DispId(83886372)]
  public virtual extern string AssociativeForeignFilename { [DispId(83886372), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(83886373)]
  public virtual extern MarkStyle ActiveMarkStyle { [DispId(83886373), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83886373), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  [DispId(83886374)]
  public virtual extern MarkStylesEnumerator MarkStyles { [DispId(83886374), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
