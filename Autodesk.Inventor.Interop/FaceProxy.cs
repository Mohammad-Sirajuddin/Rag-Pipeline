// Decompiled with JetBrains decompiler
// Type: Inventor.FaceProxy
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
[Guid("46AEA72B-4302-11D4-B7AB-0060B0F159EF")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[DefaultMember("Type")]
[ComImport]
public interface FaceProxy
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  SurfaceBody Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the feature that resulted in the creation of this face. This property is not currently supported for FaceProxy objects and will return Nothing in those cases. It is also not currently supported for Assembly Features and will fail in that case.</summary>
  [DispId(67119421)]
  PartFeature CreatedByFeature { [DispId(67119421), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(67119425)]
  ObjectCollection _CreatedByFeatures { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(67119425), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the EdgeLoops collection referenced by this Face.</summary>
  [DispId(67119409)]
  EdgeLoops EdgeLoops { [DispId(67119409), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the Edges referenced by this Face.</summary>
  [DispId(67119410)]
  Edges Edges { [DispId(67119410), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the vertices for this Face.</summary>
  [DispId(67119411)]
  Vertices Vertices { [DispId(67119411), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the FaceShell object.</summary>
  [DispId(67119412)]
  FaceShell FaceShell { [DispId(67119412), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the associated with this object or feature.</summary>
  [DispId(67119413)]
  SurfaceBody SurfaceBody { [DispId(67119413), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets whether the parameterization of the geometry obtained from the Geometry property is aligned or opposed to the topological sense of this Face.</summary>
  [DispId(67119414)]
  bool IsParamReversed { [DispId(67119414), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns a SurfaceTypeEnum that specifies the surface type for this Face.</summary>
  [DispId(67119415)]
  SurfaceTypeEnum SurfaceType { [DispId(67119415), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(67119416)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.IDispatch)]
  object get_Surface([In] SurfaceTypeEnum Type);

  /// <summary>Property that returns the underlying geometry of the face.</summary>
  [DispId(67119422)]
  object Geometry { [DispId(67119422), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the form of the underlying geometry as a combination of one or more CurveGeometryFormEnum values.</summary>
  [DispId(67119417)]
  int GeometryForm { [DispId(67119417), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the surface evaluator for this face.</summary>
  [DispId(67119418)]
  SurfaceEvaluator Evaluator { [DispId(67119418), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(67119419)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SurfaceBody get_AlternateBody([In] int AlternateForm);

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

  /// <summary>Property that obtains an ID key that can be used to bind back to the live object. This transient key is only valid as long as the document state has not changed. For more information, see the ReferenceKeys overview.</summary>
  [DispId(2130706474)]
  int TransientKey { [DispId(2130706474), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Obtain the facetted representation for the given chord-height tolerance.</summary>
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

  /// <summary>Obtain the facetted representation for the given chord-height tolerance as. Fails if the tolerance supplied is not pre-existing.</summary>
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
  ///     <summary>Output array of Doubles that contains the components of the vertex normals. A normal is returned for each vertex. The normal is the normal of the actual surface at the position of the vertex.</summary>
  /// </param>
  /// <param name="VertexIndices">
  ///     <summary>Output array of Doubles that are used to index into the vertex coordinates array. These indices provide the information that defines how the vertices are connected to create the triangular facets.</summary>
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

  /// <summary>Method that gets the tolerances that were used to calculate the existing sets of display facets. These can be used to determine if any existing facets have been calculated within your desired accuracy. The tolerance value is also used as an index to specify which set of existing facets to retrieve when using the GetExistingFacets method. If you are using this method within Apprentice, you can use the DisplayAffinity property to optimize Apprentice for access to facets. Setting this property to True before you begin to traverse an assembly notifies Apprentice not to load any B-rep entities.</summary>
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

  /// <summary>Obtain the stroked or polygonal representation for the given chord-height tolerance.</summary>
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
  ///     <summary>Output array of Doubles that contains the coordinate locations of the vertices.  The values are defined in x, y, z order within the array and represent coordinates within the model space of the faceted object.</summary>
  /// </param>
  /// <param name="VertexIndices">
  ///     <summary>Output array of Longs that are used as index values to index into the vertex coordinate list.  The first coordinate in the vertex coordinate list is index 1.</summary>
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

  [DispId(67119423)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RenderStyle GetRenderStyle(out StyleSourceTypeEnum StyleSourceType);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(67119424)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetRenderStyle([In] StyleSourceTypeEnum StyleSourceType, [MarshalAs(UnmanagedType.Struct), In, Optional] object RenderStyle);

  /// <summary>Property that returns a characteristic somewhere on the interior of the Face.</summary>
  [DispId(67119426)]
  Point PointOnFace { [DispId(67119426), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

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
  ///     <summary>Output array of Doubles that contains the components of the vertex normals. A normal is returned for each vertex. The normal is the normal of the actual surface at the position of the vertex.</summary>
  /// </param>
  /// <param name="VertexIndices">
  ///     <summary>Output array of Doubles that are used to index into the vertex coordinates array. These indices provide the information that defines how the vertices are connected to create the triangular facets.</summary>
  /// </param>
  /// <param name="TextureCoordinates">
  ///     <summary>Output array of Doubles that contains the coordinates of the texture map.</summary>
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

  /// <summary>Obtain the facetted representation for the given chord-height tolerance. This also include the texture map coordinates.</summary>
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
  ///     <summary>Output array of Doubles that contains the coordinates of the vertices.</summary>
  /// </param>
  /// <param name="NormalVectors">
  ///     <summary>Output array of Doubles that contains the coordinate locations of the vertices.  The values are defined in x, y, z order within the array and represent coordinates within the model space of the faceted object.</summary>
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

  [DispId(67119427)]
  SketchEntity _CreatedFromCurve { [DispId(67119427), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that gets the source face that has been overridden by this face. The method returns Nothing if this face is not an override. An error is returned if this method is called on a face in a part.</summary>
  /// <param name="GetLeafSource">
  ///     <summary>Optional input Boolean that specifies whether to get the 'leaf' source face in the case where there are multiple levels of override. If specified to be False, the method returns the next level override face. If not specified, the argument defaults to True indicating that the leaf source will be returned.</summary>
  /// </param>
  /// <returns />
  [DispId(67119428)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Face GetSourceFace([In] bool GetLeafSource = true);

  /// <summary>Gets the texture maps associated with this face.</summary>
  [DispId(67119429)]
  TextureMaps TextureMaps { [DispId(67119429), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that returns a point on the face that is closest to the input point. A single point is returned even if multiple equidistant points are found. To get the u-v parameters of the returned point on the face, use Face.Evaluator.GetParamAtPoint method.</summary>
  /// <param name="InputPoint">
  ///     <summary>Point object that specifies the point for which the closest point on the face is to be located. If the input point lies on the Face, the coordinates of the input point are returned.</summary>
  /// </param>
  /// <returns />
  [DispId(67119431)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point GetClosestPointTo([MarshalAs(UnmanagedType.Interface), In] Point InputPoint);

  /// <summary>Property that returns a FaceCollection that contains the input face and all tangentially connected faces. The CollectionType of the output FaceCollection is set to kFaceTangentiallyConnected.</summary>
  [DispId(67119432)]
  FaceCollection TangentiallyConnectedFaces { [DispId(67119432), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(67119433)]
  int AssociativeID { [DispId(67119433), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(67119433), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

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

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(2130706480 /*0x7F000030*/)]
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

  /// <summary>Property that specifies if the object was created as the result of a derived part.</summary>
  [DispId(67119434)]
  bool HasReferenceComponent { [DispId(67119434), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the referenced face(s) from the source part. This could be a proxy object in case of a derived assembly. The property returns Nothing if there isn't a referenced entity.</summary>
  [DispId(67119435)]
  object ReferencedEntity { [DispId(67119435), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the ReferenceComponent that resulted in the creation of this feature.</summary>
  [DispId(67119436)]
  ReferenceComponent ReferenceComponent { [DispId(67119436), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a ThreadInfo object for each thread affecting this face.</summary>
  [DispId(67119437)]
  ObjectCollection ThreadInfos { [DispId(67119437), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a unique string identifying this face. This identifier is valid only so long as there are no further modifications to the face.</summary>
  [DispId(67119438)]
  string InternalName { [DispId(67119438), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Method that returns U scale and V scale.</summary>
  /// <param name="UScale">
  ///     <summary>Output Double indicating the texture scale along U direction.</summary>
  /// </param>
  /// <param name="VScale">
  ///     <summary>Output Double indicating the texture scale along V direction.</summary>
  /// </param>
  /// <returns />
  [DispId(67119439)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetTextureScale(out double UScale, out double VScale);

  /// <summary>Gets and sets the current appearance of the face.</summary>
  [DispId(67119440)]
  Asset Appearance { [DispId(67119440), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(67119440), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the source of the appearance for the face.</summary>
  [DispId(67119441)]
  AppearanceSourceTypeEnum AppearanceSourceType { [DispId(67119441), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67119441), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the object in the context of the definition instead of the containing assembly.</summary>
  [DispId(67114033)]
  Face NativeObject { [DispId(67114033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ComponentOccurrence that the native object is being referenced through. The returned occurrence is the containing occurrence.</summary>
  [DispId(67114035)]
  ComponentOccurrence ContainingOccurrence { [DispId(67114035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
