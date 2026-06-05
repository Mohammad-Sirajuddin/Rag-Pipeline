// Decompiled with JetBrains decompiler
// Type: Inventor.WeldmentComponentDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The WeldmentComponentDefinition object provides access to all of the assembly and weldment information of a weldment assembly.</summary>
[Guid("9A750C49-0384-4CD8-B1D9-DAADD3E28657")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface WeldmentComponentDefinition
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns all of the result SurfaceBody objects contained within this ComponentDefinition.</summary>
  [DispId(67113265)]
  SurfaceBodies SurfaceBodies { [DispId(67113265), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the collection object.</summary>
  [DispId(67113268)]
  ComponentOccurrences Occurrences { [DispId(67113268), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the containing Document object.</summary>
  [DispId(67113270)]
  object Document { [DispId(67113270), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the object that directly deals with I/O to and from a storage-medium, including Streams(IStream).</summary>
  [DispId(67113273)]
  DataIO DataIO { [DispId(67113273), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ClientGraphicsCollection object.</summary>
  [DispId(67113280)]
  ClientGraphicsCollection ClientGraphicsCollection { [DispId(67113280), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a string that can be used to determine if the document has been modified. This version string is changed every time the assembly is modified. By saving a previous version string, you can compare the current version string to see if the assembly has been modified.</summary>
  [DispId(67113281)]
  string ModelGeometryVersion { [DispId(67113281), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets how the component is used/viewed in a BOM.</summary>
  [DispId(67113282)]
  BOMStructureEnum BOMStructure { [DispId(67113282), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67113282), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the BOMQuantity object.</summary>
  [DispId(67113283)]
  BOMQuantity BOMQuantity { [DispId(67113283), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a Box object which contains the opposing points of a rectangular box that is guaranteed to enclose this object.</summary>
  [DispId(67113285)]
  Box RangeBox { [DispId(67113285), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets a bounding box that tightly encloses all the solid and surface bodies under the ComponentDefinition.</summary>
  [DispId(67113288)]
  Box PreciseRangeBox { [DispId(67113288), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the oriented minimum range box for this object.</summary>
  [DispId(67113289)]
  OrientedBox OrientedMinimumRangeBox { [DispId(67113289), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(67113286)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectsEnumerator FindUsingPoint(
    [MarshalAs(UnmanagedType.Interface), In] Point Point,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4), In] ref SelectionFilterEnum[] ObjectTypes,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ProximityTolerance,
    [In] bool VisibleObjectsOnly = true);

  [DispId(67113269)]
  ComponentDefinitionReferences ImmediateReferencedDefinitions { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(67113269), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(67113284)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _InvalidateSketchNodes();

  [DispId(67113287)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectsEnumerator FindUsingVector(
    [MarshalAs(UnmanagedType.Interface), In] Point OriginPoint,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector Direction,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4), In] ref SelectionFilterEnum[] ObjectTypes,
    [In] bool UseCylinder = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ProximityTolerance,
    [In] bool VisibleObjectsOnly = true,
    [MarshalAs(UnmanagedType.Struct), Optional] out object LocationPoints);

  /// <summary>Method that gets the unused sketches and work features.</summary>
  /// <param name="UnusedGeometries">
  ///     <summary>Output ObjectCollection object the includes the unused sketches and work features.</summary>
  /// </param>
  /// <returns />
  [DispId(67113296)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetUnusedGeometries([MarshalAs(UnmanagedType.Interface)] out ObjectCollection UnusedGeometries);

  /// <summary>Method that purges unused sketches and work features.</summary>
  /// <param name="UnusedGeometries">
  ///     <summary>Optional input ObjectCollection that including the sketches and work features to purge. The unused sketches and work features can be retrieved using GetUnusedGeometries method. If this is not provided then all unused sketches and work features will be purged.</summary>
  /// </param>
  /// <returns />
  [DispId(67113297)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PurgeUnusedGeometries([MarshalAs(UnmanagedType.Struct), In, Optional] object UnusedGeometries);

  /// <summary>Property that returns the parent of the object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  _AssemblyDocument Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the AssemblyConstraints collection object.</summary>
  [DispId(100663809 /*0x06000201*/)]
  AssemblyConstraints Constraints { [DispId(100663809 /*0x06000201*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the parameters collection.</summary>
  [DispId(100663810 /*0x06000202*/)]
  Parameters Parameters { [DispId(100663810 /*0x06000202*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property returning an AssemblyEvents collection object.</summary>
  [DispId(100663811 /*0x06000203*/)]
  AssemblyEvents AssemblyEvents { [DispId(100663811 /*0x06000203*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the MassProperties object. This supports performing mass properties calculations for the entire assembly.</summary>
  [DispId(100663812 /*0x06000204*/)]
  MassProperties MassProperties { [DispId(100663812 /*0x06000204*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that fires a ray through the part or assembly and returns the entities intersected by the ray. The objects intersected by the ray are returned in the order in which they are intersected, with the first entities returned being those closest to the clipping plane.</summary>
  /// <param name="RayStartPoint">
  ///     <summary>Input object that defines the start point of the ray in model space.</summary>
  /// </param>
  /// <param name="RayDirection">
  ///     <summary>Input object that defines the direction of the ray. The ray is infinite in the direction defined.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Input Double that defines the radius of the ray. This value is specified in centimeters. Defining a radius for a ray allows the intersection to be within a given tolerance. This radius essentially results in the definition of a cylinder whose axis lies along the axis defined by the RayStartPoint and RayDirection. The intersection result is between the cylinder and the model's entities. A value higher than zero is recommended, though not explicitly required.</summary>
  /// </param>
  /// <param name="FoundEntities">
  ///     <summary>Output that returns the entities that were intersected by the ray.</summary>
  /// </param>
  /// <param name="LocationPoints">
  ///     <summary>Output that returns a set of Point objects. One Point object is returned for each entity in the FoundEntities list. The point defines the coordinate of the intersection between the ray and the corresponding entity.</summary>
  /// </param>
  /// <param name="FindFirstOnly">
  ///     <summary>Optional input Boolean that specifies whether to find just the first entity in the ray's path. If False (the default) then all entities found are returned.</summary>
  /// </param>
  /// <returns />
  [DispId(100663813 /*0x06000205*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void FindUsingRay(
    [MarshalAs(UnmanagedType.Interface), In] Point RayStartPoint,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector RayDirection,
    [In] double Radius,
    [MarshalAs(UnmanagedType.Interface)] out ObjectsEnumerator FoundEntities,
    [MarshalAs(UnmanagedType.Interface)] out ObjectsEnumerator LocationPoints,
    [In] bool FindFirstOnly = false);

  /// <summary>Method that analyzes the interference between two components. The input ObjectCollections contain the component occurrences that are to be checked for interference. If only one set is provided then interference checking is performed between all occurrences provided in the set. If two sets are provided then the overlap between the components of the two collections are calculated.</summary>
  /// <param name="Set1">
  ///     <summary>Input that contains ComponentOccurrenceobjects. If this set is provided without Set2, all occurrences in the set are checked for interference against all other occurrences in the set.</summary>
  /// </param>
  /// <param name="Set2">
  ///     <summary>Optional input that contains ComponentOccurrence objects. When this set is provided the occurrences in Set1 are checked for interference against the occurrences in Set2.</summary>
  /// </param>
  /// <returns />
  [DispId(100663814 /*0x06000206*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  InterferenceResults AnalyzeInterference([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Set1, [MarshalAs(UnmanagedType.Struct), In, Optional] object Set2);

  /// <summary>Method that returns the pattern element this occurrence represents.</summary>
  [DispId(100663815 /*0x06000207*/)]
  OccurrencePatterns OccurrencePatterns { [DispId(100663815 /*0x06000207*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the WorkAxes collection object that encapsulates all of the work axes defined in this ComponentDefinition.</summary>
  [DispId(100663817 /*0x06000209*/)]
  WorkAxes WorkAxes { [DispId(100663817 /*0x06000209*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the WorkPlanes collection object that encapsulates all of the work planes defined in this ComponentDefinition.</summary>
  [DispId(100663816 /*0x06000208*/)]
  WorkPlanes WorkPlanes { [DispId(100663816 /*0x06000208*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the WorkPoints collection object that encapsulates all of the work points defined in this ComponentDefinition.</summary>
  [DispId(100663818 /*0x0600020A*/)]
  WorkPoints WorkPoints { [DispId(100663818 /*0x0600020A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the iMateDefinitions collection object associated with this assembly.</summary>
  [DispId(100663819 /*0x0600020B*/)]
  iMateDefinitions iMateDefinitions { [DispId(100663819 /*0x0600020B*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the iMateResults collection object associated with this assembly.</summary>
  [DispId(100663820 /*0x0600020C*/)]
  iMateResults iMateResults { [DispId(100663820 /*0x0600020C*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the that is currently in edit.</summary>
  [DispId(100663821 /*0x0600020D*/)]
  ComponentOccurrence ActiveOccurrence { [DispId(100663821 /*0x0600020D*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100663824 /*0x06000210*/)]
  string Master { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(100663824 /*0x06000210*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(100663827)]
  string ActivePositionalState { [DispId(100663827), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(100663827), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(100663828)]
  bool MasterActive { [DispId(100663828), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the specified object proxy scoped into this assembly, trimming any portion of the context from any assembly in which this assembly is a subassembly. In other words, for the given object proxy, this method makes a new object proxy which has this component definition as the context definition.</summary>
  /// <param name="ObjectProxy">
  ///     <summary>An object representing an Object Proxy - known in earlier versions of Inventor as a Geom Proxy. Each Object Proxy has an associated ComponentOccurrence, which has a property called ContextDefinition. The value of this property is the top level ComponentDefinition.</summary>
  /// </param>
  /// <returns />
  [DispId(100663822 /*0x0600020E*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.IDispatch)]
  object AdjustProxyContext([MarshalAs(UnmanagedType.IDispatch), In] object ObjectProxy);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(100663823 /*0x0600020F*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetPositionalStates([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In, Out] ref string[] PositionalStates);

  /// <summary>Property that returns the BOM object.</summary>
  [DispId(100663825)]
  BOM BOM { [DispId(100663825), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the Features collection for this assembly (assembly features).</summary>
  [DispId(100663826)]
  Features Features { [DispId(100663826), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the RepresentationsManager object.</summary>
  [DispId(100663829)]
  RepresentationsManager RepresentationsManager { [DispId(100663829), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that converts an assembly to an iAssemblyFactory. The newly created iAssemblyFactory object will have an empty excel spreadsheet.</summary>
  /// <returns />
  [DispId(100663830)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  iAssemblyFactory CreateFactory();

  /// <summary>Property that returns if the assembly is an iAssembly factory or not. It returns True in the case where the assembly is a factory. If True, the factory can be obtained using the iAssemblyFactory property.</summary>
  [DispId(100663831)]
  bool IsiAssemblyFactory { [DispId(100663831), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns if the assembly is an iAssembly Member or not. It returns True in the case where the assembly is a member. If True, the member can be obtained using the iAssemblyMember property.</summary>
  [DispId(100663832)]
  bool IsiAssemblyMember { [DispId(100663832), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the iAssemblyFactory object. This property will return Nothing in the case where the assembly is not an iAssembly Factory. You can determine this by using the IsiAssemblyFactory property.</summary>
  [DispId(100663833)]
  iAssemblyFactory iAssemblyFactory { [DispId(100663833), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the iAssemblyMember object. This property will return Nothing in the case where the assembly is not an iAssembly Member. You can determine this by using the IsiAssemblyMember property.</summary>
  [DispId(100663834)]
  iAssemblyMember iAssemblyMember { [DispId(100663834), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100663835)]
  Material DefaultMaterial { [DispId(100663835), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(100663835), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets the Sketches collection for this assembly component.</summary>
  [DispId(100663836)]
  PlanarSketches Sketches { [DispId(100663836), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that transforms a collection of occurrences.</summary>
  /// <param name="Occurrences">
  ///     <summary>Input ObjectCollection that contains the ComponentOccurrence objects to be transformed. The collection can only contain top level occurrences from the document. An exception is the case of a flexible occurrence within the top level assembly, in which case, deeper level occurrences may be provided.</summary>
  /// </param>
  /// <param name="Transforms">
  ///     <summary>Input ObjectCollection that contains Matrix objects defining the transform for the input occurrences. The collection must have the same number of objects as the number of input occurrences, else the method returns an error. The collection can also contain a single Matrix, in which case all occurrences are transformed similarly using the single Matrix.</summary>
  /// </param>
  /// <param name="IgnoreConstraints">
  ///     <summary>Optional input Boolean which specifies whether to transform the occurrences without re-applying the current assembly constraints. An update of the Assembly will honor the constraints and ignore these transforms. If not specified, a default value of False is used (i.e. constraints are honored).</summary>
  /// </param>
  /// <returns />
  [DispId(100663838)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void TransformOccurrences(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection Occurrences,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection Transforms,
    [In] bool IgnoreConstraints = false);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(100663837)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RigidBodyResults RigidBodyAnalysis(
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Options,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object UniqueOccurrences,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object UniqueOccurrenceSettings);

  /// <summary>Property that returns the SurfaceBodies collection. Surface bodies within the assembly is not currently supported by Inventor. The returned SurfaceBodies collection will be a collection of zero.</summary>
  /// <param name="Features">
  ///     <summary>Input ObjectCollection that contains the list of features to suppress.</summary>
  /// </param>
  /// <returns />
  [DispId(100663839)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SuppressFeatures([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Features);

  /// <summary>Method that unsuppresses previously suppressed features.</summary>
  /// <param name="Features">
  ///     <summary>Input ObjectCollection that contains the list of features to unsuppress.</summary>
  /// </param>
  /// <returns />
  [DispId(100663840 /*0x06000220*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void UnsuppressFeatures([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Features);

  /// <summary>Sets the End of Part marker to the top or bottom of the browser.</summary>
  /// <param name="SetToTop">
  ///     <summary>Input Boolean that specifies whether the "End of Features" node is to be moved to the top or the bottom of the modeling portion of the browser. If True, the marker is moved to the top of the browser, just below the Origin folder. If False, it is moved to the bottom of the browser modeling section of the browser.</summary>
  /// </param>
  /// <returns />
  [DispId(100663841)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetEndOfFeaturesToTopOrBottom([In] bool SetToTop);

  /// <summary>Gets the current end of Features position in the browser in an assembly.</summary>
  /// <param name="After">
  ///     <summary>The assembly feature or sketch that the "End of Features" node is positioned immediately after.  If the "End of Features" node is at the top of the tree this will return Nothing.</summary>
  /// </param>
  /// <param name="Before">
  ///     <summary>The assembly feature or sketch that the "End of Features" node is positioned immediately before.  If the "End of Features" node is at the bottom of the tree this will return Nothing.</summary>
  /// </param>
  /// <returns />
  [DispId(100663842)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetEndOfFeaturesPosition([MarshalAs(UnmanagedType.IDispatch)] out object After, [MarshalAs(UnmanagedType.IDispatch)] out object Before);

  /// <summary>Property that returns the UserCoordinateSystems collection object.</summary>
  [DispId(100663844)]
  UserCoordinateSystems UserCoordinateSystems { [DispId(100663844), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that marks all the input objects as exported.</summary>
  /// <param name="Objects">
  ///     <summary>Collection of objects to mark as exported.</summary>
  /// </param>
  /// <returns />
  [DispId(100663845)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExportObjects([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Objects);

  /// <summary>Read-only property that returns the BIMComponent object associated with this component definition.</summary>
  [DispId(100663846)]
  BIMComponent BIMComponent { [DispId(100663846), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the SimulationManager object.&amp;nbsp;This object provides access to the various simulation API’s.</summary>
  [DispId(100663847)]
  SimulationManager SimulationManager { [DispId(100663847), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that creates an occurrence finder object that allows you to find all occurrences that are visible or hidden by a defined amount. By default, visible is defined by a portion of the part being visible from any view of the part. Optionally you can specify a camera to limit the viewing angle and the extents.</summary>
  /// <param name="Visible">
  ///     <summary>Input Boolean that defines if visible or hidden objects should be found. If True then fully and partially visible occurrences will be returned. If False, completely and partially hidden occurrences will be returned.</summary>
  /// </param>
  /// <param name="PercentageVisible">
  ///     <summary>Input Double that defines the percentage of the component that can be visible or hidden. A value of 1 (100%) indicates that all components that are visible at all, or that are completely hidden (depending on the Visible argument) will be returned. A value of 0 (0%) indicates that the most visible or hidden components will be returned.</summary>
  /// </param>
  /// <param name="Compact">
  ///     <summary>Input Boolean that defines if all components that are found within an assembly will be consolidated so that their parent assembly is returned instead of each one of the child components. A value of True indicates that they will be consolidated.</summary>
  /// </param>
  /// <returns />
  [DispId(100663848)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  VisibleOccurrenceFinder CreateVisibleOccurrenceFinder(
    [In] bool Visible,
    [In] double PercentageVisible,
    [In] bool Compact);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(100663849)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void DeleteObjects([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Objects);

  /// <summary>Property that returns the objects that have appearance overrides in the active design view. The objects returned in the collection can include occurrences.</summary>
  [DispId(100663850)]
  ObjectsEnumerator AppearanceOverridesObjects { [DispId(100663850), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Clears the appearance overrides on the provided objects. The objects can include faces, features, work surfaces, surface bodies and occurrences.</summary>
  /// <param name="AppearanceOverrideObjects">
  ///     <summary>Optional input ObjectCollection including occurrences to clear their appearance overrides. If this argument is not provided, then it will clear all the appearance overrides in active design view.  If an object is provided that does not have an override, it is ignored.</summary>
  /// </param>
  /// <returns />
  [DispId(100663851)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ClearAppearanceOverrides([MarshalAs(UnmanagedType.Struct), In, Optional] object AppearanceOverrideObjects);

  /// <summary>Gets and sets the default material associated with the assembly component. This is the material that is used for newly created virtual components.</summary>
  [DispId(100663852)]
  Asset DefaultVirtualComponentMaterial { [DispId(100663852), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(100663852), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-only property that returns the AssemblyJoints collection object which provides access to the existing joints in the assembly and provides the capability to create new joints.</summary>
  [DispId(100663853)]
  AssemblyJoints Joints { [DispId(100663853), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that creates a GeometryIntent object.&amp;nbsp;GeometryIntent objects are used as input when creating assembly joints.&amp;nbsp;They are used to identify geometry and specific locations on that geometry.</summary>
  /// <param name="Geometry">
  ///                 <summary>Input object that specifies the geometry.
  /// Valid input objects are proxies of SketchLine, SketchCircle, SketchArc, SketchEllipse, SketchEllipticalArc, Edge, or Face objects. </summary>
  ///             </param>
  /// <param name="Intent">
  ///     <summary>Optional input that specifies a specific position on the geometry. This can be a value from PointIntentEnum, a Point, or a GeometryIntent object that specifies a position on the geometry relative to model space, a double value indicating a position in the parametric space of the input curve.</summary>
  /// </param>
  /// <returns />
  [DispId(100663854)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  GeometryIntent CreateGeometryIntent([MarshalAs(UnmanagedType.IDispatch), In] object Geometry, [MarshalAs(UnmanagedType.Struct), In, Optional] object Intent);

  /// <summary>Method that hides all of the assembly constraints, joints and iMate objects in the document.</summary>
  /// <returns />
  [DispId(100663855)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void HideAllRelationships();

  /// <summary>Read-only property that returns the ModelAnnotations collection object.</summary>
  [DispId(100663856 /*0x06000230*/)]
  ModelAnnotations ModelAnnotations { [DispId(100663856 /*0x06000230*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the PointClouds collection object that encapsulates all of the point clouds defined in this Component Definition.</summary>
  [DispId(100663857)]
  PointClouds PointClouds { [DispId(100663857), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the ImportedComponents collection object.</summary>
  [DispId(100663858)]
  ImportedComponents ImportedComponents { [DispId(100663858), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that process the property of a collection of occurrences.</summary>
  /// <param name="pOccurrences">
  ///     <summary>Input ObjectCollection that contains the ComponentOccurrence objects to set the grounded on. The collection can contain top-level occurrences only, if occurrences within a subassembly are specified then they will be ignored.</summary>
  /// </param>
  /// <param name="PropertyName">
  ///     <summary>Input String that indicates the property of the occurrences to set. Valid properties include: Grounded.</summary>
  /// </param>
  /// <param name="Value">
  ///                 <summary>Input value to set for the occurrences for their property. Valid values for the properties are as below:
  /// PropertyName = “Grounded”. Value = Boolean that indicates whether the occurrences are grounded or not. A value of True indicates that their grounded will be turned on. The Occurrences collection can contain top-level occurrences only, if occurrences within a subassembly are specified then they will be ignored.</summary>
  ///             </param>
  /// <returns />
  [DispId(100663859)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetOccurrencesProperty([MarshalAs(UnmanagedType.Interface), In] ObjectCollection pOccurrences, [MarshalAs(UnmanagedType.BStr), In] string PropertyName, [MarshalAs(UnmanagedType.Struct), In] object Value);

  /// <summary>Read-only property that returns the ModelStates object.</summary>
  [DispId(100663860)]
  ModelStates ModelStates { [DispId(100663860), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns whether the document is a model state factory document or not.</summary>
  [DispId(100663861)]
  bool IsModelStateFactory { [DispId(100663861), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns whether the document is a model state member document or not.</summary>
  [DispId(100663862)]
  bool IsModelStateMember { [DispId(100663862), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the model state factory document when IsModelStateMember returns True.</summary>
  [DispId(83886647)]
  _Document FactoryDocument { [DispId(83886647), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the RevitExports collection object.</summary>
  [DispId(100663864)]
  RevitExports RevitExports { [DispId(100663864), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100663865)]
  bool SubstituteUpdateModelGeometriesOnly { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(100663865), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100663865), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the Welds object.</summary>
  [DispId(100673281)]
  Welds Welds { [DispId(100673281), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100673282)]
  Material Material { [DispId(100673282), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(100673282), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that returns the Machining object associated with this Weldment.</summary>
  [DispId(100673286)]
  Machining Machining { [DispId(100673286), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the Preparations object associated with this Weldment.</summary>
  [DispId(100673288)]
  Preparations Preparations { [DispId(100673288), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the associated WeldsComponentDefinition object.</summary>
  [DispId(100673283)]
  WeldsComponentDefinition WeldsComponentDefinition { [DispId(100673283), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(100673284)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RenderStyle GetEndFillRenderStyle(out StyleSourceTypeEnum StyleSourceType);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(100673285)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetEndFillRenderStyle([In] StyleSourceTypeEnum StyleSourceType, [MarshalAs(UnmanagedType.Struct), In, Optional] object RenderStyle);

  /// <summary>Gets and sets the currrent appearance used for the end caps of a weld. Setting to Nothing removes the overrides so that the caps use same appearance as the weld beads.</summary>
  [DispId(100673289)]
  Asset WeldEndFillAppearance { [DispId(100673289), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(100673289), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and set the source of the appearance for the end caps of a weld bead. Setting to kWeldsAppearance will clear any overrides so that the caps use same appearance as the weld beads.</summary>
  [DispId(100673290)]
  AppearanceSourceTypeEnum WeldEndFillAppearanceSourceType { [DispId(100673290), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100673290), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the material of the welds.</summary>
  [DispId(100673291)]
  Asset WeldBeadMaterial { [DispId(100673291), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(100673291), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Get and sets current appearance used for the weld beads. Setting to Nothing removes the overrides so that the weld bead uses the appearance associated with the weld material.</summary>
  [DispId(100673292)]
  Asset WeldBeadAppearance { [DispId(100673292), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(100673292), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the source of the appearance for the weld bead. Setting to kMaterialAppearance will clear any overrides so that weld bead use the appearance associated with the weld material.</summary>
  [DispId(100673293)]
  AppearanceSourceTypeEnum WeldBeadAppearanceSourceType { [DispId(100673293), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100673293), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
