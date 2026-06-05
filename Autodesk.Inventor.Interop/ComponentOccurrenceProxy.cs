// Decompiled with JetBrains decompiler
// Type: Inventor.ComponentOccurrenceProxy
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>This is an assembly-context proxy object derived from its native definition-context object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("46AEA719-4302-11D4-B7AB-0060B0F159EF")]
[ComImport]
public interface ComponentOccurrenceProxy
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  AssemblyComponentDefinition Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a Boolean specifying whether the occurrence path contains body-modifying assembly features.</summary>
  [DispId(67113806)]
  bool HasBodyOverride { [DispId(67113806), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the SurfaceBodies collection for the occurrence. This property applies to occurrences that represent a part and provides access to the B-Rep of that part. The B-Rep queries will return coordinate data in the context of the component definition that served as the starting point to access the occurrence, which can also be accessed through the ContextDefinition property.</summary>
  [DispId(67113784)]
  SurfaceBodies SurfaceBodies { [DispId(67113784), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets/Sets the human-readable name of this Component Occurrence.</summary>
  [DispId(67113787)]
  string Name { [DispId(67113787), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(67113787), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that returns the object this occurrence is in the context of. For example, all coordinate data returned by the definition is in the space of this ComponentDefinition.</summary>
  [DispId(67113778)]
  ComponentDefinition ContextDefinition { [DispId(67113778), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the object this occurrence references.</summary>
  [DispId(67113779)]
  ComponentDefinition Definition { [DispId(67113779), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the type of the Document whose occurrence this is.</summary>
  [DispId(67113801)]
  DocumentTypeEnum DefinitionDocumentType { [DispId(67113801), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent of this occurrence. This property is only valid for the occurrences in a multi-level assembly that are not in the top level. The parent occurrence is the occurrence representing the subassembly this occurrence is contained within.</summary>
  [DispId(67113780)]
  ComponentOccurrence ParentOccurrence { [DispId(67113780), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the path of immediate (directly instanced) occurrences that make up this occurrence.</summary>
  [DispId(67113808)]
  ComponentOccurrencesEnumerator OccurrencePath { [DispId(67113808), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the collection of occurrences for an occurrence. This property applies to occurrences that represent a subassembly. The collection returned provides access to the occurrences contained within the subassembly. If this collection is obtained from an occurrence that represents a part, it will not contain any occurrences.</summary>
  [DispId(67113781)]
  ComponentOccurrencesEnumerator SubOccurrences { [DispId(67113781), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns and sets the transformation for the occurrence. The transformation matrix defines the position and orientation of the component within the assembly. When setting the transform of an occurrence the actual change in position and orientation of the occurrence is limited by the constraints on the occurrence.</summary>
  [DispId(67113782)]
  Matrix Transformation { [DispId(67113782), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67113782), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Method that sets the position and orientation of the occurrence, ignoring any constraints on the occurrence. When the assembly is recomputed the occurrence will reposition to honor the constraints.</summary>
  /// <param name="Matrix">
  ///     <summary>Input object that specifies the position and orientation of the occurrence.</summary>
  /// </param>
  /// <returns />
  [DispId(67113795)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetTransformWithoutConstraints([MarshalAs(UnmanagedType.Interface), In] Matrix Matrix);

  /// <summary>Method that creates a proxy object for input object. A proxy object represents another object within the assembly space. Queries made on the proxy object are returned with respect to the assembly space, not the space the real geometry exists in.</summary>
  /// <param name="Geometry">
  ///     <summary>Input entity to create a proxy for. This entity must exist under the tree of this occurrence.</summary>
  /// </param>
  /// <param name="Result">
  ///     <summary>Output proxy object created.</summary>
  /// </param>
  /// <returns />
  [DispId(67113783)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CreateGeometryProxy([MarshalAs(UnmanagedType.IDispatch), In] object Geometry, [MarshalAs(UnmanagedType.IDispatch)] out object Result);

  /// <summary>Property returns the collection of constraints that are acting on the occurrence.</summary>
  [DispId(67113788)]
  AssemblyConstraintsEnumerator Constraints { [DispId(67113788), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>'Put' is Inventor Only: Gets/Sets the Boolean flag that specifies whether this Occurrence is grounded or not.</summary>
  [DispId(67113789)]
  bool Grounded { [DispId(67113789), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67113789), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>'Put' is Inventor Only: Gets/Sets the Boolean flag that specifies whether this Occurrence is visible or not.</summary>
  [DispId(67113790)]
  bool Visible { [DispId(67113790), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67113790), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>'Put' is Inventor Only: Gets/Sets the Boolean flag that specifies whether this Occurrence is adaptive or not.</summary>
  [DispId(67113791)]
  bool Adaptive { [DispId(67113791), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67113791), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>'Put' is Inventor Only: Gets/Sets the Boolean flag that specifies whether this Occurrence is enabled or not.</summary>
  [DispId(67113792)]
  bool Enabled { [DispId(67113792), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67113792), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that deletes the occurrence. This is the equivalent of the user deleting the occurrence interactively.</summary>
  /// <returns />
  [DispId(67113793)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Deletes this component occurrence.</summary>
  /// <param name="SkipDocumentSave">
  ///     <summary>Optional input Boolean value to specify if skip save the source document of the occurrence. This default to False if not specified.</summary>
  /// </param>
  /// <returns />
  [DispId(67113855)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete2([In] bool SkipDocumentSave = false);

  /// <summary>Method that replaces the occurrence or all instances of an occurrence with another file.</summary>
  /// <param name="FileName">
  ///     <summary>Input filename of the new file to be used to replace the existing occurrence.</summary>
  /// </param>
  /// <param name="ReplaceAll">
  ///     <summary>Input Boolean that indicates whether the current occurrence should be replaced for all instances of this occurrence.</summary>
  /// </param>
  /// <returns />
  [DispId(67113794)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Replace([MarshalAs(UnmanagedType.BStr), In] string FileName, [In] bool ReplaceAll);

  /// <summary>Replaces this component occurrence with another component. Can save replaced component and unset adaptivity.</summary>
  /// <param name="FileName">
  ///     <summary>Input String value indicates the full document name of another document to be used to replace the existing occurrence.</summary>
  /// </param>
  /// <param name="ReplaceAll">
  ///     <summary>Input Boolean that indicates whether the current occurrence should be replaced or all instances of this occurrence should be replaced.</summary>
  /// </param>
  /// <param name="SaveEdits">
  ///     <summary>Optional input Boolean that specifies whether to save the edits in the component(s) that is being replaced. This defaults to False indicating the edits won’t be saved.</summary>
  /// </param>
  /// <param name="KeepAdaptivity">
  ///     <summary>Optional input Boolean that specifies whether to keep the adaptivity after replacing the component(s). This defaults to False indicating the adaptivity is removed after replacement.</summary>
  /// </param>
  /// <returns />
  [DispId(67113856)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Replace2([MarshalAs(UnmanagedType.BStr), In] string FileName, [In] bool ReplaceAll, [MarshalAs(UnmanagedType.Struct), In, Optional] object SaveEdits, [MarshalAs(UnmanagedType.Struct), In, Optional] object KeepAdaptivity);

  [DispId(67113796)]
  RenderStyle RenderStyle { [DispId(67113796), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(67113796), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  [DispId(67113830)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RenderStyle GetRenderStyle(out StyleSourceTypeEnum StyleSourceType);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(67113831)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetRenderStyle([In] StyleSourceTypeEnum StyleSourceType, [MarshalAs(UnmanagedType.Struct), In, Optional] object RenderStyle);

  /// <summary>Property that returns the MassProperties object. This supports performing mass properties calculations for this particular occurrence.</summary>
  [DispId(67113797)]
  MassProperties MassProperties { [DispId(67113797), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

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

  /// <summary>Property that returns the pattern element this occurrence represents. In the case where this occurrence is not part of a pattern this property returns Nothing. The IsPatternElement property can be used to check if this occurrence is part of a pattern.</summary>
  [DispId(67113799)]
  OccurrencePatternElement PatternElement { [DispId(67113799), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that changes the row in the iPartTable this iPartMember represents. This method can be used only if the iPartMember property is True.</summary>
  /// <param name="NewRow">
  ///     <summary>Specifies the new row from the factory. The row index is specified either by a Long (row index), a String (MemberName of a member or DocumentName of a member), or an iPartTableRow object.</summary>
  /// </param>
  /// <param name="CustomInput">
  ///     <summary>Optional input array of Strings that specifies the input to use for the custom input. If the factory is a custom factory and this is not supplied the default values for custom values are used. The custom input strings are supplied in a column order. If the factory is not a custom factory this argument is ignored.</summary>
  /// </param>
  /// <returns />
  [DispId(67113803)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ChangeRowOfiPartMember([MarshalAs(UnmanagedType.Struct), In] object NewRow, [MarshalAs(UnmanagedType.Struct), In, Optional] object CustomInput);

  /// <summary>Property that specifies if the ComponentOccurence is an iPartMember. The property is True if the ComponentOccurence is an iPartMember.</summary>
  [DispId(67113804)]
  bool IsiPartMember { [DispId(67113804), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Activates this component occurrence for editing by the end user via the user interface.</summary>
  /// <returns />
  [DispId(67113805)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Edit();

  /// <summary>Property that returns the iMateDefinitions that are available from this occurrence. The iMateDefinition objects returned are actually proxies for the various iMateDefinition objects. These can be used as input to the Add and ValidResult methods of the iMateResults object.</summary>
  [DispId(67113807)]
  iMateDefinitionsEnumerator iMateDefinitions { [DispId(67113807), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the action types valid for this component occurrence.</summary>
  [DispId(67113809)]
  ActionTypeEnum DisabledActionTypes { [DispId(67113809), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67113809), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns a Box object which contains the opposing points of a rectangular box that is guaranteed to enclose this object.</summary>
  [DispId(67113810)]
  Box RangeBox { [DispId(67113810), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a Box object which contains the opposing points of a rectangular box that tightly encloses this object.</summary>
  [DispId(67113891)]
  Box PreciseRangeBox { [DispId(67113891), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the oriented minimum range box for this object.</summary>
  [DispId(67113892)]
  OrientedBox OrientedMinimumRangeBox { [DispId(67113892), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(67113811)]
  string ActivePositionalState { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(67113811), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(67113811), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets and sets the BOM structure override.</summary>
  [DispId(67113813)]
  BOMStructureEnum BOMStructure { [DispId(67113813), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67113813), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the display mode type - default or override.</summary>
  /// <param name="DisplayModeSourceType">
  ///     <summary>Enum indicating the display mode.</summary>
  /// </param>
  /// <returns />
  [DispId(67113835)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  DisplayModeEnum GetDisplayMode(
    out DisplayModeSourceTypeEnum DisplayModeSourceType);

  /// <summary>Sets the display mode and type - default or override.</summary>
  /// <param name="DisplayModeSourceType">
  ///     <summary>Enum indicating the display mode type.</summary>
  /// </param>
  /// <param name="DisplayMode">
  ///     <summary>The display mode.</summary>
  /// </param>
  /// <returns />
  [DispId(67113815)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetDisplayMode([In] DisplayModeSourceTypeEnum DisplayModeSourceType, [MarshalAs(UnmanagedType.Struct), In, Optional] object DisplayMode);

  /// <summary>Only works for assembly occurrences.&amp;nbsp;Gets and sets the Boolean flag that specifies whether the assembly is flexible.</summary>
  [DispId(67113817)]
  bool Flexible { [DispId(67113817), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67113817), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns an enumeration of descriptors that represent the native document references held by this document.</summary>
  [DispId(67113818)]
  DocumentDescriptor ReferencedDocumentDescriptor { [DispId(67113818), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the active Positional Representation for this occurrence.</summary>
  [DispId(67113819)]
  string ActivePositionalRepresentation { [DispId(67113819), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(67113819), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(67113820)]
  string ActiveLevelOfDetailRepresentation { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(67113820), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(67113834)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetLevelOfDetailRepresentation([MarshalAs(UnmanagedType.BStr), In] string Representation, [In] bool SkipDocumentSave = false);

  [DispId(67113821)]
  string ActiveDesignViewRepresentation { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(67113821), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Method that sets a design view representation for an assembly occurrence.</summary>
  /// <param name="Representation">
  ///     <summary>String that specifies the Design View Representation to set on the occurrence. The method returns a failure if a representation with this name is not found in the referenced assembly or in the private representation file (if specified).</summary>
  /// </param>
  /// <param name="Reserved">
  ///     <summary />
  /// </param>
  /// <param name="Associative">
  ///     <summary>Optional input Boolean that indicates whether to associatively apply the design view. If set to True, any changes to the design view in the referenced assembly will show in this occurrence. If not specified, a value of False is used. This method fails if the input representation is a private design view representation and a value of True is specified for this argument (i.e. the associative option is invalid for private design views).</summary>
  /// </param>
  /// <returns />
  [DispId(67113822)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetDesignViewRepresentation([MarshalAs(UnmanagedType.BStr), In] string Representation, [MarshalAs(UnmanagedType.BStr), In] string Reserved = "", [In] bool Associative = false);

  /// <summary>Property that returns whether the ComponentOccurrence is an iAssemblyMember. The property returns True if the ComponentOccurrence is an iAssemblyMember. This property always returns False for occurrences of part documents.</summary>
  [DispId(67113823)]
  bool IsiAssemblyMember { [DispId(67113823), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(67113824)]
  bool CustomAdaptive { [DispId(67113824), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(67113824), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(67113825)]
  object InterchangeableComponents { [DispId(67113825), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(67113825), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Method that changes the row in the iAssemblyFactory this occurrence references. This method can be used only if the IsiAssemblyMember property returns True.</summary>
  /// <param name="NewRow">
  ///     <summary>Specifies the new row from the factory. The row index is specified either by a Long (row index), a String (MemberName of a member or DocumentName of a member), or an iAssemblyTableRow object.</summary>
  /// </param>
  /// <param name="Options">
  ///     <summary>Optional input NameValueMap object that specifies additional options for modifying the occurrence. This argument is currently ignored.</summary>
  /// </param>
  /// <returns />
  [DispId(67113826)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ChangeRowOfiAssemblyMember([MarshalAs(UnmanagedType.Struct), In] object NewRow, [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);

  /// <summary>Property that returns whether this occurrence is suppressed or not.</summary>
  [DispId(67113828)]
  bool Suppressed { [DispId(67113828), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Suppresses this occurrence.</summary>
  /// <param name="SkipDocumentSave">
  ///     <summary>Optional input Boolean value to specify if skip save the source document of the occurrence. This default to False if not specified.</summary>
  /// </param>
  /// <returns />
  [DispId(67113832)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Suppress([In] bool SkipDocumentSave = false);

  /// <summary>Method that unsuppresses the occurrence.</summary>
  /// <returns />
  [DispId(67113833)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Unsuppress();

  /// <summary>Gets and sets the opacity of an occurrence.</summary>
  [DispId(67113829)]
  double OverrideOpacity { [DispId(67113829), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67113829), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that causes the component occurrence to return from the edit mode and into the environment specified by the input argument. If the ComponentOccurrence is not currently active (i.e. this is not the same occurrence as returned by AssemblyComponentDefinition.ActiveOccurrence), then this method does nothing.</summary>
  /// <param name="ExitTo">
  ///     <summary>Input ExitTypeEnum that specifies the environment to exit to. Possible values are kExitToPrevious, kExitToParent and kExitToTop.</summary>
  /// </param>
  /// <returns />
  [DispId(67113836)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExitEdit([In] ExitTypeEnum ExitTo);

  /// <summary>Gets and sets whether to display the degrees of freedom for the occurrence.</summary>
  [DispId(67113837)]
  bool ShowDegreesOfFreedom { [DispId(67113837), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67113837), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that returns the available degrees of freedom for the occurrence.</summary>
  /// <param name="TranslationDegreesCount">
  ///     <summary>Output Long that returns the number of available translational degrees of freedom. The value can be from 0 to 3.</summary>
  /// </param>
  /// <param name="TranslationDegreesVectors">
  ///     <summary>Output ObjectsEnumerator that returns Vector objects corresponding to the available translational degrees of freedom.</summary>
  /// </param>
  /// <param name="RotationDegreesCount">
  ///     <summary>Output Long that returns the number of available rotational degrees of freedom. The value can be from 0 to 3.</summary>
  /// </param>
  /// <param name="RotationDegreesVectors">
  ///     <summary>Output ObjectsEnumerator that returns Vector objects corresponding to the available rotational degrees of freedom.</summary>
  /// </param>
  /// <param name="DOFCenter">
  ///     <summary>Output Point object that returns the DOF center as displayed by Inventor.</summary>
  /// </param>
  /// <returns />
  [DispId(67113838)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetDegreesOfFreedom(
    out int TranslationDegreesCount,
    [MarshalAs(UnmanagedType.Interface)] out ObjectsEnumerator TranslationDegreesVectors,
    out int RotationDegreesCount,
    [MarshalAs(UnmanagedType.Interface)] out ObjectsEnumerator RotationDegreesVectors,
    [MarshalAs(UnmanagedType.Interface)] out Point DOFCenter);

  /// <summary>Property that returns whether this occurrence references a substitute part in the context of a substitute model state.</summary>
  [DispId(67113840)]
  bool IsSubstituteOccurrence { [DispId(67113840), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets whether the component belongs in the contact set.</summary>
  [DispId(67113841)]
  bool ContactSet { [DispId(67113841), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67113841), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets whether the occurrence is excluded in the active row of the iAssembly factory.&amp;nbsp;This property returns False and cannot be set to True if the parent document is not an iAssembly.</summary>
  [DispId(67113843)]
  bool Excluded { [DispId(67113843), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67113843), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(67113812)]
  ReferencedFileDescriptor ReferencedFileDescriptor { [DispId(67113812), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(67113816)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _Replace([MarshalAs(UnmanagedType.BStr), In] string FileName, [In] bool ReplaceAll);

  [DispId(67113777)]
  string _DisplayName { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(67113777), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(67113802)]
  ComponentDefinitionReference DefinitionReference { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(67113802), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(67113800)]
  bool Reference { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(67113800), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67113800), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(67113827)]
  bool LocalAdaptive { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(67113827), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67113827), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(67113814)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _GetDisplayMode(
    out DisplayModeSourceTypeEnum DisplayModeSourceType);

  [DispId(67113839)]
  bool Edited { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(67113839), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that indicates whether this occurrence represents a pattern element. In the case where this occurrence represents a pattern element, this property returns True. The PatternElement property can be used to get that pattern element.</summary>
  [DispId(67113842)]
  bool IsPatternElement { [DispId(67113842), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(67113844)]
  bool _IsSimulationOccurrence { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(67113844), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets whether this occurrence is associative to a design view representation.</summary>
  [DispId(67113845)]
  bool IsAssociativeToDesignViewRepresentation { [DispId(67113845), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67113845), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the current appearance of the component occurrence.</summary>
  [DispId(67113846)]
  Asset Appearance { [DispId(67113846), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67113846), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the source of the appearance for the component occurrence.</summary>
  [DispId(67113847)]
  AppearanceSourceTypeEnum AppearanceSourceType { [DispId(67113847), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67113847), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that shows all of the assembly constraints, joints and iMate objects associated with this occurrence.</summary>
  /// <returns />
  [DispId(67113848)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ShowRelationships();

  /// <summary>Inventor Only: Gets the enumerator that presents the joints applied on this Component Occurrence.</summary>
  [DispId(67113849)]
  AssemblyJointsEnumerator Joints { [DispId(67113849), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets whether this occurrence is an associatively imported occurrence.</summary>
  [DispId(67113850)]
  bool IsAssociativelyImported { [DispId(67113850), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns whether the ComponentOccurrence has an associative imported component.</summary>
  [DispId(67113851)]
  bool HasAssociativeImportedComponent { [DispId(67113851), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the associative ImportedComponent object if the HasAssociativeImportedComponent returns True.</summary>
  [DispId(67113852)]
  ImportedComponent ImportedComponent { [DispId(67113852), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>'Put' is Inventor Only: Gets/Sets the Boolean flag that specifies whether this Occurrence is transparent or not.</summary>
  [DispId(67113853)]
  bool Transparent { [DispId(67113853), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67113853), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that returns the full file name of the associative foreign file. This property returns empty string if the IsAssociativelyImported returns False.</summary>
  [DispId(67113854)]
  string AssociativeForeignFilename { [DispId(67113854), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Read-write property that gets and sets the name of the active model state for an assembly occurrence.</summary>
  [DispId(67113857)]
  string ActiveModelState { [DispId(67113857), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(67113857), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Read-only property that returns a PropertySets object associated with the occurence.</summary>
  [DispId(67113889)]
  PropertySets OccurrencePropertySets { [DispId(67113889), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets whether this occurrence has a PropertySets object.</summary>
  [DispId(67113890)]
  bool OccurrencePropertySetsEnabled { [DispId(67113890), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67113890), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the object in the context of the definition instead of the containing assembly.</summary>
  [DispId(67114033)]
  ComponentOccurrence NativeObject { [DispId(67114033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ComponentOccurrence that the native object is being referenced through. The returned occurrence is the containing occurrence.</summary>
  [DispId(67114035)]
  ComponentOccurrence ContainingOccurrence { [DispId(67114035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
