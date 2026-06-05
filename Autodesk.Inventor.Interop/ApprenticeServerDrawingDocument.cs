// Decompiled with JetBrains decompiler
// Type: Inventor.ApprenticeServerDrawingDocument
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

/// <summary>The ApprenticeServerDrawingDocument object represents the drawing document within an Apprentice context, and provides access to the Sheets in the drawing.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("4F589652-207C-11D4-B7A5-0060B0F159EF")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[DefaultMember("Type")]
[ComImport]
public interface ApprenticeServerDrawingDocument
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the constant that indicates the type of this document.</summary>
  [DispId(50340737)]
  DocumentTypeEnum DocumentType { [DispId(50340737), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50340623)]
  ComponentDefinitions ComponentDefinitions { [DispId(50340623), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the primary that resides in this file.</summary>
  [DispId(50340611)]
  ComponentDefinition ComponentDefinition { [DispId(50340611), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the fully qualified file-name of this document.</summary>
  [DispId(50340741)]
  string FullFileName { [DispId(50340741), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets/Sets the user-displayable name of this Document. Defaults to file-name.</summary>
  [DispId(50340740)]
  string DisplayName { [DispId(50340740), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50340740), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Obtains the name of the location this file was found in.</summary>
  /// <param name="LocationName">
  ///     <summary>Output String that specifies the name of the location.</summary>
  /// </param>
  /// <param name="Type">
  ///     <summary>Output that specifies the location type.</summary>
  /// </param>
  /// <returns />
  [DispId(50340742)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetLocationFoundIn([MarshalAs(UnmanagedType.BStr)] out string LocationName, out LocationTypeEnum Type);

  /// <summary>Gets the number that indicates the number of times the file has been saved.</summary>
  [DispId(50340759)]
  int FileSaveCounter { [DispId(50340759), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the object that encapsulates the version of the software with which this document was first created.</summary>
  [DispId(50340624)]
  SoftwareVersion SoftwareVersionCreated { [DispId(50340624), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the object that encapsulates the version of the software with which this document was last saved.</summary>
  [DispId(50340625)]
  SoftwareVersion SoftwareVersionSaved { [DispId(50340625), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the Boolean indicating whether this file needs to be migrated first, using Autodesk Inventor (opened and saved using Autodesk Inventor), before any edits can be performed to the Autodesk Inventor-specific data within this file.</summary>
  [DispId(50341134)]
  bool NeedsMigrating { [DispId(50341134), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets/Sets a Boolean flag indicating if the Document has been written into, since opened.</summary>
  [DispId(50340743)]
  bool Dirty { [DispId(50340743), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50340743), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the Boolean that states whether this file has been processed for compaction since the last save.</summary>
  [DispId(50340629)]
  bool Compacted { [DispId(50340629), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the Boolean flag indicating whether this file has been reserved for write by someone.</summary>
  [DispId(50340751)]
  bool ReservedForWrite { [DispId(50340751), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets/Sets the Boolean flag indicating whether this file has been reserved for write by the caller.</summary>
  [DispId(50340752)]
  bool ReservedForWriteByMe { [DispId(50340752), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50340752), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the name of the person who currently holds the reservation to write.</summary>
  [DispId(50340753)]
  string ReservedForWriteName { [DispId(50340753), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the login of the person who currently holds the reservation to write.</summary>
  [DispId(50340754)]
  string ReservedForWriteLogin { [DispId(50340754), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the version within this file that has been reserved for write.</summary>
  [DispId(50340755)]
  int ReservedForWriteVersion { [DispId(50340755), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the time at which the reservation was made.</summary>
  [DispId(50340756)]
  DateTime ReservedForWriteTime { [DispId(50340756), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that reverts the file checked out by the caller.</summary>
  /// <returns />
  [DispId(50340635)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RevertReservedForWriteByMe();

  /// <summary>Property that returns whether this document can be currently modified. One of the reasons a document may be non-modifiable is if any other document belonging to the file containing this document is currently being edited.</summary>
  [DispId(50340636)]
  bool IsModifiable { [DispId(50340636), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that obtains the set of documents that reference the given file within this document.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String that specifies the full file name of the file to search for references to. to.</summary>
  /// </param>
  /// <returns />
  [DispId(50340630)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ApprenticeServerDocuments FindWhereUsed([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Property that returns an enum indicating the current state of the object.</summary>
  [DispId(50340632)]
  HealthStatusEnum HealthStatus { [DispId(50340632), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the collection of linked files in the document. Embeddings are not accessible in Apprentice.</summary>
  [DispId(50340747)]
  ReferencedOLEFileDescriptors ReferencedOLEFileDescriptors { [DispId(50340747), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the collection of descriptor objects, presenting (editable) information about opaque references held.</summary>
  [DispId(50340748)]
  ReferencedOpaqueFileDescriptors ReferencedOpaqueFileDescriptors { [DispId(50340748), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the object that manages the File Properties.</summary>
  [DispId(50340757)]
  PropertySets PropertySets { [DispId(50340757), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the Internal Name (a GUID) for this document.</summary>
  [DispId(1610678303)]
  string InternalName { [DispId(1610678303), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50340631)]
  string RevisionId { [DispId(50340631), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the GUID that represents the last saved revision of database contained in this document. This revision id tracks modifications to the database (such as reference changes, geometry changes, etc.) but does not track file property changes.</summary>
  [DispId(50340648)]
  string DatabaseRevisionId { [DispId(50340648), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Returns the AttributeManager object.</summary>
  [DispId(50340626)]
  AttributeManager AttributeManager { [DispId(50340626), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the UnitsOfMeasure object.</summary>
  [DispId(50340627)]
  UnitsOfMeasure UnitsOfMeasure { [DispId(50340627), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50340628)]
  RenderStyle ActiveRenderStyle { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50340628), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a bitmap picture of the document.</summary>
  [DispId(50340637)]
  [ComAliasName("stdole.IPictureDisp")]
  stdole.IPictureDisp Thumbnail { [DispId(50340637), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: ComAliasName("stdole.IPictureDisp"), MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the document's .</summary>
  [DispId(50340633)]
  ClientViews ClientViews { [DispId(50340633), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the object for this document.</summary>
  [DispId(50340638)]
  ApprenticePrintManager PrintManager { [DispId(50340638), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns an enumeration of descriptors that represent the native document references held by this document.</summary>
  [DispId(50340641)]
  DocumentDescriptorsEnumerator ReferencedDocumentDescriptors { [DispId(50340641), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the file (storage) on disk that contains this document.</summary>
  [DispId(50340642)]
  File File { [DispId(50340642), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the fully qualified name of the document. The string is the full file name concatenated with the document name and is a unique identifier for the document. The document name is returned by the Name property on the Document object.</summary>
  [DispId(50340643)]
  string FullDocumentName { [DispId(50340643), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns whether this document is currently open. If False, the document has only been initialized and calling methods or properties on the document could cause it to open.</summary>
  [DispId(50340644)]
  bool Open { [DispId(50340644), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns all the documents referenced by this document.</summary>
  [DispId(50340645)]
  ApprenticeServerDocuments ReferencedDocuments { [DispId(50340645), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns all the documents in memory that reference this document.</summary>
  [DispId(50340647)]
  ApprenticeServerDocuments ReferencingDocuments { [DispId(50340647), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns all the document references of this document along with all of the recursively nested references.</summary>
  [DispId(50340646)]
  ApprenticeServerDocuments AllReferencedDocuments { [DispId(50340646), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that creates a new highlight set.</summary>
  /// <returns />
  [DispId(50340649)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HighlightSet CreateHighlightSet();

  /// <summary>Property that returns the DocumentInterests collection object.</summary>
  [DispId(50340657)]
  DocumentInterests DocumentInterests { [DispId(50340657), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Closes this document.</summary>
  /// <returns />
  [DispId(50340766)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Close();

  /// <summary>Read-only property that returns whether this part is intended to be used as a substitute part. (applies only to part documents).</summary>
  [DispId(50340658)]
  bool IsSubstitutePart { [DispId(50340658), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50340659)]
  ReferenceStatusEnum SubstitutePartStatus { [DispId(50340659), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets this Document's ReferenceKeyManager object.</summary>
  [DispId(50340660)]
  ReferenceKeyManager ReferenceKeyManager { [DispId(50340660), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns whether the document requires an update. Note that the document cannot be updated in Apprentice.</summary>
  [DispId(50340661)]
  bool RequiresUpdate { [DispId(50340661), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50340634)]
  _DocPerformanceMonitor _DocPerformanceMonitor { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50340634), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50340640)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _GetReferenceInfo(
    [MarshalAs(UnmanagedType.BStr)] out string DatabaseRevisionId,
    [MarshalAs(UnmanagedType.BStr)] out string LastSavedLocation,
    [MarshalAs(UnmanagedType.Struct)] out object Indices,
    [MarshalAs(UnmanagedType.Struct)] out object OldPaths,
    [MarshalAs(UnmanagedType.Struct)] out object CurrentPaths,
    [In] bool SkipUnreferenced = true);

  [DispId(50340650)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _GetForeignFileReferenceInfo([MarshalAs(UnmanagedType.Struct)] out object Indices, [MarshalAs(UnmanagedType.Struct)] out object CurrentPaths);

  [DispId(50340656)]
  string RedirectionInfo { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50340656), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50340656), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(50340745)]
  ApprenticeServerDocuments ReferencedFiles { [DispId(50340745), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50340760)]
  ApprenticeServerDocuments AllReferencedFiles { [DispId(50340760), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50340746)]
  ReferencedFileDescriptors ReferencedFileDescriptors { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50340746), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50340639)]
  HighlightSets HighlightSets { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50340639), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the file PropertySets. This is equivalent to the iProperties that got from Shell Extension.</summary>
  [DispId(50340651)]
  PropertySets FilePropertySets { [DispId(50340651), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the collection of all the sheets making up this document.</summary>
  [DispId(117441025 /*0x07000201*/)]
  Sheets Sheets { [DispId(117441025 /*0x07000201*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the currently active drafting standard that applies to all of the sheets.</summary>
  [DispId(117441026 /*0x07000202*/)]
  DraftingStandard ActiveStandard { [DispId(117441026 /*0x07000202*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the reference to the containing DWG document when this document is stored in a DWG.</summary>
  [DispId(117441027 /*0x07000203*/)]
  object ContainingDWGDocument { [DispId(117441027 /*0x07000203*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns whether this is an Inventor DWG document.</summary>
  [DispId(117441028 /*0x07000204*/)]
  bool IsInventorDWG { [DispId(117441028 /*0x07000204*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
