// Decompiled with JetBrains decompiler
// Type: Inventor.PartDocument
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

/// <summary>The PartDocument object is derived from the Document object.</summary>
[Guid("29F0D463-C114-11D2-B77F-0060B0F159EF")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[DefaultMember("Type")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface PartDocument
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the constant that indicates the type of this document.</summary>
  [DispId(50332172 /*0x0300020C*/)]
  DocumentTypeEnum DocumentType { [DispId(50332172 /*0x0300020C*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets/Sets the user-displayable name of this Document. Defaults to file-name.</summary>
  [DispId(50332161 /*0x03000201*/)]
  string DisplayName { [DispId(50332161 /*0x03000201*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50332161 /*0x03000201*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Read-write property that gets and sets whether the display name of the document has been overridden.</summary>
  [DispId(50332261)]
  bool DisplayNameOverridden { [DispId(50332261), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332261), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the file (storage) on disk that contains this document.</summary>
  [DispId(50332236)]
  File File { [DispId(50332236), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the fully qualified name of the document. The string is the full file name concatenated with the document name and is a unique identifier for the document. The document name is returned by the Name property on the Document object.</summary>
  [DispId(50332237)]
  string FullDocumentName { [DispId(50332237), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns whether this document is currently open. If False, the document has only been initialized and calling methods or properties on the document could cause it to open.</summary>
  [DispId(50332238)]
  bool Open { [DispId(50332238), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns an enumeration of descriptors that represent the native document references held by this document.</summary>
  [DispId(50332239)]
  DocumentDescriptorsEnumerator ReferencedDocumentDescriptors { [DispId(50332239), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns all the documents directly referenced by this document.</summary>
  [DispId(50332240 /*0x03000250*/)]
  DocumentsEnumerator ReferencedDocuments { [DispId(50332240 /*0x03000250*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns all the documents in memory that reference this document. A referencing document may or may not be fully open (i.e. may just be initialized).</summary>
  [DispId(50332241)]
  DocumentsEnumerator ReferencingDocuments { [DispId(50332241), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns all the document references of this Document along with all of the recursively nested references.</summary>
  [DispId(50332242)]
  DocumentsEnumerator AllReferencedDocuments { [DispId(50332242), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets/Sets the fully qualified file-name of this Document.</summary>
  [DispId(50332162 /*0x03000202*/)]
  string FullFileName { [DispId(50332162 /*0x03000202*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50332162 /*0x03000202*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Obtains the name of the location this file was found in.</summary>
  /// <param name="LocationName">
  ///     <summary>Output String that specifies the name of the location.</summary>
  /// </param>
  /// <param name="LocationType">
  ///     <summary>Output String that specifies the type of the location.</summary>
  /// </param>
  /// <returns />
  [DispId(50332163 /*0x03000203*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetLocationFoundIn([MarshalAs(UnmanagedType.BStr)] out string LocationName, out LocationTypeEnum LocationType);

  /// <summary>Gets all the open views of this document in a collection.</summary>
  [DispId(50332164 /*0x03000204*/)]
  Views Views { [DispId(50332164 /*0x03000204*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Makes this document the active one (receives user-focus).</summary>
  /// <returns />
  [DispId(50332166 /*0x03000206*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Activate();

  /// <summary>Closes this document.</summary>
  /// <param name="SkipSave">
  ///     <summary>Optional input Boolean that specifies whether to skip the save. If SkipSave is set to True, it indicates that the changes to the document should not be saved and that the document should be closed silently. If SkipSave is set to False, it indicates that the normal save process should be followed (including prompting a dialog to the user). In addition, if Application.SilentOperation is set to True, the default choice on the dialog should be accepted. The Close method will fail if the combination of SkipSave = False and SilentOperation = True is used for a previously unsaved document.</summary>
  /// </param>
  /// <returns />
  [DispId(50332167 /*0x03000207*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Close([In] bool SkipSave = false);

  /// <summary>Returns document's client views.</summary>
  [DispId(50332165 /*0x03000205*/)]
  ClientViews ClientViews { [DispId(50332165 /*0x03000205*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets/Sets a Boolean flag indicating if the Document has been written into, since opened.</summary>
  [DispId(50332168 /*0x03000208*/)]
  bool Dirty { [DispId(50332168 /*0x03000208*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332168 /*0x03000208*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the Boolean that states whether this file has been processed for compaction since the last save.</summary>
  [DispId(50332219)]
  bool Compacted { [DispId(50332219), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Saves this document to disk.</summary>
  /// <returns />
  [DispId(50332169 /*0x03000209*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Save();

  /// <summary>Method that saves the document and the specified dependent documents.</summary>
  /// <param name="SaveDependents">
  ///     <summary>Optional input Boolean that specifies whether or not to save dependent documents that have been dirtied. Defaults to True indicating that the dependents will be saved. If the DependentsToSave argument is not specified, all dirty dependents are saved. If the argument is specified as False, only this document will be saved. The argument is ignored if the document doesn't have any dependents needing save.</summary>
  /// </param>
  /// <param name="DocumentsToSave">
  ///     <summary>Optional input ObjectCollection that contains the Document objects to save. Use the Document.AllReferencedDocuments property to iterate over all dependent documents and find the ones that need to be saved (i.e. Dirty property returns True). If the SaveDependents argument is True and this argument is not specified, all dirty documents are saved. The argument is ignored if the document doesn't have any dependents needing save.</summary>
  /// </param>
  /// <returns />
  [DispId(50332262)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Save2([In] bool SaveDependents = true, [MarshalAs(UnmanagedType.Struct), In, Optional] object DocumentsToSave);

  /// <summary>Saves this document into a file of the specified name.</summary>
  /// <param name="FileName">
  ///     <summary>Input String that specifies the name of the file to save the document into.</summary>
  /// </param>
  /// <param name="SaveCopyAs">
  ///     <summary>Input Boolean that indicates whether the file to be saved is new or is a copy of a previously existing file.</summary>
  /// </param>
  /// <returns />
  [DispId(50332170 /*0x0300020A*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SaveAs([MarshalAs(UnmanagedType.BStr), In] string FileName, [In] bool SaveCopyAs);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332268)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SaveAsWithOptions([MarshalAs(UnmanagedType.BStr), In] string FileName, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Options);

  /// <summary>This object supports a set of events that are specific to the document.</summary>
  [DispId(50332171 /*0x0300020B*/)]
  DocumentEvents DocumentEvents { [DispId(50332171 /*0x0300020B*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Obtains a Boolean flag indicating if the specified sub-storage exists within this document.</summary>
  /// <param name="StorageName">
  ///     <summary>Input String that specifies the name of the sub-storage.</summary>
  /// </param>
  /// <returns />
  [DispId(50332173 /*0x0300020D*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool HasPrivateStorage([MarshalAs(UnmanagedType.BStr), In] string StorageName);

  /// <summary>Obtains a Boolean flag indicating if the specified stream exists within this document.</summary>
  /// <param name="StreamName">
  ///     <summary>Input String value that specifies the name of the stream.</summary>
  /// </param>
  /// <returns />
  [DispId(50332174 /*0x0300020E*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool HasPrivateStream([MarshalAs(UnmanagedType.BStr), In] string StreamName);

  /// <summary>Obtains a private sub-storage within this document with the given name. Can create one, if one does not exist.</summary>
  /// <param name="StorageName">
  ///     <summary>Input String that specifies the name of the private sub-storage.</summary>
  /// </param>
  /// <param name="CreateIfNecessary">
  ///     <summary>Input Boolean that specifies whether to create a private sub-storage if one does not already exist.</summary>
  /// </param>
  /// <returns />
  [DispId(50332175 /*0x0300020F*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.IUnknown)]
  object GetPrivateStorage([MarshalAs(UnmanagedType.BStr), In] string StorageName, [In] bool CreateIfNecessary);

  /// <summary>Obtains a private stream within this document with the given name. Can create one, if one does not exist.</summary>
  /// <param name="StreamName">
  ///     <summary>Input String value that specifies the name of the stream to get (31 chars max).</summary>
  /// </param>
  /// <param name="CreateIfNecessary">
  ///     <summary>Input Boolean that specifies whether to create a private stream if one does not already exist.</summary>
  /// </param>
  /// <returns />
  [DispId(50332176 /*0x03000210*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.IUnknown)]
  object GetPrivateStream([MarshalAs(UnmanagedType.BStr), In] string StreamName, [In] bool CreateIfNecessary);

  [DispId(50332177)]
  CommandIDEnum _DefaultCommand { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332177), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the default command for this document.</summary>
  [DispId(50332234)]
  string DefaultCommand { [DispId(50332234), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Method that obtains the set of documents that reference the given file within this document.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String that specifies the full file name of the file to search for references to.</summary>
  /// </param>
  /// <returns />
  [DispId(50332220)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DocumentsEnumerator FindWhereUsed([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Property that returns the collection of linked and embedded files in the document.</summary>
  [DispId(50332180)]
  ReferencedOLEFileDescriptors ReferencedOLEFileDescriptors { [DispId(50332180), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332264)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectsEnumerator get_ReferencedOLEFileDescriptors2([In] OLEDocumentTypeEnum ReferenceType = OLEDocumentTypeEnum.kOLEDocumentUnknownObject);

  /// <summary>Gets the collection of descriptor objects, presenting (editable) information about opaque references held.</summary>
  [DispId(50332181)]
  ReferencedOpaqueFileDescriptors ReferencedOpaqueFileDescriptors { [DispId(50332181), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the number that indicates the number of times the file has been saved.</summary>
  [DispId(50332182)]
  int FileSaveCounter { [DispId(50332182), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the object that encapsulates the version of the software with which this document was first created.</summary>
  [DispId(50332201)]
  SoftwareVersion SoftwareVersionCreated { [DispId(50332201), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the object that encapsulates the version of the software with which this document was last saved.</summary>
  [DispId(50332202)]
  SoftwareVersion SoftwareVersionSaved { [DispId(50332202), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the Boolean flag indicating whether this file has been reserved for write by someone.</summary>
  [DispId(50332185)]
  bool ReservedForWrite { [DispId(50332185), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets/Sets the Boolean flag indicating whether this file has been reserved for write by the caller.</summary>
  [DispId(50332186)]
  bool ReservedForWriteByMe { [DispId(50332186), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332186), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the name of the person who currently holds the reservation to write.</summary>
  [DispId(50332187)]
  string ReservedForWriteName { [DispId(50332187), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the login of the person who currently holds the reservation to write.</summary>
  [DispId(50332188)]
  string ReservedForWriteLogin { [DispId(50332188), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the version within this file that has been reserved for write.</summary>
  [DispId(50332189)]
  int ReservedForWriteVersion { [DispId(50332189), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the time at which the reservation was made.</summary>
  [DispId(50332190)]
  DateTime ReservedForWriteTime { [DispId(50332190), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that reverts the file checked out by the caller.</summary>
  /// <returns />
  [DispId(50332227)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RevertReservedForWriteByMe();

  /// <summary>Property that returns whether this document can be currently modified. One of the reasons a document may be non-modifiable is if any other document belonging to the file containing this document is currently being edited.</summary>
  [DispId(50332228)]
  bool IsModifiable { [DispId(50332228), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the Property Sets object that controls the file's published-format properties.</summary>
  [DispId(50332191)]
  PropertySets PropertySets { [DispId(50332191), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the AttributeManager object.</summary>
  [DispId(50332210)]
  AttributeManager AttributeManager { [DispId(50332210), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Constructs and sets the Internal Name and Revision Identifier for this Document from strings supplied. This can only be done on a previously un-saved document (New or SaveCopyAs)</summary>
  /// <param name="InternalNameToken">
  ///     <summary>Input string value to specify the internal name token.</summary>
  /// </param>
  /// <param name="RevisionIdToken">
  ///     <summary>Input string value to specify the revision token.</summary>
  /// </param>
  /// <param name="InternalName">
  ///     <summary>Output string(GUID) value that indicates the internal name.</summary>
  /// </param>
  /// <param name="RevisionId">
  ///     <summary>Output string(GUID) value that indicates the revision Id.</summary>
  /// </param>
  /// <returns />
  [DispId(50332246)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutInternalNameAndRevisionId(
    [MarshalAs(UnmanagedType.BStr), In] string InternalNameToken,
    [MarshalAs(UnmanagedType.BStr), In] string RevisionIdToken,
    [MarshalAs(UnmanagedType.BStr)] out string InternalName,
    [MarshalAs(UnmanagedType.BStr)] out string RevisionId);

  /// <summary>Gets the Internal Name (a GUID) for this document.</summary>
  [DispId(50332263)]
  string InternalName { [DispId(50332263), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50332222)]
  string RevisionId { [DispId(50332222), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the GUID that represents the last saved revision of database contained in this document. This revision id tracks modifications to the database (such as reference changes, geometry changes, etc.) but does not track file property changes.</summary>
  [DispId(50332245)]
  string DatabaseRevisionId { [DispId(50332245), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets/Sets the sub-Type (a published GUID. See DocCLSIDs.h) of this Document. Setting a new sub-Type will invoke a validation sequence and may fail if the operation is invalid.</summary>
  [DispId(50332194)]
  string SubType { [DispId(50332194), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50332194), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that returns the UnitsOfMeasure object.</summary>
  [DispId(50332203)]
  UnitsOfMeasure UnitsOfMeasure { [DispId(50332203), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the Boolean indicating if any of the entities within this document's scope is out of date with respect to their driving entities.</summary>
  [DispId(50332205)]
  bool RequiresUpdate { [DispId(50332205), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Performs compute operations on all of the entities within this Document's scope that may be out of date with respect to their driving entities.</summary>
  /// <returns />
  [DispId(50332206)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Update();

  /// <summary>Method that performs compute operations on all of the entities within this Document's scope that may be out of date with respect to their driving entities.</summary>
  /// <param name="AcceptErrorsAndContinue">
  ///     <summary>Optional argument that specifies if errors should be ignored and the update completed or if the update should be aborted if an error occurs.  If the IgnoreErrors argument is set to True, errors are skipped and the update process continues. If IgnoreErrors is set to False, the method returns as soon as the first error is encountered.</summary>
  /// </param>
  /// <returns />
  [DispId(50332235)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool Update2([In] bool AcceptErrorsAndContinue = true);

  /// <summary>Performs compute operations on all of the entities within this document's scope as if all of the driving entities had been 'dirtied.'</summary>
  /// <returns />
  [DispId(50332207)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Rebuild();

  /// <summary>Method that performs compute operations on all of the entities within this Document's scope as if all of the driving entities had been 'dirtied'.</summary>
  /// <param name="AcceptErrorsAndContinue">
  ///     <summary>Optional argument that specifies if errors should be ignored and the rebuild completed or if the rebuild should be aborted if an error occurs.  If the IgnoreErrors argument is set to True, errors are skipped and the rebuild process continues. If IgnoreErrors is set to False, the method returns as soon as the first error is encountered.</summary>
  /// </param>
  /// <returns />
  [DispId(50332249)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool Rebuild2([In] bool AcceptErrorsAndContinue = true);

  /// <summary>Gets the object that has been in-place activated for edit within the context of this document.</summary>
  [DispId(50332208 /*0x03000230*/)]
  object ActivatedObject { [DispId(50332208 /*0x03000230*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the PrintManager, or when called from a DrawingDocument it returns a DrawingPrintManager object.</summary>
  [DispId(50332209)]
  PrintManager PrintManager { [DispId(50332209), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the object for the document.</summary>
  [DispId(50332211)]
  GraphicsDataSetsCollection GraphicsDataSetsCollection { [DispId(50332211), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332212)]
  RenderStyles RenderStyles { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332212), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the &lt;link Inventor::BrowserPanes, BrowserPanes&gt; collection object.</summary>
  [DispId(50332215)]
  BrowserPanes BrowserPanes { [DispId(50332215), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets this document's ReferenceKeyManager.</summary>
  [DispId(50332216)]
  ReferenceKeyManager ReferenceKeyManager { [DispId(50332216), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the SelectSet object.</summary>
  [DispId(50332218)]
  SelectSet SelectSet { [DispId(50332218), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the SelectionPreferences.</summary>
  [DispId(50332265)]
  SelectionPreferences SelectionPreferences { [DispId(50332265), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the Autodesk Inventor VBA project for this document.</summary>
  [DispId(50332223)]
  InventorVBAProject VBAProject { [DispId(50332223), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Bit mask indicating the disabled command types.</summary>
  [DispId(50332225)]
  CommandTypesEnum DisabledCommandTypes { [DispId(50332225), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332225), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the subtype of the document.</summary>
  [DispId(50332226)]
  DocumentSubType DocumentSubType { [DispId(50332226), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a bitmap picture of the document.</summary>
  [ComAliasName("stdole.IPictureDisp")]
  [DispId(50332229)]
  stdole.IPictureDisp Thumbnail { [DispId(50332229), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: ComAliasName("stdole.IPictureDisp"), MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets a bit-encoded value where the bits indicate the kind of changes made to the document since it became dirty.</summary>
  [DispId(50332231)]
  CommandTypesEnum RecentChanges { [DispId(50332231), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that sets the commands to be disabled when a particular AddIn is absent.</summary>
  /// <param name="ClientId">
  ///     <summary>Specifies the ClassId of the AddIn. When the AddIn corresponding to this ClientId is absent (unloaded or uninstalled), the commands specified are disabled.</summary>
  /// </param>
  /// <param name="DisabledCommandTypesEnum">
  ///     <summary>CommandTypesEnum that specifies the classifications of the commands to be disabled.</summary>
  /// </param>
  /// <param name="DisabledCommands">
  ///     <summary>Optional input ObjectCollection that specifies the commands to be disabled. The ObjectCollection must contain only ControlDefinition objects.</summary>
  /// </param>
  /// <returns />
  [DispId(50332243)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetMissingAddInBehavior(
    [MarshalAs(UnmanagedType.BStr), In] string ClientId,
    [In] CommandTypesEnum DisabledCommandTypesEnum,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DisabledCommands);

  /// <summary>Method that gets the commands disabled when a particular AddIn is absent.</summary>
  /// <param name="ClientId">
  ///     <summary>Specifies the ClassId of the AddIn. When the AddIn corresponding to this ClientId is absent (unloaded or uninstalled), the commands specified are disabled.</summary>
  /// </param>
  /// <param name="DisabledCommandTypesEnum">
  ///     <summary>CommandTypesEnum that specifies the classifications of the commands disabled.</summary>
  /// </param>
  /// <param name="DisabledCommands">
  ///     <summary>ObjectCollection that specifies the commands disabled.</summary>
  /// </param>
  /// <returns />
  [DispId(50332244)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetMissingAddInBehavior(
    [MarshalAs(UnmanagedType.BStr)] out string ClientId,
    out CommandTypesEnum DisabledCommandTypesEnum,
    [MarshalAs(UnmanagedType.Interface)] out ObjectCollection DisabledCommands);

  /// <summary>Method that creates a new highlight set.</summary>
  /// <returns />
  [DispId(50332247)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HighlightSet CreateHighlightSet();

  /// <summary>Gets and sets the current selection priority for the document.</summary>
  [DispId(50332248)]
  SelectionPriorityEnum SelectionPriority { [DispId(50332248), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50332248), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the DocumentInterests collection object.</summary>
  [DispId(50332250)]
  DocumentInterests DocumentInterests { [DispId(50332250), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332251)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Migrate();

  /// <summary>Property that returns whether the document needs to be migrated to the current release.</summary>
  [DispId(50332252)]
  bool NeedsMigrating { [DispId(50332252), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that releases the reference that gets added if a document is opened invisibly through the API. Releasing the reference on a hidden document makes it a candidate for closure the next time Inventor closes all unreferenced documents.</summary>
  /// <returns />
  [DispId(50332253)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ReleaseReference();

  /// <summary>Property that returns the current thumbnail (preview picture) save option.</summary>
  [DispId(50332259)]
  ThumbnailSaveOptionEnum ThumbnailSaveOption { [DispId(50332259), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that sets the thumbnail (preview picture) save option.</summary>
  /// <param name="SaveOption">
  ///     <summary>ThumbnailSaveOptionEnum indicating what gets saved as a thumbnail, if anything. Options include kNoThumbnail, kActiveComponentIsoViewOnSave, kActiveWindowOnSave, kActiveWindow, and kImportFromFile.</summary>
  /// </param>
  /// <param name="ImageFullFileName">
  ///     <summary>Indicates what image file to use if SaveOption is set to kImportFromFile.</summary>
  /// </param>
  /// <returns />
  [DispId(50332260)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetThumbnailSaveOption([In] ThumbnailSaveOptionEnum SaveOption, [MarshalAs(UnmanagedType.BStr), In] string ImageFullFileName = "");

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332199)]
  int _SickNodesCount { [DispId(50332199), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332200)]
  int _ComatoseNodesCount { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332200), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332213)]
  string _PrimaryDeselGUID { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332213), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50332214)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool get__IsTemplateUsed([MarshalAs(UnmanagedType.BStr), In] string TemplateGuid, [MarshalAs(UnmanagedType.BStr), In] string FileName);

  [DispId(50332224 /*0x03000240*/)]
  _DocPerformanceMonitor _DocPerformanceMonitor { [DispId(50332224 /*0x03000240*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332230)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _XmlOutToFile([MarshalAs(UnmanagedType.BStr), In] string schemaXmlString, [MarshalAs(UnmanagedType.BStr), In] string outXmlFile);

  [DispId(50332254)]
  FileOwnershipEnum OwnershipType { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332254), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50332255)]
  _Document InventorDocument { [DispId(50332255), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332256 /*0x03000260*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void LockSaveSet();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332258)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _VBAProjectChanged();

  [DispId(50332178)]
  DocumentsEnumerator ReferencedFiles { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332178), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332179)]
  ReferencedFileDescriptors ReferencedFileDescriptors { [DispId(50332179), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332221)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutInternalName([MarshalAs(UnmanagedType.BStr), In] string Name, [MarshalAs(UnmanagedType.BStr), In] string Number, [MarshalAs(UnmanagedType.BStr), In] string Custom, [MarshalAs(UnmanagedType.BStr)] out string InternalName);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332192 /*0x03000220*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _PutInternalNameAndFileVersion(
    [MarshalAs(UnmanagedType.BStr), In] string Name,
    [MarshalAs(UnmanagedType.BStr), In] string Number,
    [MarshalAs(UnmanagedType.BStr), In] string Custom,
    [MarshalAs(UnmanagedType.BStr), In] string Revision,
    [MarshalAs(UnmanagedType.BStr)] out string InternalName,
    [MarshalAs(UnmanagedType.BStr)] out string FileVersion);

  [DispId(50332217)]
  HighlightSets HighlightSets { [DispId(50332217), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332257)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _DeleteUnusedEmbeddings([In] bool Preview, out int NumEmbeddings, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In, Out] ref string[] Embeddings);

  [DispId(50332193)]
  string _InternalName { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332193), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Read-only property that returns the non-transacting GraphicsDataSetsCollection object.</summary>
  [DispId(50332266)]
  GraphicsDataSetsCollection NonTransactingGraphicsDataSetsCollection { [DispId(50332266), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the non-transacting ClientGraphicsCollection object.</summary>
  [DispId(50332267)]
  ClientGraphicsCollection NonTransactingClientGraphicsCollection { [DispId(50332267), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the model state that this document represents.</summary>
  [DispId(50332269)]
  string ModelStateName { [DispId(50332269), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50332270)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ModelState get__MigrateLODToModelState([MarshalAs(UnmanagedType.Interface)] LevelOfDetailRepresentation lod);

  /// <summary>Read-only property that returns the file PropertySets. This is equivalent to the iProperties that got from Shell Extension.</summary>
  [DispId(50332271)]
  PropertySets FilePropertySets { [DispId(50332271), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50332272 /*0x03000270*/)]
  string ExplicitName { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50332272 /*0x03000270*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50332273)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void MakeModelStateMemberModifiable();

  /// <summary>Saves this document into a file of the specified name.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String value that specifies the full filename of the file to save the document into.</summary>
  /// </param>
  /// <param name="SaveCopyAs">
  ///     <summary>Input Boolean that indicates whether the file to be saved is new or is a copy of a previously existing file.</summary>
  /// </param>
  /// <param name="Options">
  ///                 <summary>Optional input NameValueMap to specify additional options when save the document. Valid options include:
  /// 
  /// Name = SaveDependents. Value = Boolean that specifies whether or not to save dependent documents that have been dirtied. Defaults to True indicating that the dependents will be saved. If the DependentsToSave argument is not specified, all dirty dependents are saved. If the argument is specified as False, only this document will be saved. The argument is ignored if the document doesn't have any dependents needing save.
  /// 
  /// Name = DocumentsToSave. Value = ObjectCollection that contains the Document objects to save. Use the Document.AllReferencedDocuments property to iterate over all dependent documents and find the ones that need to be saved (i.e. Dirty property returns True). If the SaveDependents argument is True and this argument is not specified, all dirty documents are saved. The argument is ignored if the document doesn't have any dependents needing save.</summary>
  ///             </param>
  /// <returns />
  [DispId(50332274)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SaveAs2([MarshalAs(UnmanagedType.BStr), In] string FullFileName, [In] bool SaveCopyAs, [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);

  /// <summary>Gets a Boolean flag indicating whether sketching is currently active.</summary>
  [DispId(83886337 /*0x05000101*/)]
  bool SketchActive { [DispId(83886337 /*0x05000101*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the primary ComponentDefinition that resides in this file (housing the BRep and its geometric Feature Constraints).</summary>
  [DispId(83886338 /*0x05000102*/)]
  PartComponentDefinition ComponentDefinition { [DispId(83886338 /*0x05000102*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Sets the graphics facet groups that must be saved with this file. Each bit indicating a level of detail. Up to 6 permitted. File size affected adversely when more. Recommend pick from GraphicsLevelsOfDetailEnum.</summary>
  /// <param name="LevelsOfDetail">
  ///     <summary>Input Long that specifies the level of detail.</summary>
  /// </param>
  /// <returns />
  [DispId(83886339 /*0x05000103*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutGraphicsLevelsOfDetail([In] int LevelsOfDetail);

  [DispId(83886341 /*0x05000105*/)]
  Materials Materials { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83886341 /*0x05000105*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886342 /*0x05000106*/)]
  RenderStyle ActiveRenderStyle { [DispId(83886342 /*0x05000106*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83886342 /*0x05000106*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that returns the ModelingSettings object. The ModelingSettings object provides access to various modeling related document options. This is somewhat equivalent to the Modeling tab of the Document Settings dialog.</summary>
  [DispId(83886343 /*0x05000107*/)]
  ModelingSettings ModelingSettings { [DispId(83886343 /*0x05000107*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the SketchSettings object. The SketchSettings object provides access to various sketch related document options. This is somewhat equivalent to the Sketch tab of the Document Settings dialog.</summary>
  [DispId(83886344 /*0x05000108*/)]
  SketchSettings SketchSettings { [DispId(83886344 /*0x05000108*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the Sketch3DSettings object. The Sketch3DSettings object provides access to various 3D sketch related document options. This is somewhat equivalent to the 3D sketch related properties on Sketch tab of the Document Settings dialog.</summary>
  [DispId(83886345 /*0x05000109*/)]
  Sketch3DSettings Sketch3DSettings { [DispId(83886345 /*0x05000109*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the DisabledCommandList object. This object allows the document to disable specific commands. This list contains commands that are disabled in addition to those specified by the DisabledCommandTypes property.</summary>
  [DispId(83886347 /*0x0500010B*/)]
  DisabledCommandList DisabledCommandList { [DispId(83886347 /*0x0500010B*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the EnvironmentManager object.</summary>
  [DispId(83886348 /*0x0500010C*/)]
  EnvironmentManager EnvironmentManager { [DispId(83886348 /*0x0500010C*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the active lighting style object.</summary>
  [DispId(83886349 /*0x0500010D*/)]
  LightingStyle ActiveLightingStyle { [DispId(83886349 /*0x0500010D*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83886349 /*0x0500010D*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that returns the LightingStyles collection object.</summary>
  [DispId(83886350 /*0x0500010E*/)]
  LightingStyles LightingStyles { [DispId(83886350 /*0x0500010E*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886351 /*0x0500010F*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void BatchEdit([MarshalAs(UnmanagedType.BStr), In] string BatchEditParams, out MemberManagerErrorsEnum Error);

  /// <summary>Read-write property that gets and sets whether this part is intended to be used as a substitute part.</summary>
  [DispId(83886352 /*0x05000110*/)]
  bool IsSubstitutePart { [DispId(83886352 /*0x05000110*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83886352 /*0x05000110*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(83886353)]
  ReferenceStatusEnum SubstitutePartStatus { [DispId(83886353), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83886354)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool UpdateSubstitutePart([In] bool IgnoreErrors = true);

  /// <summary>Property that returns the ObjectVisibility object providing override visibility controls for objects in the document. Changes are not saved with the document.</summary>
  [DispId(83886355)]
  ObjectVisibility ObjectVisibility { [DispId(83886355), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886340 /*0x05000104*/)]
  PartComponentDefinitions ComponentDefinitions { [DispId(83886340 /*0x05000104*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886346 /*0x0500010A*/)]
  bool _ExcludeFromBOM { [DispId(83886346 /*0x0500010A*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83886346 /*0x0500010A*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the DisplaySettings object. The DisplaySettings object provides access to various display appearance related document settings.</summary>
  [DispId(83886356)]
  DisplaySettings DisplaySettings { [DispId(83886356), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>In order to provide better handling of system resources Inventor does not load all of the data when a document is opened but delays loading information until it is needed.&amp;nbsp;A common need in many programs is to have the user select vertices on parts.&amp;nbsp;Instead of loading the part model in order to return the true selected Vertex, Inventor returns a GenericObject.&amp;nbsp;You can use this method to obtain more information about the selected object.&amp;nbsp;If it is a vertex you can get the point coordinates without forcing the entire model to be loaded, or if you do need to do additional processing that requires access to the full model you can also force that by using the "SelectedObject" argument.</summary>
  /// <param name="Selection">
  ///     <summary>Input GenericObject that was obtained through a selection.</summary>
  /// </param>
  /// <param name="ObjectType">
  ///     <summary>Output ObjectTypeEnum value that indicates the type of object selected.</summary>
  /// </param>
  /// <param name="AdditionalData">
  ///                 <summary>Output NameValueMap object that provides any additional information for the entity. The following describes the data currently returned. Object TypeNameValue
  /// VertexPointPoint</summary>
  ///             </param>
  /// <param name="ContainingOccurrence">
  ///     <summary>Output ComponentOccurrence object that contains the entity that was selected.</summary>
  /// </param>
  /// <param name="SelectedObject">
  ///     <summary>Optional output that returns the actual entity that was selected.  If this argument is provided then Inventor will load whatever additional data is required from the referenced document in order to provide the entity</summary>
  /// </param>
  /// <returns />
  [DispId(83886357)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetSelectedObject(
    [MarshalAs(UnmanagedType.Interface), In] GenericObject Selection,
    out ObjectTypeEnum ObjectType,
    [MarshalAs(UnmanagedType.Interface)] out NameValueMap AdditionalData,
    [MarshalAs(UnmanagedType.Interface)] out ComponentOccurrence ContainingOccurrence,
    [MarshalAs(UnmanagedType.Struct), In, Out, Optional] ref object SelectedObject);

  /// <summary>Read-only property that returns an Assets collection object that contains all of the assets, regardless of their type, that are associated with the document.</summary>
  [DispId(83886358)]
  Assets Assets { [DispId(83886358), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns Assets collection object that contains the appearances associated with the document.</summary>
  [DispId(83886359)]
  AssetsEnumerator AppearanceAssets { [DispId(83886359), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets Assets collection object that contains the materials associated with the document.</summary>
  [DispId(83886360)]
  AssetsEnumerator MaterialAssets { [DispId(83886360), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Get AssetsEnumerator object that contains the physical properties associated with the document.</summary>
  [DispId(83886364)]
  AssetsEnumerator PhysicalAssets { [DispId(83886364), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the default appearance for the part.</summary>
  [DispId(83886361)]
  Asset ActiveAppearance { [DispId(83886361), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83886361), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the default material for the part.</summary>
  [DispId(83886362)]
  Asset ActiveMaterial { [DispId(83886362), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83886362), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the source of the appearance for the part. Setting to kMaterialAppearance will clear appearance override so the document uses the appearance associated with active material.</summary>
  [DispId(83886363)]
  AppearanceSourceTypeEnum AppearanceSourceType { [DispId(83886363), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83886363), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] set; }

  [DispId(83886365)]
  string _Printer3DName { [DispId(83886365), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83886365), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Read-only property that returns whether this document is embedded into another document.</summary>
  [DispId(83886366)]
  bool IsEmbeddedDocument { [DispId(83886366), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the document in which this document is embedded in. This returns Nothing if the IsEmbeddedDocument is False.</summary>
  [DispId(83886367)]
  _Document EmbeddingDocument { [DispId(83886367), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the FlatPatternSettings object.</summary>
  [DispId(83886368 /*0x05000120*/)]
  FlatPatternSettings FlatPatternSettings { [DispId(83886368 /*0x05000120*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886369)]
  string ActiveAnnotationsStandard { [DispId(83886369), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(83886369), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets the TextStylesEnumerator object.</summary>
  [DispId(83886370)]
  TextStylesEnumerator TextStyles { [DispId(83886370), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886371)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExecutePromptToChoose3daStyle();

  /// <summary>Read-only property that returns the full file name of the associative foreign file. This property returns empty string if the IsEmbeddedDocument returns False.</summary>
  [DispId(83886372)]
  string AssociativeForeignFilename { [DispId(83886372), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property to get or set the active mark style object.</summary>
  [DispId(83886373)]
  MarkStyle ActiveMarkStyle { [DispId(83886373), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83886373), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Get the document's mark styles.</summary>
  [DispId(83886374)]
  MarkStylesEnumerator MarkStyles { [DispId(83886374), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
