// Decompiled with JetBrains decompiler
// Type: Inventor.FileManager
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The FileManager object provides access to file-related utility functions.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[DefaultMember("Type")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("B00506C6-BEB7-47F6-8B1B-A5CB5DCD09B3")]
[ComImport]
public interface FileManager
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that deletes the specified file.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String that specifies the full path and filename of the file to delete.</summary>
  /// </param>
  /// <param name="FileManagementOption">
  ///     <summary>Input constant that specifies how to handle the results of the file operation.</summary>
  /// </param>
  /// <returns />
  [DispId(50378241)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void DeleteFile([MarshalAs(UnmanagedType.BStr), In] string FullFileName, [In] FileManagementEnum FileManagementOption = FileManagementEnum.kNoForceFile);

  /// <summary>Method that copies the specified Autodesk Inventor file (.ipt, .idw, .ipt etc.) from one location to another.</summary>
  /// <param name="SourceFullFileName">
  ///     <summary>Input String that specifies the full path and filename of the file to copy.</summary>
  /// </param>
  /// <param name="DestinationFullFileName">
  ///     <summary>Input String that specifies the full path and filename in which to place the results of the copy procedure.</summary>
  /// </param>
  /// <param name="FileManagementOption">
  ///     <summary>Input constant that specifies how to handle the results of the file operation.</summary>
  /// </param>
  /// <returns />
  [DispId(50378242)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CopyFile(
    [MarshalAs(UnmanagedType.BStr), In] string SourceFullFileName,
    [MarshalAs(UnmanagedType.BStr), In] string DestinationFullFileName,
    [In] FileManagementEnum FileManagementOption = FileManagementEnum.kNoForceFile);

  /// <summary>Method that moves the specified file from one location to another.</summary>
  /// <param name="SourceFullFileName">
  ///     <summary>Input String that specifies the full path and filename of the file to move.</summary>
  /// </param>
  /// <param name="DestinationFullFileName">
  ///     <summary>Input String that specifies the full path and filename in which to place the results of the move procedure.</summary>
  /// </param>
  /// <param name="FileManagementOption">
  ///     <summary>Input constant that specifies how to handle the results of the file operation.</summary>
  /// </param>
  /// <returns />
  [DispId(50378243)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void MoveFile(
    [MarshalAs(UnmanagedType.BStr), In] string SourceFullFileName,
    [MarshalAs(UnmanagedType.BStr), In] string DestinationFullFileName,
    [In] FileManagementEnum FileManagementOption = FileManagementEnum.kNoForceFile);

  /// <summary>Method that specifies the template to use when creating a file.</summary>
  /// <param name="DocumentType">
  ///     <summary>Input constant that specifies the type of to create.</summary>
  /// </param>
  /// <param name="SystemOfMeasure">
  ///     <summary>Input constant that specifies the system of measure to use in the drawing being created.</summary>
  /// </param>
  /// <param name="DraftingStandard">
  ///     <summary>Input constant that specifies the drafting standard to use in the drawing being created.</summary>
  /// </param>
  /// <param name="DocumentSubType">
  ///     <summary>Input constant (GUID) that specifies the subtype of the document to be created (sheet metal or weldment).</summary>
  /// </param>
  /// <returns />
  [DispId(50378244)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetTemplateFile(
    [In] DocumentTypeEnum DocumentType,
    [In] SystemOfMeasureEnum SystemOfMeasure = SystemOfMeasureEnum.kDefaultSystemOfMeasure,
    [In] DraftingStandardEnum DraftingStandard = DraftingStandardEnum.kDefault_DraftingStandard,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DocumentSubType);

  /// <summary>Creates and returns a unique, persistent identifier for the specified file.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String that specifies the full path and filename of the file.</summary>
  /// </param>
  /// <param name="Identifier">
  ///     <summary>The Identifier for the file.</summary>
  /// </param>
  /// <param name="AbsolutePath">
  ///     <summary>String specifying the absolute path to the file.</summary>
  /// </param>
  /// <returns />
  [DispId(50378245)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetIdentifierFromFileName([MarshalAs(UnmanagedType.BStr), In] string FullFileName, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] Identifier, [MarshalAs(UnmanagedType.BStr), In] string AbsolutePath = "");

  /// <summary>Property that returns the fully qualified name of a file using its unique identifier. The identifier must have been obtained from the GetIdentifierFromFileName method.</summary>
  /// <param name="Identifier">
  ///     <summary>The identifier obtained from the GetIdentifierFromFileName method.</summary>
  /// </param>
  /// <param name="FullFileName">
  ///     <summary>Output String value that specifies the full filename of the file.</summary>
  /// </param>
  /// <param name="AbsolutePath">
  ///     <summary>String specifying the absolute path to the file.</summary>
  /// </param>
  /// <returns />
  [DispId(50378246)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetFileNameFromIdentifier(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] Identifier,
    [MarshalAs(UnmanagedType.BStr)] out string FullFileName,
    [MarshalAs(UnmanagedType.BStr), In] string AbsolutePath = "");

  /// <summary>Property that gets the object that fires the File Manager related events.</summary>
  [DispId(50378247)]
  FileManagerEvents FileManagerEvents { [DispId(50378247), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the FilesEnumerator object</summary>
  [DispId(50378248)]
  FilesEnumerator Files { [DispId(50378248), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the full document name which is a unique identifier for an open Document. The returned string is the full file name concatenated with the model state name for a part or assembly document.</summary>
  /// <param name="FullFileName">
  ///     <summary />
  /// </param>
  /// <param name="ModelStateName">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50378249)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetFullDocumentName([MarshalAs(UnmanagedType.BStr), In] string FullFileName, [MarshalAs(UnmanagedType.BStr), In] string ModelStateName = "");

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50378250)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetLevelOfDetailName([MarshalAs(UnmanagedType.BStr), In] string FullDocumentName);

  /// <summary>Returns the full file name given its full document name.</summary>
  /// <param name="FullDocumentName">
  ///     <summary>Input String that specifies the full document name.</summary>
  /// </param>
  /// <returns />
  [DispId(50378251)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetFullFileName([MarshalAs(UnmanagedType.BStr), In] string FullDocumentName);

  /// <summary>Method that returns the names of all the design view representations contained within the input file (either *.iam, *.ipt or *.idv).</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String that specifies the file (*.iam, *.ipt or *.idv) to retrieve the design view names from. A FullDocumentName can also be specified. If an idv file is specified, the private design views contained within it are returned.</summary>
  /// </param>
  /// <returns />
  [DispId(50378252)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)]
  string[] GetDesignViewRepresentations([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Method that returns the names of all the positional representations contained within the input assembly file.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String that specifies the file to retrieve the positinal representations from.</summary>
  /// </param>
  /// <returns />
  [DispId(50378253)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)]
  string[] GetPositionalRepresentations([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  [DispId(50378254)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)]
  string[] GetLevelOfDetailRepresentations([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50378259)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetLastActiveLevelOfDetailRepresentation([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Validate the input filename and replace illegal filename characters with something more appropriate.</summary>
  /// <param name="FileName">
  ///     <summary>Filename to validate.</summary>
  /// </param>
  /// <param name="ValidFileName">
  ///     <summary>Validated filename.</summary>
  /// </param>
  /// <returns />
  [DispId(50378255)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsFileNameValid([MarshalAs(UnmanagedType.BStr), In] string FileName, [MarshalAs(UnmanagedType.BStr)] out string ValidFileName);

  /// <summary>Gets the set of direct file references from a DWG file.</summary>
  /// <param name="DocumentOrFileName">
  ///     <summary>Input String that specifies the full document or file name.</summary>
  /// </param>
  /// <returns />
  [DispId(50378256)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)]
  string[] GetDWGDocumentReferences([MarshalAs(UnmanagedType.Struct), In] object DocumentOrFileName);

  /// <summary>Method that returns whether the input file is an Inventor DWG file.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input string that specifies the full file name of a DWG file.</summary>
  /// </param>
  /// <returns />
  [DispId(50378257)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsInventorDWG([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Gets the Scripting.FileSystemObject in Inventor process.</summary>
  [DispId(50378258)]
  object FileSystemObject { [DispId(50378258), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Refreshes all documents in memory to the latest version on disk.</summary>
  /// <returns />
  [DispId(50378260)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RefreshAllDocuments();

  /// <summary>Method that returns the name of the design view representation that was active when the file was last saved.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String that specifies the full file name (currently only supported for assembly documents).</summary>
  /// </param>
  /// <returns />
  [DispId(50378261)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetLastActiveDesignViewRepresentation([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Returns the object that encapsulates the version of the software with which this file was last saved.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input string value that indicates the full filename of an Inventor file.</summary>
  /// </param>
  /// <returns />
  [DispId(50378262)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SoftwareVersion SoftwareVersionSaved([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Method that returns the names of all the AutoCAD block definitions contained within the input DWG file. The input file can be an AutoCAD DWG or an Inventor DWG.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String that specifies the full file name of the AutoCAD or Inventor DWG file from which to return the block definition names.</summary>
  /// </param>
  /// <returns />
  [DispId(50378263)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)]
  string[] GetAutoCADBlockDefinitions([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Returns a value indicating the current state of the express graphics in the specified assembly.</summary>
  /// <param name="AssemblyFullFilename">
  ///     <summary>Input String that specifies the assembly full filename.</summary>
  /// </param>
  /// <returns />
  [DispId(50378264)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  CachedGraphicsStatusEnum GetExpressGraphicsStatus([MarshalAs(UnmanagedType.BStr), In] string AssemblyFullFilename);

  /// <summary>Returns the number of uniquely referenced documents the input document had at the time it was last saved. This is the number that is used in determining whether or not an assembly will open in Express mode or Full mode.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input string value that indicates the assembly full filename.</summary>
  /// </param>
  /// <returns />
  [DispId(50378265)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  int ReferencedDocumentCount([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Returns whether the input assembly will open in Express mode by default.</summary>
  /// <param name="FullFileName">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50378266)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool WillOpenExpressDefault([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Method that checks whether a foreign CAD file can be associatively imported into Inventor document or not.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String value that specifies the full filename of a CAD file. Valid filename can be an AnyCAD filename or Inventor part or assembly filename.</summary>
  /// </param>
  /// <returns />
  [DispId(50378267)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool CanCADFileBeAssociativelyImported([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Returns whether the input file is an Inventor Component (part or assembly).</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String value that specifies full file name.</summary>
  /// </param>
  /// <returns />
  [DispId(50378268)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsInventorComponent([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Method that returns whether the input CAD file is a future CAD file. If an invalid CAD filename is provided an error would occur.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String value that specifies the full filename of a CAD file. Valid filename can be an AnyCAD filename or Inventor part or assembly filename.</summary>
  /// </param>
  /// <returns />
  [DispId(50378269)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsFutureCADFile([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50378270)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetCADFileStructure([MarshalAs(UnmanagedType.BStr), In] string FullFileName, [MarshalAs(UnmanagedType.BStr), In] string ResultXML);

  /// <summary>Method that returns whether the input string indicates an embedded document path.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String value that specifies the full filename of a file.</summary>
  /// </param>
  /// <returns />
  [DispId(50378271)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsEmbeddedDocumentPath([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Method that returns the short filename of an embedded document path.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input the full filename of an embedded document.</summary>
  /// </param>
  /// <returns />
  [DispId(50378272)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetEmbeddedDocumentShortName([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Method that gets the array of strings containing the SHX font name list.</summary>
  /// <param name="BigFont">
  ///     <summary>Optional input Boolean value that specifies whether to get the big font name list or not. This default to False means to return the common SHX font name list, when set this to True the big font name list will be returned.</summary>
  /// </param>
  /// <returns />
  [DispId(50378273)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)]
  string[] GetSHXFontList([MarshalAs(UnmanagedType.Struct), In, Optional] object BigFont);

  /// <summary>Method that returns the names of all the model states contained within the input file.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String value that specifies the full filename of a document. This can be a full filename of a part or assembly document.</summary>
  /// </param>
  /// <returns />
  [DispId(50378274)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)]
  string[] GetModelStates([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Method that returns the name of the model state given its full document name.</summary>
  /// <param name="FullDocumentName">
  ///     <summary>Input String value that specifies the full document name of a document.</summary>
  /// </param>
  /// <returns />
  [DispId(50378275)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetModelStateName([MarshalAs(UnmanagedType.BStr), In] string FullDocumentName);

  /// <summary>Method that returns the name of the model state that was active when the file was last saved.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String value that specifies the full filename of a document. This can be a full filename of a part or assembly document.</summary>
  /// </param>
  /// <returns />
  [DispId(50378276)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetLastActiveModelState([MarshalAs(UnmanagedType.BStr), In] string FullFileName);
}
