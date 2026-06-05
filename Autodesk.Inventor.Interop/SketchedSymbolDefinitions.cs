// Decompiled with JetBrains decompiler
// Type: Inventor.SketchedSymbolDefinitions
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

/// <summary>The SketchedSymbolDefinitions collection object provides access to all the existing objects in a drawing document and provides methods to create additional sketched symbol definitions. See the article in the overviews section.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("A907AED1-A78F-11D5-8DF8-0010B541CAA8")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface SketchedSymbolDefinitions : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  SketchedSymbolDefinition this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new sketched symbol definition. This method will fail in the case where a sketch is currently active. You can check for this case using the ActiveEditObject property of the Application object to see if a sketch is active.</summary>
  /// <param name="Name">
  ///     <summary>Input String that defines name of the sketched symbol definition. The name specified must be unique with respect to the other sketched symbol definitions in the document. If a unique name is not specified, an error will occur.</summary>
  /// </param>
  /// <returns />
  [DispId(117448193)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchedSymbolDefinition Add([MarshalAs(UnmanagedType.BStr), In] string Name);

  /// <summary>Read-only property that returns the SketchedSymbolDefinitionLibraries collection object.</summary>
  [DispId(117448194)]
  SketchedSymbolDefinitionLibraries SketchedSymbolDefinitionLibraries { [DispId(117448194), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Imports a new sketched symbol definition from library.</summary>
  /// <param name="SketchedSymbolDefinitionLibrary">
  ///     <summary>Input SketchedSymbolDefinitionLibrary object or String that specifies the sketched symbol library name.</summary>
  /// </param>
  /// <param name="SketchedSymbolDefinitionName">
  ///     <summary>Input String that specifies the name of the sketched symbol definition in the library.</summary>
  /// </param>
  /// <param name="ReplaceExisting">
  ///     <summary>Optional input Boolean that specifies whether replace the existing sketched symbol definition in the document if one with the same name is found in the document.</summary>
  /// </param>
  /// <returns />
  [DispId(117448195)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchedSymbolDefinition AddFromLibrary(
    [MarshalAs(UnmanagedType.Struct), In] object SketchedSymbolDefinitionLibrary,
    [MarshalAs(UnmanagedType.BStr), In] string SketchedSymbolDefinitionName,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ReplaceExisting);

  /// <summary>Saves all the sketched symbol definitions in current document to the specified library.</summary>
  /// <param name="TargetSketchedSymbolDefinitionLibrary">
  ///     <summary>Input SketchedSymbolDefinitionLibrary  object or String that specifies the sketched symbol library name.</summary>
  /// </param>
  /// <param name="RetainResourceFolderStructure">
  ///     <summary>Optional input Boolean that specifies whether retain resource folder structure when save sketched symbol definitions to the library.  This defaults to True indicating the resource folder structure will be retained.</summary>
  /// </param>
  /// <param name="DestinationFolder">
  ///     <summary>Optional input LibraryFolder that specifies destination folder to save the sketched symbol definition to.</summary>
  /// </param>
  /// <param name="ReplaceExisting">
  ///     <summary>Optional input Boolean that specifies whether replace the existing sketched symbol definitions in the library if they have same names with the definitions that are being saved to the library.</summary>
  /// </param>
  /// <returns />
  [DispId(117448196)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SaveAllToLibrary(
    [MarshalAs(UnmanagedType.Struct), In] object TargetSketchedSymbolDefinitionLibrary,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object RetainResourceFolderStructure,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DestinationFolder,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ReplaceExisting);
}
