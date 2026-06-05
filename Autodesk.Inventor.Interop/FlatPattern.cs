// Decompiled with JetBrains decompiler
// Type: Inventor.FlatPattern
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The FlatPattern object represents the unfolded model in a sheet metal document.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("A7E07EA5-369D-11D6-8E02-0010B541CAA8")]
[ComImport]
public interface FlatPattern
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
  ComponentDefinitionReferences ImmediateReferencedDefinitions { [DispId(67113269), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(67113284)]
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

  /// <summary>Property that returns the parent SheetMetalComponentDefinition object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  SheetMetalComponentDefinition Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that deletes the FlatPattern.</summary>
  /// <returns />
  [DispId(151002628)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Property that returns the corresponding SurfaceBody.</summary>
  [DispId(151002625)]
  SurfaceBody Body { [DispId(151002625), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the MassProperties object for the flat pattern.</summary>
  [DispId(151002626)]
  MassProperties MassProperties { [DispId(151002626), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns top face of the flat pattern.</summary>
  [DispId(151002629)]
  Face TopFace { [DispId(151002629), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the bottom face of the flat pattern.</summary>
  [DispId(151002630)]
  Face BottomFace { [DispId(151002630), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the base face from the folded model that was used to create the flat pattern.</summary>
  [DispId(151002642)]
  Face BaseFace { [DispId(151002642), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that returns edges of the specified type from the flat pattern body.</summary>
  /// <param name="EdgeType">
  ///     <summary>Input FlatPatternEdgeTypeEnum that specifies the type of edges to return from the flat pattern body.</summary>
  /// </param>
  /// <param name="TopFaceEdges">
  ///     <summary>Optional input Boolean that specifies whether to return the edges from the top face or the bottom face of the unfolded model. If not specified, edges from the top face are returned.</summary>
  /// </param>
  /// <returns />
  [DispId(151002634)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Edges GetEdgesOfType([In] FlatPatternEdgeTypeEnum EdgeType, [In] bool TopFaceEdges = true);

  /// <summary>Method that returns the corresponding BRep entity (face, edge, etc.) in the flat pattern body given a BRep entity in the sheet metal body.</summary>
  /// <param name="SheetMetalEntity">
  ///     <summary>Input BRep entity from the sheet metal body.</summary>
  /// </param>
  /// <returns />
  [DispId(151002636)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.IDispatch)]
  object GetFlatPatternEntity([MarshalAs(UnmanagedType.IDispatch), In] object SheetMetalEntity);

  /// <summary>Returns the corresponding BRep entity (face, edge, etc.) in the sheet metal body given a BRep entity in the flat pattern body. If an entity is not found, the method returns Nothing. If multiple matches are found, an ObjectsEnumerator is returned.</summary>
  /// <param name="FlatPatternEntity">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(151002635)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.IDispatch)]
  object GetSheetMetalEntity([MarshalAs(UnmanagedType.IDispatch), In] object FlatPatternEntity);

  /// <summary>Gets and sets the punch representation to use for the flat pattern.</summary>
  [DispId(151002637)]
  PunchRepresentationTypeEnum PunchRepresentationType { [DispId(151002637), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(151002637), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that puts the FlatPattern in edit mode.</summary>
  /// <returns />
  [DispId(151002638)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Edit();

  /// <summary>Method that causes the FlatPattern editing environment to be closed and the user interface to return to sheet metal editing environment.</summary>
  /// <returns />
  [DispId(151002639)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExitEdit();

  /// <summary>Property that returns the length of the flat pattern.</summary>
  [DispId(151002640)]
  double Length { [DispId(151002640), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the width of the flat pattern.</summary>
  [DispId(151002641)]
  double Width { [DispId(151002641), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the FlatBendResults collection object that contains information about all the bends in the flat pattern.</summary>
  [DispId(151002643)]
  FlatBendResults FlatBendResults { [DispId(151002643), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the FlatPunchResults collection object that contains information about all the punches in the flat pattern.</summary>
  [DispId(151002644)]
  FlatPunchResults FlatPunchResults { [DispId(151002644), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Inventor::ComponentDefinition::GraphicsDataSetsCollection</summary>
  [DispId(151002646)]
  GraphicsDataSetsCollection GraphicsDataSetsCollection { [DispId(151002646), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets which angle is reported in the flat pattern.</summary>
  [DispId(151002648)]
  BendAngleTypeEnum BendAngleReportType { [DispId(151002648), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(151002648), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that deletes a collection of objects that belong to the flat pattern.</summary>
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
  [DispId(151002649)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void DeleteObjects(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection Objects,
    [In] bool RetainConsumedSketches = false,
    [In] bool RetainDepFeatsAndSketches = false,
    [In] bool RetainDepWorkFeats = false);

  /// <summary>Method that fires a ray through the flat pattern and returns the entities intersected by the ray. The objects intersected by the ray are returned in the order in which they are intersected, with the first entities returned being those closest to the clipping plane.</summary>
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
  [DispId(151002650)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void FindUsingRay(
    [MarshalAs(UnmanagedType.Interface), In] Point RayStartPoint,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector RayDirection,
    [In] double Radius,
    [MarshalAs(UnmanagedType.Interface)] out ObjectsEnumerator FoundEntities,
    [MarshalAs(UnmanagedType.Interface)] out ObjectsEnumerator LocationPoints,
    [In] bool FindFirstOnly = false);

  /// <summary>Property that returns the collection object that provides access to the features associated with the flat pattern.</summary>
  [DispId(151002651)]
  FlatPatternFeatures Features { [DispId(151002651), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that returns the current end of part position in the browser in parts and assemblies.</summary>
  /// <param name="After">
  ///     <summary>Output object that returns the object after which the end of part is currently positioned. This could return Nothing if there are no features before the end of part in the browser. Valid return objects in part are features, 2d and 3d sketches, all work features and derived part/assembly components. Valid return objects in assembly are features and 2d sketches.</summary>
  /// </param>
  /// <param name="Before">
  ///     <summary>Output object that returns the object before which the end of part is currently positioned. This could return Nothing if there are no features after the end of part in the browser. Valid return objects in part are features, 2d and 3d sketches, all work features and derived part/assembly components. Valid return objects in assembly are features and 2d sketches.</summary>
  /// </param>
  /// <returns />
  [DispId(151002652)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetEndOfPartPosition([MarshalAs(UnmanagedType.IDispatch)] out object After, [MarshalAs(UnmanagedType.IDispatch)] out object Before);

  /// <summary>Property that returns the set of parameters for the flat pattern.</summary>
  [DispId(151002653)]
  Parameters Parameters { [DispId(151002653), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the PartEvents object associated with the flat pattern. This object will fire events for changes that occur to the flat pattern.</summary>
  [DispId(151002654)]
  PartEvents PartEvents { [DispId(151002654), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that gets whether the flat pattern model is currently rolled back to a previous point in the feature history.</summary>
  [DispId(151002655)]
  bool RolledBackForEdit { [DispId(151002655), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Inventor::PartComponentDefinition::SetEndOfPartToTopOrBottom</summary>
  /// <param name="SetToTop">
  ///     <summary>Input Boolean that specifies whether the end-of-part marker is to be moved to the top or the bottom of the browser. If True, the marker is moved to the top of the browser, just below the Origin folder. If False, it is moved to the bottom of the browser, just below the last item in the browser.</summary>
  /// </param>
  /// <returns />
  [DispId(151002656)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetEndOfPartToTopOrBottom([In] bool SetToTop);

  /// <summary>Inventor::PartComponentDefinition::Sketches</summary>
  [DispId(151002657)]
  PlanarSketches Sketches { [DispId(151002657), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Inventor::PartComponentDefinition::Sketchs3D</summary>
  [DispId(151002658)]
  Sketches3D Sketches3D { [DispId(151002658), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns that collection object that provides access to all of the existing work axis objects in the flat pattern and provides the functionality to create new work axis objects.</summary>
  [DispId(151002662)]
  WorkAxes WorkAxes { [DispId(151002662), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns that collection object that provides access to all of the existing work plane objects in the flat pattern and provides the functionality to create new work plane objects.</summary>
  [DispId(151002661)]
  WorkPlanes WorkPlanes { [DispId(151002661), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns that collection object that provides access to all of the existing work point objects in the flat pattern and provides the functionality to create new work point objects.</summary>
  [DispId(151002663)]
  WorkPoints WorkPoints { [DispId(151002663), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that suppresses the specified features. This is limited to the features created in the flat pattern.</summary>
  /// <param name="Features">
  ///     <summary>Input ObjectCollection of flat pattern features to suppress.</summary>
  /// </param>
  /// <returns />
  [DispId(151002659)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SuppressFeatures([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Features);

  /// <summary>Method that unsuppresses the specified features. This is limited to the features created in the flat pattern.</summary>
  /// <param name="Features">
  ///     <summary>Input ObjectCollection of flat pattern features to unsuppress.</summary>
  /// </param>
  /// <returns />
  [DispId(151002660)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void UnsuppressFeatures([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Features);

  /// <summary>Inventor::PartComponentDefinition::SketchBlockDefinitions</summary>
  [DispId(151002664)]
  SketchBlockDefinitions SketchBlockDefinitions { [DispId(151002664), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the UserCoordinateSystems collection object.</summary>
  [DispId(151002665)]
  UserCoordinateSystems UserCoordinateSystems { [DispId(151002665), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the RepresentationsManager object.</summary>
  [DispId(151002666)]
  RepresentationsManager RepresentationsManager { [DispId(151002666), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the ASideFaceDefinition from the folded model that was used to create the flat pattern.</summary>
  [DispId(151002678)]
  ASideDefinition ASideFace { [DispId(151002678), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the ModelAnnotations collection object.&amp;nbsp;This object provides access to all of the model annotations in the part.</summary>
  [DispId(151002667)]
  ModelAnnotations ModelAnnotations { [DispId(151002667), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that creates a GeometryIntent object.&amp;nbsp;GeometryIntent objects are used as input when creating annotations in the model.&amp;nbsp;They are used to identify geometry and optionally specific locations on that geometry.</summary>
  /// <param name="Geometry">
  ///     <summary>Input object that specifies the geometry. Valid input objects are Vertex, WorkPoint, SketchPoint, SketchPoint3d, WorkAxis, SketchLine, SketchLine3d, SketchCircle, SketchCircle3d, Edge, or Face objects.</summary>
  /// </param>
  /// <param name="Intent">
  ///     <summary>Optional input that specifies a specific position on the geometry. This can be a value from PointIntentEnum, an entity if the intent is the intersection of two geometries, a Point object that specifies a position on the geometry relative to model space, a double value indicating a position in the parametric space of the input curve, and a Point2d object that specifies a point in the parametric space of a surface.</summary>
  /// </param>
  /// <returns />
  [DispId(151002668)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  GeometryIntent CreateGeometryIntent([MarshalAs(UnmanagedType.IDispatch), In] object Geometry, [MarshalAs(UnmanagedType.Struct), In, Optional] object Intent);

  /// <summary>Read-only property that returns the AnnotationPlanes collection object.&amp;nbsp;This object provides access to all of the annotation planes in the part.</summary>
  [DispId(151002669)]
  AnnotationPlanes AnnotationPlanes { [DispId(151002669), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the FlatPatternOrientations collection object.</summary>
  [DispId(151002670)]
  FlatPatternOrientations FlatPatternOrientations { [DispId(151002670), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets whether to ignore the punch tool features representation overrides in flat pattern.</summary>
  [DispId(151002679)]
  bool IgnorePunchToolFeaturesRepresentationOverrides { [DispId(151002679), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(151002679), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(151002671)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  FlatPatternFaceTypeEnum GetFlatPatternFaceType([MarshalAs(UnmanagedType.Interface), In] Face Face);

  [DispId(151002672)]
  bool AreFacesMerged { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(151002672), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(151002673)]
  Faces TopFaces { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(151002673), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(151002674)]
  Faces BottomFaces { [DispId(151002674), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(151002675)]
  FlatPatternPlates Plates { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(151002675), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(151002676)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FlatPatternPlate GetContainingPlateOfFace([MarshalAs(UnmanagedType.Interface), In] Face Face);

  /// <summary>Returns the ModelToleranceFeatures collection object.&amp;nbsp;This object provides access to all of the model annotations in the part.</summary>
  [DispId(151002680)]
  ModelToleranceFeatures ModelToleranceFeatures { [DispId(151002680), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(151002631)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void FlipBaseFace();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(151002632)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetAlignment(
    out AlignmentTypeEnum AlignmentType,
    [MarshalAs(UnmanagedType.IDispatch)] out object AlignedTo,
    out bool AlignmentDirectionReversed);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(151002633)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetAlignment(
    [In] AlignmentTypeEnum AlignmentType,
    [MarshalAs(UnmanagedType.IDispatch), In] object AlignedTo,
    [In] bool AlignmentDirectionReversed = false);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(151002627)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  View GetView([In] bool Create = true);

  [DispId(151002645)]
  ClientGraphicsCollection _ClientGraphicsCollection { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(151002645), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(151002647)]
  bool UseOuterBendAngle { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(151002647), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(151002647), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(151002681)]
  ModelDatumReferenceFrames ModelDatumReferenceFrames { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(151002681), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(151002688)]
  ModelDatumFeaturesEnumerator ModelDatumFeatures { [DispId(151002688), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
