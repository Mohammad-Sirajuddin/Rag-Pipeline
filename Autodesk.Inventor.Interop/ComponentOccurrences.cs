// Decompiled with JetBrains decompiler
// Type: Inventor.ComponentOccurrences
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

/// <summary>Provides access to the objects within an assembly and supports methods to create new occurrences.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("5DF86024-6B16-11D3-B794-0060B0F159EF")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ComponentOccurrences : IEnumerable
{
  [DispId(0)]
  ComponentOccurrence this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [DispId(2130706471)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ComponentOccurrence get_ItemByName([MarshalAs(UnmanagedType.BStr), In] string Name);

  /// <summary>Method that creates a new for an existing part or subassembly. This method is the equivalent of the 'Place Component' command.</summary>
  /// <param name="FullDocumentName">
  ///     <summary>Input string that specifies the full document name of the part or the sub-assembly. If only the FullFileName is specified, the master document within the file is used.</summary>
  /// </param>
  /// <param name="Position">
  ///     <summary>Input object that defines the location and orientation to position the occurrence.</summary>
  /// </param>
  /// <returns />
  [DispId(67114545)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ComponentOccurrence Add([MarshalAs(UnmanagedType.BStr), In] string FullDocumentName, [MarshalAs(UnmanagedType.Interface), In] Matrix Position);

  /// <summary>Method that creates a new for a new part or subassembly. This method is the equivalent of the 'Create Component' command.</summary>
  /// <param name="CompDef">
  ///     <summary>Input object that will be referenced when creating the new occurrence.</summary>
  /// </param>
  /// <param name="Position">
  ///     <summary>Input object that defines the location and orientation to position the occurrence.</summary>
  /// </param>
  /// <returns />
  [DispId(67114546)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ComponentOccurrence AddByComponentDefinition([MarshalAs(UnmanagedType.Interface), In] ComponentDefinition CompDef, [MarshalAs(UnmanagedType.Interface), In] Matrix Position);

  /// <summary>Method that creates an of an iPartMember in this AssemblyComponentDefinition. The iPartMember is specified by a factory and a row in the factory.</summary>
  /// <param name="FactoryFileName">
  ///     <summary>Input String that specifies the full filename of the iPart factory.</summary>
  /// </param>
  /// <param name="Position">
  ///     <summary>Input Matrix that defines the position and orientation of the iPart placement within the assembly.</summary>
  /// </param>
  /// <param name="Row">
  ///     <summary>Optional input Variant that specifies the row for the member within the factory. The row index is specified either by a Long (row index), a String (part identifier, i.e. ''[Height=1.000 in][Length=2.000 in][Radius=0.250 in]''), or an iPartTableRow object.</summary>
  /// </param>
  /// <returns />
  [DispId(67114547)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ComponentOccurrence AddiPartMember([MarshalAs(UnmanagedType.BStr), In] string FactoryFileName, [MarshalAs(UnmanagedType.Interface), In] Matrix Position, [MarshalAs(UnmanagedType.Struct), In, Optional] object Row);

  /// <summary>Method that creates an of an iPartMember in this AssemblyComponentDefinition. The iPartMember is specified by a custom factory and a row in the factory.</summary>
  /// <param name="FactoryFileName">
  ///     <summary>Input String that specifies the full filename of the iPart factory.</summary>
  /// </param>
  /// <param name="Position">
  ///     <summary>Input object that defines the position and orientation of the iPart placement within the assembly.</summary>
  /// </param>
  /// <param name="FullFileName">
  ///     <summary>Input String that defines the filename of the resulting member. If the filename is not specified the default filename for the row will be used. In the case of a custom factory the filename must be specified and is not optional.</summary>
  /// </param>
  /// <param name="Row">
  ///     <summary>Optional input Variant that specifies the row for the member within the factory. The row index is specified either by a Long (row index), a String (part identifier, i.e. ''[Height=1.000 in][Length=2.000 in][Radius=0.250 in]''), or an iPartTableRow object.</summary>
  /// </param>
  /// <param name="CustomInput">
  ///     <summary>Optional input array of Strings that specifies the input to use for the custom input. If the factory is a custom factory and this is not supplied the default values for custom values are used. The custom input strings are supplied in a column order. If the factory is not a custom factory this argument is ignored.</summary>
  /// </param>
  /// <returns />
  [DispId(67114548)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ComponentOccurrence AddCustomiPartMember(
    [MarshalAs(UnmanagedType.BStr), In] string FactoryFileName,
    [MarshalAs(UnmanagedType.Interface), In] Matrix Position,
    [MarshalAs(UnmanagedType.BStr), In] string FullFileName,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Row,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object CustomInput);

  [DispId(67114549)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ComponentOccurrence _AddUsingiMates([MarshalAs(UnmanagedType.BStr), In] string FullDocumentName, [MarshalAs(UnmanagedType.Interface), In] Matrix Position);

  /// <summary>Method that adds a new occurrence into the assembly. This method is the equivalent of using the Place Component command with the "Use iMate" check box checked. The method returns a failure if no matches are found.</summary>
  /// <param name="FullDocumentName">
  ///     <summary>Input string that specifies the full document name of the part or the sub-assembly. If only the FullFileName is specified, the master document within the file is used.</summary>
  /// </param>
  /// <param name="PlaceAllMatching">
  ///     <summary>Optional input Boolean that indicates whether to place multiple components corresponding to all iMate definition matches in the assembly. If specified to be True, multiple ComponentOccurrences could be returned. If specified to be False, a single ComponentOccurrence corresponding to the first match is returned.</summary>
  /// </param>
  /// <param name="Options">
  ///     <summary>Input NameValueMap object that specifies additional options for creating the occurrence. (An empty NameValueMap object can be provided). See Remarks for valid options.</summary>
  /// </param>
  /// <returns />
  [DispId(67114555)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ComponentOccurrencesEnumerator AddUsingiMates(
    [MarshalAs(UnmanagedType.BStr), In] string FullDocumentName,
    [In] bool PlaceAllMatching = false,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);

  /// <summary>Method that creates a virtual component definition and adds an occurrence based on that definition.</summary>
  /// <param name="Name">
  ///     <summary>Input string that specifies the name of the virtual component.</summary>
  /// </param>
  /// <param name="Position">
  ///     <summary>Input Matrix object that defines the location and orientation to position the occurrence.</summary>
  /// </param>
  /// <returns />
  [DispId(67114552)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ComponentOccurrence AddVirtual([MarshalAs(UnmanagedType.BStr), In] string Name, [MarshalAs(UnmanagedType.Interface), In] Matrix Position);

  [DispId(67114550)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ComponentOccurrencesEnumerator get_AllLeafOccurrences([MarshalAs(UnmanagedType.Struct), In, Optional] object LeafDefinition);

  [DispId(67114551)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ComponentOccurrencesEnumerator get_AllReferencedOccurrences([MarshalAs(UnmanagedType.IDispatch), In] object Object);

  /// <summary>Method that creates a new occurrence for an existing part or subassembly. This method is the equivalent of the "Place Component" command.</summary>
  /// <param name="FullDocumentName">
  ///     <summary>Input string that specifies the full document name of the part or the sub-assembly. If only the FullFileName is specified, the master document within the file is used.</summary>
  /// </param>
  /// <param name="Position">
  ///     <summary>Input Matrix object that defines the location and orientation to position the occurrence.</summary>
  /// </param>
  /// <param name="Options">
  ///                 <summary>Input NameValueMap object that specifies additional options for creating the occurrence. (An empty NameValueMap object can be provided). The valid options are:
  /// NameValue TypeValid Document Type
  /// PrivateRepresentationFileNameString Assembly
  /// DesignViewRepresentation String Part,Assembly
  /// DesignViewAssociative Boolean Part,Assembly
  /// PositionalRepresentation String Assembly
  /// ModelState String Part,Assembly
  /// 
  /// Notes:
  /// PrivateRepresentationFileName: If a PrivateRepresentationFileName (an idv file name) is specified, the DesignViewRepresentation name should be one of the private design views within that idv file else an error will occur.
  /// ModelState: Typically, the ModelState to use should be provided in the form of a FullDocumentName (first argument). But if this is provided separately, you should make sure that it does not conflict with the FullDocumentName argument by providing FullFileName as the first argument rather than a FullDocumentName.</summary>
  ///             </param>
  /// <returns />
  [DispId(67114553)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ComponentOccurrence AddWithOptions(
    [MarshalAs(UnmanagedType.BStr), In] string FullDocumentName,
    [MarshalAs(UnmanagedType.Interface), In] Matrix Position,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Options);

  /// <summary>Method that creates an occurrence of an iAssemblyMember in an assembly. The iAssemblyMember is specified by a factory and a row in the factory.</summary>
  /// <param name="FactoryDocumentName">
  ///     <summary>String that specifies the full document name of the iAssembly factory.</summary>
  /// </param>
  /// <param name="Position">
  ///     <summary>Matrix that defines the position and orientation of the iAssembly member placement within the assembly.</summary>
  /// </param>
  /// <param name="Row">
  ///     <summary>Optional input Variant that specifies the row for the member within the factory. The row index is specified either by a Long (row index), a String (MemberName of a member), or an iAssemblyTableRow object. If not specified, the default row within the factory is used.</summary>
  /// </param>
  /// <param name="Options">
  ///                 <summary>Optional input NameValueMap object that specifies additional options for creating the occurrence. The valid options are:
  /// Name Value Type
  /// PrivateRepresentationFileName String
  /// DesignViewRepresentation String
  /// PositionalRepresentation String
  /// UseiMate Boolean
  /// PrivateRepresentationFileName As String If a PrivateRepresentationFileName (an idv file name) is specified, the DesignViewRepresentation name should be one of the private design views within that idv file else an error will occur.</summary>
  ///             </param>
  /// <returns />
  [DispId(67114554)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ComponentOccurrence AddiAssemblyMember(
    [MarshalAs(UnmanagedType.BStr), In] string FactoryDocumentName,
    [MarshalAs(UnmanagedType.Interface), In] Matrix Position,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Row,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);
}
