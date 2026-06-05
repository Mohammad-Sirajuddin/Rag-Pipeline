// Decompiled with JetBrains decompiler
// Type: Inventor.SheetMetalComponentDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The SheetMetalComponentDefinition object derives from the PartComponentDefinition object. It adds the sheet metal-specific behavior to the PartComponentDefinition.</summary>
[Guid("0562B816-F05F-4293-AF39-D2F640E42740")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface SheetMetalComponentDefinition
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

  /// <summary>Property that returns the PartFeatures collection object.</summary>
  [DispId(83886593 /*0x05000201*/)]
  PartFeatures Features { [DispId(83886593 /*0x05000201*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that gets whether the model is currently rolled back to a previous point in the feature history.</summary>
  [DispId(83886619)]
  bool RolledBackForEdit { [DispId(83886619), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the ReferenceComponents collection object.</summary>
  [DispId(83886605 /*0x0500020D*/)]
  ReferenceComponents ReferenceComponents { [DispId(83886605 /*0x0500020D*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the PlanarSketches collection object that encapsulates all of the planar sketches defined in this ComponentDefinition.</summary>
  [DispId(83886599 /*0x05000207*/)]
  PlanarSketches Sketches { [DispId(83886599 /*0x05000207*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the Sketches3D collection object that encapsulates all of the 3D sketches defined in this ComponentDefinition.</summary>
  [DispId(83886614)]
  Sketches3D Sketches3D { [DispId(83886614), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the Parameters collection object that encapsulates all of the parameters defined in this ComponentDefinition.</summary>
  [DispId(83886594 /*0x05000202*/)]
  Parameters Parameters { [DispId(83886594 /*0x05000202*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the WorkAxes collection object.</summary>
  [DispId(83886596 /*0x05000204*/)]
  WorkAxes WorkAxes { [DispId(83886596 /*0x05000204*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the WorkPlanes collection object.</summary>
  [DispId(83886595 /*0x05000203*/)]
  WorkPlanes WorkPlanes { [DispId(83886595 /*0x05000203*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the WorkPoints collection object.</summary>
  [DispId(83886597 /*0x05000205*/)]
  WorkPoints WorkPoints { [DispId(83886597 /*0x05000205*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the collection object that encapsulates all of the work surfaces defined in this PartComponentDefinition.</summary>
  [DispId(83886615)]
  WorkSurfaces WorkSurfaces { [DispId(83886615), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the PartEvents source object.</summary>
  [DispId(83886598 /*0x05000206*/)]
  PartEvents PartEvents { [DispId(83886598 /*0x05000206*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886602 /*0x0500020A*/)]
  Material Material { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83886602 /*0x0500020A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83886602 /*0x0500020A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Mass properties for this ComponentDefinition.</summary>
  [DispId(83886604 /*0x0500020C*/)]
  MassProperties MassProperties { [DispId(83886604 /*0x0500020C*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets/Sets the flag that decides whether the BRep's modifications through its history are saved explicitly in the next save or not (independent of CompactModelHistory setting).</summary>
  [DispId(83886607 /*0x0500020F*/)]
  bool CompactModelHistoryOnNextSave { [DispId(83886607 /*0x0500020F*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83886607 /*0x0500020F*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(83886600 /*0x05000208*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _AutoStitchAndPromote();

  /// <summary>Method that fires a ray through the part or assembly and returns the entities intersected by the ray. The objects intersected by the ray are returned in the order in which they are intersected, with the first entities returned being those closest to the clipping plane.</summary>
  /// <param name="RayStartPoint">
  ///     <summary>Input Point object that defines the start point of the ray in model space.</summary>
  /// </param>
  /// <param name="RayDirection">
  ///     <summary>Input UnitVector object that defines the direction of the ray. The ray is infinite in the direction defined.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Input Double that defines the radius of the ray. This value is specified in centimeters. Defining a radius for a ray allows the intersection to be within a given tolerance. This radius essentially results in the definition of a cylinder whose axis lies along the axis defined by the RayStartPoint and RayDirection. The intersection result is between the cylinder and the model's entities. A value higher than zero is recommended, though not explicitly required.</summary>
  /// </param>
  /// <param name="FoundEntities">
  ///     <summary>Output ObjectsEnumerator that returns the entities that were intersected by the ray.</summary>
  /// </param>
  /// <param name="LocationPoints">
  ///     <summary>Output ObjectsEnumerator that returns a set of Point objects. One Point object is returned for each entity in the FoundEntities list. The point defines the coordinate of the intersection between the ray and the corresponding entity.</summary>
  /// </param>
  /// <param name="FindFirstOnly">
  ///     <summary>Optional input Boolean that specifies whether to find just the first entity in the ray's path. If False (the default) then all entities found are returned.</summary>
  /// </param>
  /// <returns />
  [DispId(83886608 /*0x05000210*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void FindUsingRay(
    [MarshalAs(UnmanagedType.Interface), In] Point RayStartPoint,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector RayDirection,
    [In] double Radius,
    [MarshalAs(UnmanagedType.Interface)] out ObjectsEnumerator FoundEntities,
    [MarshalAs(UnmanagedType.Interface)] out ObjectsEnumerator LocationPoints,
    [In] bool FindFirstOnly = false);

  /// <summary>Converts a part to an iPart factory.</summary>
  /// <returns />
  [DispId(83886609)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  iPartFactory CreateFactory();

  /// <summary>Property that returns the iPartFactory object. This property will fail in the case where the part is not an iPart Factory. You can determine this by using the IsiPartFactory property.</summary>
  [DispId(83886610)]
  iPartFactory iPartFactory { [DispId(83886610), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the iPartMember object.</summary>
  [DispId(83886611)]
  iPartMember iPartMember { [DispId(83886611), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns if the part is an iPart Factory or not. It returns True in the case where the part is a factory. If True, the factory can be obtained using the iPartFactory property.</summary>
  [DispId(83886612)]
  bool IsiPartFactory { [DispId(83886612), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the iPartMember object. This property will fail in the case where the part is not an iPart Member. You can determine this by using the IsiPartMember property.</summary>
  [DispId(83886613)]
  bool IsiPartMember { [DispId(83886613), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the iMateDefinitions collection object associated with this part.</summary>
  [DispId(83886616)]
  iMateDefinitions iMateDefinitions { [DispId(83886616), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that positions the end-of-part marker at the top or bottom of the browser.</summary>
  /// <param name="SetToTop">
  ///     <summary>Input Boolean that specifies whether the end-of-part marker is to be moved to the top or the bottom of the browser. If True, the marker is moved to the top of the browser, just below the Origin folder. If False, it is moved to the bottom of the browser, just below the last item in the browser.</summary>
  /// </param>
  /// <returns />
  [DispId(83886617)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetEndOfPartToTopOrBottom([In] bool SetToTop);

  /// <summary>Method that deletes a collection of objects that belong to the part.</summary>
  /// <param name="Objects">
  ///     <summary>Collection of objects to delete from the part. Valid objects are part features, work features, sketches and 3d sketches.</summary>
  /// </param>
  /// <param name="RetainConsumedSketches">
  ///     <summary>Optional input Boolean indicating if consumed sketches within the feature should be deleted. If the feature being deleted is not a sketch based feature this argument is ignored.</summary>
  /// </param>
  /// <param name="RetainDepFeatsAndSketches">
  ///     <summary>Optional input Boolean that specifies if dependent features and sketches should be deleted. If there are no such dependents this argument is ignored.</summary>
  /// </param>
  /// <param name="RetainDepWorkFeats">
  ///     <summary>Optional input Boolean that specifies if dependent work features should be deleted. If there are no dependent work features this argument is ignored.</summary>
  /// </param>
  /// <returns />
  [DispId(83886618)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void DeleteObjects(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection Objects,
    [In] bool RetainConsumedSketches = false,
    [In] bool RetainDepFeatsAndSketches = false,
    [In] bool RetainDepWorkFeats = false);

  /// <summary>Property that returns the AnalysisManager object.</summary>
  [DispId(83886620)]
  AnalysisManager AnalysisManager { [DispId(83886620), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886606 /*0x0500020E*/)]
  bool CompactModelHistory { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83886606 /*0x0500020E*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83886606 /*0x0500020E*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that suppresses the specified features.</summary>
  /// <param name="Features">
  ///     <summary>Collection of features to suppress.</summary>
  /// </param>
  /// <returns />
  [DispId(83886621)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SuppressFeatures([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Features);

  /// <summary>Method that unsuppresses the specified features.</summary>
  /// <param name="Features">
  ///     <summary>Collection of features to unsuppress.</summary>
  /// </param>
  /// <returns />
  [DispId(83886622)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void UnsuppressFeatures([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Features);

  /// <summary>Gets the current end of part position in the browser (in parts).</summary>
  /// <param name="After">
  ///     <summary>The feature or sketch that the "End of Part" node is positioned immediately after.  If the "End of Part" node is at the top of the tree this will return Nothing.</summary>
  /// </param>
  /// <param name="Before">
  ///     <summary>The feature or sketch that the "End of Part" node is positioned immediately before.  If the "End of Part" node is at the bottom of the tree this will return Nothing.</summary>
  /// </param>
  /// <returns />
  [DispId(83886623)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetEndOfPartPosition([MarshalAs(UnmanagedType.IDispatch)] out object After, [MarshalAs(UnmanagedType.IDispatch)] out object Before);

  /// <summary>Property that returns the SketchBlockDefinitions collection object.</summary>
  [DispId(83886624 /*0x05000220*/)]
  SketchBlockDefinitions SketchBlockDefinitions { [DispId(83886624 /*0x05000220*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the UserCoordinateSystems collection object.</summary>
  [DispId(83886626)]
  UserCoordinateSystems UserCoordinateSystems { [DispId(83886626), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Determines whether the part contains multiple solid bodies or not.</summary>
  [DispId(83886627)]
  bool HasMultipleSolidBodies { [DispId(83886627), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that indicates if this part is a Content Center part or not. A value of True indicates it is a Content Center part.</summary>
  [DispId(83886628)]
  bool IsContentMember { [DispId(83886628), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Marks all the input objects as exported.</summary>
  /// <param name="Objects">
  ///     <summary>Object collection to mark as exported.</summary>
  /// </param>
  /// <returns />
  [DispId(83886629)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExportObjects([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Objects);

  /// <summary>Read-only property that returns the RepresentationsManager object.</summary>
  [DispId(83886630)]
  RepresentationsManager RepresentationsManager { [DispId(83886630), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the BIMComponent object associated with this component definition.</summary>
  [DispId(83886631)]
  BIMComponent BIMComponent { [DispId(83886631), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the objects that have appearance overrides in the active design view. The objects can include faces, features, work surfaces and surface bodies.</summary>
  [DispId(83886632)]
  ObjectsEnumerator AppearanceOverridesObjects { [DispId(83886632), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Clears the appearance overrides on the provided objects. The objects can include faces, features, work surfaces, surface bodies and occurrences.</summary>
  /// <param name="AppearanceOverrideObjects">
  ///     <summary>Optional input ObjectCollection including the faces, features, work surfaces and bodies to clear their appearance overrides. If this argument is not provided, then it will clear all the appearance overrides in active design view.  If an object is provided that does not have an override, it is ignored.</summary>
  /// </param>
  /// <returns />
  [DispId(83886633)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ClearAppearanceOverrides([MarshalAs(UnmanagedType.Struct), In, Optional] object AppearanceOverrideObjects);

  /// <summary>Read-only property that returns the ModelAnnotations collection object.&amp;nbsp;This object provides access to all of the model annotations in the part.</summary>
  [DispId(83886634)]
  ModelAnnotations ModelAnnotations { [DispId(83886634), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the AnnotationPlanes collection object.&amp;nbsp;This object provides access to all of the annotation planes in the part.</summary>
  [DispId(83886636)]
  AnnotationPlanes AnnotationPlanes { [DispId(83886636), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that creates a GeometryIntent object.&amp;nbsp;GeometryIntent objects are used as input when creating annotations in the model.&amp;nbsp;They are used to identify geometry and optionally specific locations on that geometry.</summary>
  /// <param name="Geometry">
  ///     <summary>Input object that specifies the geometry. Valid input objects are Vertex, WorkPoint, SketchPoint, SketchPoint3d, WorkAxis, SketchLine, SketchLine3d, SketchCircle, SketchCircle3d, Edge, or Face objects.</summary>
  /// </param>
  /// <param name="Intent">
  ///     <summary>Optional input that specifies a specific position on the geometry. This can be a value from PointIntentEnum, an entity if the intent is the intersection of two geometries, a Point object that specifies a position on the geometry relative to model space, a double value indicating a position in the parametric space of the input curve, and a Point2d object that specifies a point in the parametric space of a surface.</summary>
  /// </param>
  /// <returns />
  [DispId(83886635)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  GeometryIntent CreateGeometryIntent([MarshalAs(UnmanagedType.IDispatch), In] object Geometry, [MarshalAs(UnmanagedType.Struct), In, Optional] object Intent);

  /// <summary>Gets the PointClouds collection object that encapsulates all of the point clouds defined in this Component Definition.</summary>
  [DispId(83886637)]
  PointClouds PointClouds { [DispId(83886637), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the MeshFeatureSets collection object.</summary>
  [DispId(83886638)]
  MeshFeatureSets MeshFeatureSets { [DispId(83886638), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the ModelToleranceFeatures collection object.&amp;nbsp;This object provides access to all of the model annotations in the part.</summary>
  [DispId(83886639)]
  ModelToleranceFeatures ModelToleranceFeatures { [DispId(83886639), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886640 /*0x05000230*/)]
  ModelDatumReferenceFrames ModelDatumReferenceFrames { [DispId(83886640 /*0x05000230*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the ModelStates object.</summary>
  [DispId(83886641)]
  ModelStates ModelStates { [DispId(83886641), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns whether the document is a model state factory document or not.</summary>
  [DispId(83886643)]
  bool IsModelStateFactory { [DispId(83886643), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns whether the document is a model state member document or not.</summary>
  [DispId(83886644)]
  bool IsModelStateMember { [DispId(83886644), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the model state factory document when IsModelStateMember returns True.</summary>
  [DispId(83886645)]
  _Document FactoryDocument { [DispId(83886645), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886646)]
  ModelDatumFeaturesEnumerator ModelDatumFeatures { [DispId(83886646), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the SheetMetalStyles collection object.</summary>
  [DispId(150995202 /*0x09000102*/)]
  SheetMetalStyles SheetMetalStyles { [DispId(150995202 /*0x09000102*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the UnfoldMethods collection object.</summary>
  [DispId(150995208 /*0x09000108*/)]
  UnfoldMethods UnfoldMethods { [DispId(150995208 /*0x09000108*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the active SheetMetalStyle object.</summary>
  [DispId(150995203 /*0x09000103*/)]
  SheetMetalStyle ActiveSheetMetalStyle { [DispId(150995203 /*0x09000103*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns whether the sheet metal body has been unfolded and a FlatPattern object exists.</summary>
  [DispId(150995206 /*0x09000106*/)]
  bool HasFlatPattern { [DispId(150995206 /*0x09000106*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the FlatPattern object. If the sheet metal part hasn't been unfolded, this property returns Nothing.</summary>
  [DispId(150995204 /*0x09000104*/)]
  FlatPattern FlatPattern { [DispId(150995204 /*0x09000104*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the parameter that controls the thickness of the part.</summary>
  [DispId(150995209 /*0x09000109*/)]
  Parameter Thickness { [DispId(150995209 /*0x09000109*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the parameter that controls the bend radius of the part.</summary>
  [DispId(150995211 /*0x0900010B*/)]
  Parameter BendRadius { [DispId(150995211 /*0x0900010B*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the parameter that controls the bend relief depth of the part.</summary>
  [DispId(150995212 /*0x0900010C*/)]
  Parameter BendReliefDepth { [DispId(150995212 /*0x0900010C*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the parameter that controls the bend relief width of the part.</summary>
  [DispId(150995213 /*0x0900010D*/)]
  Parameter BendReliefWidth { [DispId(150995213 /*0x0900010D*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the parameter that controls the corner relief size of the part.</summary>
  [DispId(150995214 /*0x0900010E*/)]
  Parameter CornerReliefSize { [DispId(150995214 /*0x0900010E*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the parameter that controls the Jacobi radius size of the part.</summary>
  [DispId(150995215 /*0x0900010F*/)]
  Parameter JacobiRadiusSize { [DispId(150995215 /*0x0900010F*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the parameter that controls the minimum remnant of the part.</summary>
  [DispId(150995216 /*0x09000110*/)]
  Parameter MinimumRemnant { [DispId(150995216 /*0x09000110*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the parameter that controls the transition radius of the part.</summary>
  [DispId(150995217)]
  Parameter TransitionRadius { [DispId(150995217), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that generates the flat pattern.</summary>
  /// <returns />
  [DispId(150995205 /*0x09000105*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Unfold();

  /// <summary>Method that generates the flat pattern with the input face as the base face.</summary>
  /// <param name="BaseFace">
  ///     <summary>Input Face object from the folded model to be used as the base face when generating the flat pattern.</summary>
  /// </param>
  /// <returns />
  [DispId(150995207 /*0x09000107*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Unfold2([MarshalAs(UnmanagedType.Interface), In] Face BaseFace);

  [DispId(150995227)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void UnfoldNoMerge([MarshalAs(UnmanagedType.Interface), In] Face BaseFace, [In] bool ReplaceGeometry);

  /// <summary>Read-write property that gets and sets the currently active unfold method for the document.</summary>
  [DispId(150995218)]
  UnfoldMethod UnfoldMethod { [DispId(150995218), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(150995218), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that specifies if the material is defined by the sheet metal style or it is explictly set.</summary>
  [DispId(150995220)]
  bool UseSheetMetalStyleMaterial { [DispId(150995220), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(150995220), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that specifies if the active thickness is defined by the sheet metal style or it is explictly set.</summary>
  [DispId(150995221)]
  bool UseSheetMetalStyleThickness { [DispId(150995221), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(150995221), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that specifies whether to use the unfold method specified by the sheet metal style or not.</summary>
  [DispId(150995222)]
  bool UseSheetMetalStyleUnfoldMethod { [DispId(150995222), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(150995222), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Inventor::PartComponentDefinition::Bends</summary>
  [DispId(150995223)]
  BendsEnumerator Bends { [DispId(150995223), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Inventor::PartComponentDefinition::GapSize</summary>
  [DispId(150995224)]
  Parameter GapSize { [DispId(150995224), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the ASideFaceDefinitions collection object.</summary>
  [DispId(150995228)]
  ASideDefinitions ASideDefinitions { [DispId(150995228), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(150995226)]
  ASideFaceStatusEnum ASideFaceStatus { [DispId(150995226), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(150995225)]
  Face ASideFace { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(150995225), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; [DispId(150995225), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that gets the sheet metal style for a surface body.</summary>
  /// <param name="Body">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(150995229)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SheetMetalStyle GetBodySheetMetalStyle([MarshalAs(UnmanagedType.Interface), In] SurfaceBody Body);

  /// <summary>Method that sets the sheet metal style for a surface body.</summary>
  /// <param name="Body">
  ///     <summary />
  /// </param>
  /// <param name="Value">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(150995230)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetBodySheetMetalStyle([MarshalAs(UnmanagedType.Interface), In] SurfaceBody Body, [MarshalAs(UnmanagedType.Interface), In] SheetMetalStyle Value);

  /// <summary>Method that sets the sheet metal style for a surface body, can ignore computation errors.</summary>
  /// <param name="Body">
  ///     <summary>Input SurfaceBody object that specifies the body to set its sheet metal style.</summary>
  /// </param>
  /// <param name="Value">
  ///     <summary>Input SheetMetalStyle object that specifies the sheet metal style to set to the body.</summary>
  /// </param>
  /// <param name="AcceptErors">
  ///     <summary>Optional  input Boolean value that indicates if accepts errors when set the sheet metal style to the body. If the AcceptErrors argument is set to True, errors are accepted and the process continues.</summary>
  /// </param>
  /// <returns />
  [DispId(150995231)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetBodySheetMetalStyle2([MarshalAs(UnmanagedType.Interface), In] SurfaceBody Body, [MarshalAs(UnmanagedType.Interface), In] SheetMetalStyle Value, [In] bool AcceptErors);
}
