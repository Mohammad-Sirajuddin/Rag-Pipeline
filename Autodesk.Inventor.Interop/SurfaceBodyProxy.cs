// Decompiled with JetBrains decompiler
// Type: Inventor.SurfaceBodyProxy
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>This is an assembly-context proxy object derived from its native definition-context object.</summary>
[DefaultMember("Type")]
[Guid("46AEA729-4302-11D4-B7AB-0060B0F159EF")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface SurfaceBodyProxy
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the collection object.</summary>
  [DispId(67118897)]
  FaceShells FaceShells { [DispId(67118897), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a collection object generated as a result of the feature.</summary>
  [DispId(67118898)]
  Faces Faces { [DispId(67118898), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the referenced by this SurfaceBody.</summary>
  [DispId(67118899)]
  Edges Edges { [DispId(67118899), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that retrieves all vertices on the body.</summary>
  [DispId(67118915)]
  Vertices Vertices { [DispId(67118915), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property returning the Wires collection object associated with this SurfaceBody.</summary>
  [DispId(67118919)]
  Wires Wires { [DispId(67118919), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the primary that resides in this file.</summary>
  [DispId(67118900)]
  ComponentDefinition ComponentDefinition { [DispId(67118900), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a Box object which contains the opposing points of a rectangular box that is guaranteed to enclose this object.</summary>
  [DispId(67118901)]
  Box RangeBox { [DispId(67118901), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets a tight fitting bounding box for this body.</summary>
  [DispId(67118930)]
  Box PreciseRangeBox { [DispId(67118930), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Determine if this SurfaceBody is solid.</summary>
  [DispId(67118902)]
  bool IsSolid { [DispId(67118902), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(67118903)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double get_Volume([In] double PrecisionPercent);

  /// <summary>Gets the form of the underlying geometry as a combination of one or more CurveGeometryFormEnum values.</summary>
  [DispId(67118904)]
  int GeometryForm { [DispId(67118904), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(67118905)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SurfaceBody get_AlternateBody([In] int AlternateForm);

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns an that contains all of the concave edges of the surface body. The CollectionType of the output EdgeCollection is set to kAllConcave.</summary>
  [DispId(67118909)]
  EdgeCollection ConcaveEdges { [DispId(67118909), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns an that contains all of the convex edges of the surface body. The CollectionType of the output EdgeCollection is set to kAllConvex.</summary>
  [DispId(67118910)]
  EdgeCollection ConvexEdges { [DispId(67118910), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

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

  /// <summary>Obtain the facetted representation for the given chord-height tolerance. If stored facets available for this tolerance, then those are returned.</summary>
  /// <param name="Tolerance">
  ///                 <summary>Input Double that specifies the maximum distance that the facet can deviate from the smooth surface. This value is in centimeters. Smaller values can result in a much greater number of facets being returned and will require more processing time to calculate.
  /// The picture below illustrates how the chordal tolerance is used when creating a stroked version of a curve. The chordal tolerance defines the maximum distance a line can be from the actual curve. When calculating facets the same concept applies but it defines the maximum distance between a triangle facet and the smooth surface.
  /// 
  /// The pictures below illustrate the difference obtained when calculating facets for a model using different chordal tolerances. The overall size of this model is approx. 6x6x4 cm’s. The picture on the left used a chordal tolerance of 0.1 cm and the one on the right used a tolerance of 0.01 cm.</summary>
  ///             </param>
  /// <param name="VertexCount">
  ///     <summary>Output Long that returns the number of vertices that were generated. This is the number of vertices that will be returned by the VertexCoordinates argument.</summary>
  /// </param>
  /// <param name="FacetCount">
  ///     <summary>Output Long that returns the number of facets that were generated.</summary>
  /// </param>
  /// <param name="VertexCoordinates">
  ///     <summary>Output array of Doubles that contains the coordinate locations of the vertices.  The values are defined in x, y, z order within the array and represent coordinates within the model space of the faceted object.</summary>
  /// </param>
  /// <param name="NormalVectors">
  ///     <summary>Output array of Doubles that defines the normal for each vertex in the facet mesh.  The values are defined in x, y, z order within the array and represent vector components within the model space of the faceted object.</summary>
  /// </param>
  /// <param name="VertexIndices">
  ///     <summary>Output array of Longs that are used as index values to index into the vertex coordinate list.  The first coordinate in the vertex coordinate list is index 1.  Using vertex indices allows vertex coordinates to be reused by more than one triangle, thus reducing the overall resources required to define the entire mesh.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706464 /*0x7F000020*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CalculateFacets(
    [In] double Tolerance,
    out int VertexCount,
    out int FacetCount,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] VertexCoordinates,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] NormalVectors,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4)] out int[] VertexIndices);

  /// <summary>Obtain the faceted representation for the given chord-height tolerance as. Fails if the tolerance supplied is not pre-existing/</summary>
  /// <param name="ToleranceIndex">
  ///     <summary>Input Double that serves as an index as to which set of existing facets you want to retrieve. If the input tolerance does not match an existing set an error will occur. The tolerances for existing facets can be obtained using the GetExistingFacetTolerances method.</summary>
  /// </param>
  /// <param name="VertexCount">
  ///     <summary>Output Long that returns the number of vertices that were generated for the facets. This is the number of vertices that will be returned by the VertexCoordinates argument.</summary>
  /// </param>
  /// <param name="FacetCount">
  ///     <summary>Output Long that returns the number of facets that were generated.</summary>
  /// </param>
  /// <param name="VertexCoordinates">
  ///     <summary>Output array of Doubles that contains the coordinates of the vertices.</summary>
  /// </param>
  /// <param name="NormalVectors">
  ///     <summary>Output array of Singles that contains the components of the vertex normals. A normal is returned for each vertex. The normal is the normal of the actual surface at the position of the vertex.</summary>
  /// </param>
  /// <param name="VertexIndices">
  ///     <summary>Output array of Longs that are used to index into the vertex coordinates array. These indices provide the information that defines how the vertices are connected to create the triangular facets.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706465)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetExistingFacets(
    [In] double ToleranceIndex,
    out int VertexCount,
    out int FacetCount,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] VertexCoordinates,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] NormalVectors,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4)] out int[] VertexIndices);

  /// <summary>Method that gets the tolerances that were used to calculate the existing sets of display facets. These can be used to determine if any existing facets have been calculated within your desired accuracy. The tolerance value is also used as an index to specify which set of existing facets to retrieve when using the GetExistingFacets method.</summary>
  /// <param name="ToleranceCount">
  ///     <summary>Output Long that specifies the number of existing facet sets.</summary>
  /// </param>
  /// <param name="ExistingTolerances">
  ///     <summary>Output array of Doubles that contains the tolerances that were used to compute the existing sets of display facets.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706466)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetExistingFacetTolerances(out int ToleranceCount, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] ExistingTolerances);

  /// <summary>Obtain the stroked or polygonal representation for the given chord-height tolerance. Client to deallocate pointers with CoTaskMemFree.</summary>
  /// <param name="Tolerance">
  ///                 <summary>Input Double that specifies the maximum distance that the stroke can deviate from the smooth curve. This value is in centimeters. Smaller values can result in a much greater number of strokes being returned and will require more processing time to calculate.
  /// The picture below illustrates how the chordal tolerance is used when creating a stroked version of a curve. The chordal tolerance defines the maximum distance a line can be from the actual curve.</summary>
  ///             </param>
  /// <param name="VertexCount">
  ///     <summary>Output Long that returns the number of vertices that were generated. This is the number of vertices that will be returned by the VertexCoordinates argument.</summary>
  /// </param>
  /// <param name="SegmentCount">
  ///     <summary>Output Long that returns the number of segments that were generated.</summary>
  /// </param>
  /// <param name="VertexCoordinates">
  ///     <summary>Output array of Doubles that contains the coordinates of the vertices.</summary>
  /// </param>
  /// <param name="VertexIndices">
  ///     <summary>Output array of Longs that are used to index into the vertex coordinates array. These indices provide the information that defines how the vertices are connected to create the connected set of strokes.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706467)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CalculateStrokes(
    [In] double Tolerance,
    out int VertexCount,
    out int SegmentCount,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] VertexCoordinates,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4)] out int[] VertexIndices);

  /// <summary>Method that returns the specified set of strokes from the SurfaceBody, Face or Edge the method was called from. Existing strokes are stored to single-precision floating point accuracy. This is typically adequate accuracy for display purposes. If a more accurate result is required you can use the CalculateStrokes method, which will calculate new strokes to a given tolerance at double-precision accuracy. If you are using this method within Apprentice, you can use the DisplayAffinity property to optimize Apprentice for access to strokes. Setting this property to True before you begin to traverse an assembly notifies Apprentice not to load any B-rep entities.</summary>
  /// <param name="ToleranceIndex">
  ///     <summary>Input Double that serves as an index into which set of existing strokes you want to retrieve. If the input tolerance does not match an existing set an error will occur. The tolerances for existing strokes can be obtained using the GetExistingStrokeTolerances method.</summary>
  /// </param>
  /// <param name="VertexCount">
  ///     <summary>Output Long that returns the number of vertices that were generated for the facets. This is the number of vertices that will be returned by the VertexCoordinates argument.</summary>
  /// </param>
  /// <param name="VertexCoordinates">
  ///     <summary>Output array of Doubles that contains the coordinates of the vertices.</summary>
  /// </param>
  /// <param name="PolylineCount">
  ///     <summary>Output Long that specifies the number of polylines that are represented by the strokes.</summary>
  /// </param>
  /// <param name="PolylineLengths">
  ///     <summary>Output array of Longs that specifies the number of vertices that are used for each polyline.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706469)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetExistingStrokes(
    [In] double ToleranceIndex,
    out int VertexCount,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] VertexCoordinates,
    out int PolylineCount,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4)] out int[] PolylineLengths);

  /// <summary>Method that gets the tolerances that were used to calculate the existing sets of display strokes. These can be used to determine if any existing strokes have been calculated within your desired accuracy. The tolerance value is also used as an index to specify which set of existing strokes to retrieve when using the GetExistingStrokes method. If you are using this method within Apprentice, you can use the DisplayAffinity property to optimize Apprentice for access to strokes. Setting this property to True before you begin to traverse an assembly notifies Apprentice not to load any B-rep entities.</summary>
  /// <param name="ToleranceCount">
  ///     <summary>Output Long that specifies the number of existing stroke sets.</summary>
  /// </param>
  /// <param name="ExistingTolerances">
  ///     <summary>Output array of Doubles that contains the tolerances that were used to compute the existing sets of display strokes.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706468)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetExistingStrokeTolerances(out int ToleranceCount, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] ExistingTolerances);

  /// <summary>Gets and sets the visibility of the body.</summary>
  [DispId(67118911)]
  bool Visible { [DispId(67118911), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67118911), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Finds the object of specified type within the proximity of the given point. By default an internal tolerance is used to gauge the proximity.</summary>
  /// <param name="ObjectType">
  ///     <summary>Input ObjectType of object to find.</summary>
  /// </param>
  /// <param name="PointOnObject">
  ///     <summary>Input .</summary>
  /// </param>
  /// <param name="ProximityTolerance">
  ///     <summary>Optional input Variant that specifies the tolerance to use to test proximity. If this value is not specified, the internal tolerance is used.</summary>
  /// </param>
  /// <returns />
  [DispId(67118912)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.IDispatch)]
  object LocateUsingPoint(
    [In] ObjectTypeEnum ObjectType,
    [MarshalAs(UnmanagedType.Interface), In] Point PointOnObject,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ProximityTolerance);

  /// <summary>Please note: As of Autodesk Inventor 5.3 Service Pack 2, the FindUsingRay method below has superseded LocateUsingRay. Please update your applications accordingly. Method that fires a ray through the part or assembly and returns the entities intersected by the ray. The objects intersected by the ray are returned in the order in which they are intersected, with the first entities returned being those closest to the clipping plane. There is also a precedence in the type of entities returned. The entities returned can be Vertex, Edge, or Face objects. The precedence is in that order. If the ray intersects a vertex, then that vertex is returned and none of the edges or faces that connect to that vertex are returned. If the ray intersects an edge, then that edge is returned and none of the faces that connect to the edge are returned. If the ray intersects a face, then that face is returned. If desired, you can use the functionality provided by the B-Rep portion of the API to obtain the various associated objects from the entity returned. For example if you need a face but an edge is returned, you can use the Faces property of the Edge object to get the associated faces. The start point defines the physical starting point from which to determine intersections. Any intersections behind the start point are ignored. However, the ray is infinite from the start point, so all intersections in the direction of the ray will be returned.</summary>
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
  [DispId(67118913)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void FindUsingRay(
    [MarshalAs(UnmanagedType.Interface), In] Point RayStartPoint,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector RayDirection,
    [In] double Radius,
    [MarshalAs(UnmanagedType.Interface)] out ObjectsEnumerator FoundEntities,
    [MarshalAs(UnmanagedType.Interface)] out ObjectsEnumerator LocationPoints,
    [In] bool FindFirstOnly = false);

  [DispId(67118914)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  ContainmentEnum get_IsPointInside([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Point, [In] bool UseBox = true);

  /// <summary>Returns the DataIO object.</summary>
  [DispId(67118916)]
  DataIO DataIO { [DispId(67118916), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Bind the transient key of a subentity on this body to a live object.</summary>
  /// <param name="TransientKey">
  ///     <summary>Transient key to bind.</summary>
  /// </param>
  /// <returns />
  [DispId(67118917)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.IDispatch)]
  object BindTransientKeyToObject([In] int TransientKey);

  /// <summary>Obtain the facetted representation for the given chord-height tolerance. If stored facets available for this tolerance, then those are returned.</summary>
  /// <param name="Tolerance">
  ///                 <summary>Input Double that specifies the maximum distance that the facet can deviate from the smooth surface. This value is in centimeters. Smaller values can result in a much greater number of facets being returned and will require more processing time to calculate.
  /// The picture below illustrates how the chordal tolerance is used when creating a stroked version of a curve. The chordal tolerance defines the maximum distance a line can be from the actual curve. When calculating facets the same concept applies but it defines the maximum distance between a triangle facet and the smooth surface.
  /// 
  /// The pictures below illustrate the difference obtained when calculating facets for a model using different chordal tolerances. The overall size of this model is approx. 6x6x4 cm’s. The picture on the left used a chordal tolerance of 0.1 cm and the one on the right used a tolerance of 0.01 cm.</summary>
  ///             </param>
  /// <param name="VertexCount">
  ///     <summary>Output Long that returns the number of vertices that were generated. This is the number of vertices that will be returned by the VertexCoordinates argument.</summary>
  /// </param>
  /// <param name="FacetCount">
  ///     <summary>Output Long that returns the number of facets that were generated.</summary>
  /// </param>
  /// <param name="VertexCoordinates">
  ///     <summary>Output array of Doubles that contains the coordinate locations of the vertices.  The values are defined in x, y, z order within the array and represent coordinates within the model space of the faceted object.</summary>
  /// </param>
  /// <param name="NormalVectors">
  ///     <summary>Output array of Doubles that defines the normal for each vertex in the facet mesh.  The values are defined in x, y, z order within the array and represent vector components within the model space of the faceted object.</summary>
  /// </param>
  /// <param name="VertexIndices">
  ///     <summary>Output array of Longs that are used as index values to index into the vertex coordinate list.  The first coordinate in the vertex coordinate list is index 1.  Using vertex indices allows vertex coordinates to be reused by more than one triangle, thus reducing the overall resources required to define the entire mesh.</summary>
  /// </param>
  /// <param name="TextureCoordinates">
  ///     <summary>Output array of Doubles that contains the coordinates of the texture map.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706475)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CalculateFacetsAndTextureMap(
    [In] double Tolerance,
    out int VertexCount,
    out int FacetCount,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] VertexCoordinates,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] NormalVectors,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4)] out int[] VertexIndices,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] TextureCoordinates);

  /// <summary>Method that returns the specified set of existing display facets. Existing display facets are stored to single-precision floating point accuracy. This is typically adequate accuracy for display purposes. If a more accurate result is required you can use the CalculateFacets method which will calculate new facets to a given tolerance at double-precision accuracy.</summary>
  /// <param name="ToleranceIndex">
  ///     <summary>Input Double that serves as an index as to which set of existing facets you want to retrieve. If the input tolerance does not match an existing set an error will occur. The tolerances for existing facets can be obtained using the GetExistingFacetTolerances method.</summary>
  /// </param>
  /// <param name="VertexCount">
  ///     <summary>Output Long that returns the number of vertices that were generated for the facets. This is the number of vertices that will be returned by the VertexCoordinates argument.</summary>
  /// </param>
  /// <param name="FacetCount">
  ///     <summary>Output Long that returns the number of facets that were generated.</summary>
  /// </param>
  /// <param name="VertexCoordinates">
  ///     <summary>Output array of Doubles that contains the coordinates of the vertices.</summary>
  /// </param>
  /// <param name="NormalVectors">
  ///     <summary>Output array of Singles that contains the components of the vertex normals. A normal is returned for each vertex. The normal is the normal of the actual surface at the position of the vertex.</summary>
  /// </param>
  /// <param name="VertexIndices">
  ///     <summary>Output array of Longs that are used to index into the vertex coordinates array. These indices provide the information that defines how the vertices are connected to create the triangular facets.</summary>
  /// </param>
  /// <param name="TextureCoordinates">
  ///     <summary>Output array of Doubles that contains the coordinates of the texture.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706476)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetExistingFacetsAndTextureMap(
    [In] double ToleranceIndex,
    out int VertexCount,
    out int FacetCount,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] VertexCoordinates,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] NormalVectors,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4)] out int[] VertexIndices,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] TextureCoordinates);

  /// <summary>Method that creates a new set of facets within the specified conditions.</summary>
  /// <param name="ChordalTolerance">
  ///     <summary>Input Double that specifies the maximum distance that the facet can deviate from the smooth surface.  This value is in centimeters.  Smaller values can result in a much greater number of facets being returned and will require more processing time to calculate.</summary>
  /// </param>
  /// <param name="Options">
  ///                 <summary>Input NameValueMap that specifies additional tolerances that can be used to control the output mesh. The supported options are:
  /// Name: MaxSideLength, Value: Defines the maximum side of any triangle in the mesh. A value of 0, or not supplying this value indicates that no maximum length is specified.
  /// Name: MaxAspectRatio, Value: Defines the maximum length to height ratio that a triangle can have. This helps to avoid long skinny triangles. A value of 0, or not supplying this value indicates that no maximum aspect ratio is specified.
  /// Name: MaxNormalDeviation, Value: Defines the maximum deviation between adjacent vertex normals. This value is the maximum angle allows between normals and is input as radians. A value of 0, or not supplying this value indicates that no normal deviation is specified.
  /// Name: ConversionMode, Value: Specifies the conversion mode (0 or 2). 0 - Do not convert the display mesh to a Quad-Dominant mesh. This mode instructs the faceter to keep the generated display mesh (i.e., skip the tri-mesh to quad-dominant mesh conversion).
  /// 2 - Convert the triangular display mesh to a triangular mesh suitable for STL output, 3D printing or other similar application requiring a slightly higher quality triangular mesh.</summary>
  ///             </param>
  /// <param name="VertexCount">
  ///     <summary>Output Long that specifies the number of vertices in the facet mesh.</summary>
  /// </param>
  /// <param name="FacetCount">
  ///     <summary>Output Long that specifies the number facets in the mesh.</summary>
  /// </param>
  /// <param name="VertexCoordinates">
  ///     <summary>Output array of Doubles that contains the coordinate locations of the vertices.  The values are defined in x, y, z order within the array and represent coordinates within the model space of the faceted object.</summary>
  /// </param>
  /// <param name="NormalVectors">
  ///     <summary>Output array of Doubles that defines the normal for each vertex in the facet mesh.  The values are defined in x, y, z order within the array and represent vector components within the model space of the faceted object.</summary>
  /// </param>
  /// <param name="VertexIndices">
  ///     <summary>Output array of Longs that are used as index values to index into the vertex coordinate list.  The first coordinate in the vertex coordinate list is index 1.  Using vertex indices allows vertex coordinates to be reused by more than one triangle, thus reducing the overall resources required to define the entire mesh.</summary>
  /// </param>
  /// <param name="TextureCoordinates">
  ///     <summary>Optional output array of Doubles that defines the texture coordinates that Inventor uses to map the render style texture to the face.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706479)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CalculateFacetsWithOptions(
    [In] double ChordalTolerance,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Options,
    out int VertexCount,
    out int FacetCount,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] VertexCoordinates,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] NormalVectors,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4)] out int[] VertexIndices,
    [MarshalAs(UnmanagedType.Struct), Optional] out object TextureCoordinates);

  [DispId(2130706480 /*0x7F000030*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetExistingFacetsAndTextureMap2(
    [In] double ChordalTolerance,
    out int VertexCount,
    out int FacetCount,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] VertexCoordinates,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] NormalVectors,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4)] out int[] VertexIndices,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] TextureCoordinates,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4)] out int[] IndexCountPerFace);

  /// <summary>Method that creates a new set of strokes within the specified conditions.</summary>
  /// <param name="ChordalTolerance">
  ///     <summary>Input Double that specifies the maximum distance that the stroke can deviate from the smooth curve.  This value is in centimeters.  Smaller values can result in a much greater number of strokes being returned and will require more processing time to calculate.</summary>
  /// </param>
  /// <param name="Options">
  ///                 <summary>Input NameValueMap that specifies additional tolerances that can be used to control the output strokes. The supported options are:
  /// Name: MaxSideLength, Value: Defines the maximum side of any stroke in the polyline. A value of 0, or not supplying this value indicates that no maximum length is specified.
  /// Name: MaxNormalDeviation, Value: Defines the maximum deviation between adjacent vertex normals. This value is the maximum angle allowed between normals and is input as radians. A value of 0, or not supplying this value indicates that no normal deviation is supplied.</summary>
  ///             </param>
  /// <param name="VertexCount">
  ///     <summary>Output Long that specifies the number of vertices used to define all of the output strokes.</summary>
  /// </param>
  /// <param name="VertexCoordinates">
  ///     <summary>Output array of Doubles that contains the coordinate locations of the vertices.  The values are defined in x, y, z order within the array and represent coordinates within the model space of the stroked object.</summary>
  /// </param>
  /// <param name="PolylineCount">
  ///     <summary>Output Long that specifies the number of polylines that the strokes represent.</summary>
  /// </param>
  /// <param name="PolylineLengths">
  ///     <summary>Output array of Longs that specifies the number of vertices that are used to define each polyline.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706481)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CalculateStrokesWithOptions(
    [In] double ChordalTolerance,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Options,
    out int VertexCount,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] VertexCoordinates,
    out int PolylineCount,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4)] out int[] PolylineLengths);

  /// <summary>Method that deletes this SurfaceBody object.</summary>
  /// <returns />
  [DispId(67118918)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Property that specified if this SurfaceBody is transient or not.</summary>
  [DispId(67118920)]
  bool IsTransient { [DispId(67118920), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that returns whether an entity passes the quality check at the specified level.</summary>
  /// <param name="EntityToCheck">
  ///     <summary>Method checks whole body if not specified. Valid inputs: FaceShell, Wire, Face, Edge and Vertex.</summary>
  /// </param>
  /// <param name="CheckLevel">
  ///                 <summary>Value Checks Performed
  /// 1-Fast error checks.
  /// 2-As above plus slower error checks.
  /// 3-(default) As above plus D-cubed curve and surface checks.
  /// 4-As above plus fast warning checks.
  /// 5-As above plus slower warning checks.
  /// 6-As above plus slow edge convexity change point checks.
  /// 7-As above plus face/face intersection checks.</summary>
  ///             </param>
  /// <param name="ProblemEntities">
  ///     <summary>Output ObjectsEnumerator containing the entities that did not pass the check.</summary>
  /// </param>
  /// <returns />
  [DispId(67118921)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsEntityValid([MarshalAs(UnmanagedType.Struct), In, Optional] object EntityToCheck, [In] int CheckLevel = 3, [MarshalAs(UnmanagedType.Struct), In, Out, Optional] ref object ProblemEntities);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(67118922)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RenderStyle GetRenderStyle(out StyleSourceTypeEnum StyleSourceType);

  [DispId(67118923)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetRenderStyle([In] StyleSourceTypeEnum StyleSourceType, [MarshalAs(UnmanagedType.Struct), In, Optional] object RenderStyle, [In] bool StripOverrides = false);

  /// <summary>Property that returns the feature that resulted in the creation of this body. This property returns Nothing for transient bodies.</summary>
  [DispId(67118924)]
  PartFeature CreatedByFeature { [DispId(67118924), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the features that affected this body. The returned enumerator includes the feature that created this body. This property returns Nothing for transient bodies</summary>
  [DispId(4194932)]
  PartFeaturesEnumerator AffectedByFeatures { [DispId(4194932), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the name of the body.</summary>
  [DispId(4194933)]
  string Name { [DispId(4194933), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(4194933), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Read-write property that gets and sets whether the object is exported. Objects must be marked for export in order for them to be derived.</summary>
  [DispId(4194934)]
  bool Exported { [DispId(4194934), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(4194934), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(4194935)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  NameValueMap GetASMAttributes([MarshalAs(UnmanagedType.Struct), In, Optional] object Entity);

  /// <summary>Gets and sets the current appearance of the body.</summary>
  [DispId(67118925)]
  Asset Appearance { [DispId(67118925), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67118925), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the source of the appearance for the body.</summary>
  [DispId(67118926)]
  AppearanceSourceTypeEnum AppearanceSourceType { [DispId(67118926), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67118926), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that clears all the appearance overrides that have been applied to faces or features in the body. When the SurfaceBody has its IsSolid return True, this method sets the AppearanceSourceType to kBodyAppearance for all the features and kFeatureAppearance for all the faces in the body. When the SurfaceBody has its IsSolid return False, this method sets the AppearanceSourceType to kBodyAppearance for all the features directly owned by the work surface and kFeatureAppearance for all the faces in the body.</summary>
  /// <returns />
  [DispId(67118927)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ClearAppearanceOverrides();

  /// <summary>Gets the texture mapping type and alignment.</summary>
  /// <param name="TextureMappingType">
  ///     <summary>Output texture mapping type applied to the object.</summary>
  /// </param>
  /// <param name="TextureMappingAlignment">
  ///     <summary>Output unit vector that indicates the texture mapping alignment. This value will be invalid if the TextureMappingType is not kCylindricalMappingType or kSphericalMappingType.</summary>
  /// </param>
  /// <returns />
  [DispId(67118928)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetAppearanceTextureMappingData(
    out TextureMappingTypeEnum TextureMappingType,
    [MarshalAs(UnmanagedType.Struct), Optional] out object TextureMappingAlignment);

  /// <summary>Method that sets the texture mapping type and alignment. Setting this value is only valid when the appearance assigned to the body has a texture defined.</summary>
  /// <param name="TextureMappingType">
  ///     <summary>Input texture mapping type applies to the object.</summary>
  /// </param>
  /// <param name="TextureMappingAlignment">
  ///     <summary>Optional input unit vector that indicates the texture mapping alignment. This argument will be ignored if the TextureMappingType is not kCylindricalMappingType or kSphericalMappingType.</summary>
  /// </param>
  /// <returns />
  [DispId(67118929)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetAppearanceTextureMappingData(
    [In] TextureMappingTypeEnum TextureMappingType,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TextureMappingAlignment);

  /// <summary>Method that gets the appearance colors for the faces. The returned ObjectCollection contains the Color objects with the same sequence as the corresponding Face objects in the input Faces argument.</summary>
  /// <param name="Faces">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(67118906)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectCollection GetFaceColors([MarshalAs(UnmanagedType.Struct), In, Optional] object Faces);

  /// <summary>Retrieves the oriented minimum range box for this object.</summary>
  [DispId(67118907)]
  OrientedBox OrientedMinimumRangeBox { [DispId(67118907), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns mass properties for this body.</summary>
  [DispId(67118908)]
  SurfaceBodyMassProperties MassProperties { [DispId(67118908), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the object in the context of the definition instead of the containing assembly.</summary>
  [DispId(67114033)]
  SurfaceBody NativeObject { [DispId(67114033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ComponentOccurrence that the native object is being referenced through. The returned occurrence is the containing occurrence.</summary>
  [DispId(67114035)]
  ComponentOccurrence ContainingOccurrence { [DispId(67114035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
