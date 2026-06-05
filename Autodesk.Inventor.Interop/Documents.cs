// Decompiled with JetBrains decompiler
// Type: Inventor.Documents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.CustomMarshalers;

#nullable disable
namespace Inventor;

/// <summary>The Document collection object contains all in-memory Inventor documents.</summary>
[Guid("70109AA2-63C1-11D2-B78B-0060B0EC020B")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface Documents : IEnumerable
{
  [DispId(0)]
  _Document this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [DispId(2130706471)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  _Document get_ItemByName([MarshalAs(UnmanagedType.BStr), In] string FullDocumentName);

  /// <summary>Creates a new of the specified type. Optionally, a template file can be specified instead.</summary>
  /// <param name="DocumentType">
  ///     <summary>Input that specifies the type of document to add. If the DocumentType argument is specified to be kDrawingDocumentObject, the method will honor the application option to decide whether to use an idw template or an Inventor DWG template.</summary>
  /// </param>
  /// <param name="TemplateFileName">
  ///     <summary>Input String that specifies the name of the template file.</summary>
  /// </param>
  /// <param name="CreateVisible">
  ///     <summary>Optional input Boolean that specifies whether the created document or template is visible.</summary>
  /// </param>
  /// <returns />
  [DispId(50332417 /*0x03000301*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  _Document Add([In] DocumentTypeEnum DocumentType, [MarshalAs(UnmanagedType.BStr), In] string TemplateFileName = "", [In] bool CreateVisible = true);

  /// <summary>Method that opens the specified Inventor document.</summary>
  /// <param name="FullDocumentName">
  ///     <summary>Input String that specifies the full document name of the document to open. If only the FullFileName is specified for part and assembly documents, the master document within the file is opened.</summary>
  /// </param>
  /// <param name="OpenVisible">
  ///     <summary>Optional input Boolean that specifies whether to open the document as visible.</summary>
  /// </param>
  /// <returns />
  [DispId(50332418 /*0x03000302*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  _Document Open([MarshalAs(UnmanagedType.BStr), In] string FullDocumentName, [In] bool OpenVisible = true);

  /// <summary>Method that opens the specified Inventor document.</summary>
  /// <param name="FullDocumentName">
  ///     <summary>Input String that specifies the full document name of the document to open. If only the FullFileName is specified for an assembly, the master document within the file is opened.</summary>
  /// </param>
  /// <param name="Options">
  ///     <summary>Input NameValueMap object that specifies additional options for open. (An empty NameValueMap object can be provided). See Remarks section for the valid options.</summary>
  /// </param>
  /// <param name="OpenVisible">
  ///     <summary>Optional input Boolean that specifies whether to open the document as visible. If not specified, the document is opened visible.</summary>
  /// </param>
  /// <returns />
  [DispId(50332419 /*0x03000303*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  _Document OpenWithOptions([MarshalAs(UnmanagedType.BStr), In] string FullDocumentName, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Options, [In] bool OpenVisible = true);

  /// <summary>Method that closes all the documents in the current Inventor session. Changes are not saved to any of the documents. In other words, if there are dirty documents in the collection, changes made to them will be lost.</summary>
  /// <param name="UnreferencedOnly">
  ///     <summary>Optional input Boolean that indicates whether to close only the unreferenced documents. If not specified, a value of False is assumed and all documents are closed. Examples of unreferenced documents: * Create a new assembly, place an instance of a part "block.ipt", (provided block.ipt is not open in it's own window) and then delete the instance in the assembly. At this point, block.ipt is an unreferenced document. * Set the Suppressed property of a ComponentOccurrence to True within an API Transaction (or a ChangeProcessor). Assuming that the document that this occurrence was referencing is not referenced elsewhere, it becomes an "unreferenced" document. </summary>
  /// </param>
  /// <returns />
  [DispId(50332420 /*0x03000304*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CloseAll([In] bool UnreferencedOnly = false);

  /// <summary>Gets the collection of visible documents.</summary>
  [DispId(50332421 /*0x03000305*/)]
  DocumentsEnumerator VisibleDocuments { [DispId(50332421 /*0x03000305*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Query Loaded documents.</summary>
  [DispId(50332422 /*0x03000306*/)]
  int LoadedCount { [DispId(50332422 /*0x03000306*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
