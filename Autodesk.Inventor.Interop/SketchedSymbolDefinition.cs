// Decompiled with JetBrains decompiler
// Type: Inventor.SketchedSymbolDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The SketchedSymbolDefinition object represents a sketched symbol definition. See the article in the overviews section.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("A907AED3-A78F-11D5-8DF8-0010B541CAA8")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface SketchedSymbolDefinition
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property returning the parent .</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  _DrawingDocument Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that specifies if the sketched symbol definition is being referenced or not. A sketched symbol definition is referenced when an instance of the definition has been placed. A referenced sketched symbol definition cannot be deleted.</summary>
  [DispId(117448449)]
  bool IsReferenced { [DispId(117448449), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that deletes the SketchedSymbolDefinition object. This method will fail in the case where the definition is being referenced. This can be determined by using the IsReferenced property.</summary>
  /// <returns />
  [DispId(117448450)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Property that returns the sketch associated with the sketched symbol definition. The DrawingSketch returned by the Sketch property supports all query functionality but cannot be edited. To edit the contents of a sketched symbol definition, use the Edit method. This creates a copy of the sketched symbol definition's sketch for edit. The ExitEdit method of the SketchedSymbolDefinition can then be used to save the edited sketch as the sketched symbol definition's sketch.</summary>
  [DispId(117448451)]
  DrawingSketch Sketch { [DispId(117448451), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the name of the sketched symbol definition.</summary>
  [DispId(117448452)]
  string Name { [DispId(117448452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(117448452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Method that opens a copy of the sketched symbol definition's sketch for edit in the Sketch environment. The DrawingSketch returned is a new sketch that Autodesk Inventor creates by copying the sketch associated with the sketched symbol definition. Returns \Output DrawingSketch created by copying the sketch associated with the sketched symbol definition.</summary>
  /// <param name="Result">
  ///     <summary>Output DrawingSketch object.  This DrawingSketch is a copy of the DrawingSketch associated with the sketched symbol definition.  This new DrawingSketch is opened within the sketch environment.</summary>
  /// </param>
  /// <returns />
  [DispId(117448453)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Edit([MarshalAs(UnmanagedType.Interface)] out DrawingSketch Result);

  /// <summary>Method that closes the currently active sketch (see below for limitations) and depending on the input parameters, replaces the sketch of the sketched symbol definition with the edited sketch.</summary>
  /// <param name="SaveChanges">
  ///     <summary>Input Boolean that specifies whether to save the changes or not. True indicates to save the changes. Setting this property to False will cause the sketch to close and lose all edits.</summary>
  /// </param>
  /// <param name="SaveAsName">
  ///     <summary>Input String that specifies the name of the new sketched symbol definition to create. This argument is used in the case where the SaveChanges argument is True. If not specified, or an empty string is supplied, the edited sketch replaces the sketch associated with the sketched symbol definition being edited. If a string is supplied, a new sketched symbol definition is created and the edited sketch is used for it. The supplied name must be unique with respect to all other SketchedSymbolDefinition objects in the document.</summary>
  /// </param>
  /// <returns />
  [DispId(117448454)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExitEdit([In] bool SaveChanges = true, [MarshalAs(UnmanagedType.Struct), In, Optional] object SaveAsName);

  [DispId(117448455)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchedSymbolDefinition CopyTo([MarshalAs(UnmanagedType.Interface), In] _DrawingDocument TargetDocument, [In] bool ReplaceExisting = false);

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that generates and returns the reference key for this entity.</summary>
  /// <param name="ReferenceKey">
  ///     <summary>Input/output array of Bytes that contains the reference key.</summary>
  /// </param>
  /// <param name="KeyContext">
  ///     <summary>Input Long that specifies the key context. The key context must be supplied when working with any B-Rep entities (and SurfaceBody, FaceShell, Face, Edge, EdgeUse and Vertex objects). A key context is created using the CreateKeyContext method of the ReferenceKeyManager object. For all other object types, the key context argument is not used and is ignored if provided.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706454)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetReferenceKey([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] ReferenceKey, [In] int KeyContext = 0);

  /// <summary>Saves the sketched symbol definition to the specified library.</summary>
  /// <param name="TargetSketchedSymbolDefinitionLibrary">
  ///     <summary>Input SketchedSymbolDefinitionLibrary object or String that specifies the sketched symbol library name.</summary>
  /// </param>
  /// <param name="RetainResourceFolderStructure">
  ///     <summary>Optional input Boolean that specifies whether retain resource folder structure when save sketched symbol definition to the library.</summary>
  /// </param>
  /// <param name="DestinationFolder">
  ///     <summary>Optional input LibraryFolder that specifies destination folder to save the sketched symbol definition to.</summary>
  /// </param>
  /// <param name="ReplaceExisting">
  ///     <summary>Optional input Boolean that specifies whether replace the existing sketched symbol definition in the library if it has same name with the definition that is being saved to the library.</summary>
  /// </param>
  /// <returns />
  [DispId(117448456)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SaveToLibrary(
    [MarshalAs(UnmanagedType.Struct), In] object TargetSketchedSymbolDefinitionLibrary,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object RetainResourceFolderStructure,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DestinationFolder,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ReplaceExisting);
}
