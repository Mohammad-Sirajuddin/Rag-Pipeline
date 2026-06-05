// Decompiled with JetBrains decompiler
// Type: Inventor.PresentationFace
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>PresentationFace Object.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("BF527E81-1757-417B-BAA1-F50ED7F40A8F")]
[ComImport]
public interface PresentationFace
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Read-only property that returns all the PresentationEdge objects contained within the presentation face.</summary>
  [DispId(134232321)]
  PresentationEdgesEnumerator Edges { [DispId(134232321), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the SurfaceEvaluator for this presentation face.</summary>
  [DispId(134232322)]
  SurfaceEvaluator Evaluator { [DispId(134232322), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the underlying geometry of the face.</summary>
  [DispId(134232323)]
  object Geometry { [DispId(134232323), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Read-only property that returns the form of the underlying geometry as a combination of one or more CurveGeometryFormEnum values.</summary>
  [DispId(134232324)]
  int GeometryForm { [DispId(134232324), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that gets whether the parameterization of the geometry obtained from the Geometry property is aligned or opposed to the topological sense of this face.</summary>
  [DispId(134232325)]
  bool IsParamReversed { [DispId(134232325), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns a characteristic somewhere on the interior of the face.</summary>
  [DispId(134232326)]
  Point PointOnFace { [DispId(134232326), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the presentation body that this face is associative with.</summary>
  [DispId(134232327)]
  PresentationBody PresentationBody { [DispId(134232327), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns all the PresentationVertex objects contained within the presentation face.</summary>
  [DispId(134232328)]
  PresentationVerticesEnumerator Vertices { [DispId(134232328), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  PresentationBody Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Obtain the facetted representation for the given chord-height tolerance. If stored facets available for this tolerance, then those are returned.</summary>
  /// <param name="Tolerance">
  ///     <summary>Input Double that specifies the maximum distance that the facet can deviate from the smooth surface. This value is in centimeters. Smaller values can result in a much greater number of facets being returned and will require more processing time to calculate.</summary>
  /// </param>
  /// <param name="VertexCount">
  ///     <summary>Output Long that returns the number of vertices that were generated. This is the number of vertices that will be returned by the VertexCoordinates argument.</summary>
  /// </param>
  /// <param name="FacetCount">
  ///     <summary>Output Long that returns the number of facets that were generated.</summary>
  /// </param>
  /// <param name="VertexCoordinates">
  ///     <summary>Output array of Doubles that contains the coordinate locations of the vertices. The values are defined in x, y, z order within the array and represent coordinates within the model space of the faceted object.</summary>
  /// </param>
  /// <param name="NormalVectors">
  ///     <summary>Output array of Doubles that defines the normal for each vertex in the facet mesh. The values are defined in x, y, z order within the array and represent vector components within the model space of the faceted object.</summary>
  /// </param>
  /// <param name="VertexIndices">
  ///     <summary>Output array of Longs that are used as index values to index into the vertex coordinate list. The first coordinate in the vertex coordinate list is index 1. Using vertex indices allows vertex coordinates to be reused by more than one triangle, thus reducing the overall resources required to define the entire mesh.</summary>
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
  ///     <summary>Output Long that returns the number of vertices that were generated. This is the number of vertices that will be returned by the VertexCoordinates argument.</summary>
  /// </param>
  /// <param name="FacetCount">
  ///     <summary>Output Long that returns the number of facets that were generated.</summary>
  /// </param>
  /// <param name="VertexCoordinates">
  ///     <summary>Output array of Doubles that contains the coordinate locations of the vertices. The values are defined in x, y, z order within the array and represent coordinates within the model space of the faceted object.</summary>
  /// </param>
  /// <param name="NormalVectors">
  ///     <summary>Output array of Doubles that defines the normal for each vertex in the facet mesh. The values are defined in x, y, z order within the array and represent vector components within the model space of the faceted object.</summary>
  /// </param>
  /// <param name="VertexIndices">
  ///     <summary>Output array of Longs that are used as index values to index into the vertex coordinate list. The first coordinate in the vertex coordinate list is index 1. Using vertex indices allows vertex coordinates to be reused by more than one triangle, thus reducing the overall resources required to define the entire mesh.</summary>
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

  /// <summary>Obtain the set of chord-height tolerances for which this object already stores facets.</summary>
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

  /// <summary>Obtain the facetted representation for the given chord-height tolerance. If stored facets available for this tolerance, then those are returned.</summary>
  /// <param name="Tolerance">
  ///     <summary>Input Double that specifies the maximum distance that the facet can deviate from the smooth surface. This value is in centimeters. Smaller values can result in a much greater number of facets being returned and will require more processing time to calculate.</summary>
  /// </param>
  /// <param name="VertexCount">
  ///     <summary>Output Long that returns the number of vertices that were generated. This is the number of vertices that will be returned by the VertexCoordinates argument.</summary>
  /// </param>
  /// <param name="FacetCount">
  ///     <summary>Output Long that returns the number of facets that were generated.</summary>
  /// </param>
  /// <param name="VertexCoordinates">
  ///     <summary>Output array of Doubles that contains the coordinate locations of the vertices. The values are defined in x, y, z order within the array and represent coordinates within the model space of the faceted object.</summary>
  /// </param>
  /// <param name="NormalVectors">
  ///     <summary>Output array of Doubles that defines the normal for each vertex in the facet mesh. The values are defined in x, y, z order within the array and represent vector components within the model space of the faceted object.</summary>
  /// </param>
  /// <param name="VertexIndices">
  ///     <summary>Output array of Longs that are used as index values to index into the vertex coordinate list. The first coordinate in the vertex coordinate list is index 1. Using vertex indices allows vertex coordinates to be reused by more than one triangle, thus reducing the overall resources required to define the entire mesh.</summary>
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

  /// <summary>Method that creates a new set of facets within the specified conditions.</summary>
  /// <param name="ChordalTolerance">
  ///     <summary>Input Double that specifies the maximum distance that the facet can deviate from the smooth surface. This value is in centimeters. Smaller values can result in a much greater number of facets being returned and will require more processing time to calculate.</summary>
  /// </param>
  /// <param name="Options">
  ///                 <summary>Input NameValueMap that specifies additional tolerances that can be used to control the output mesh. The supported options are:
  /// Name: MaxSideLength, Value: Defines the maximum side of any triangle in the mesh. A value of 0, or not supplying this value indicates that no maximum length is specified.
  /// Name: MaxAspectRatio, Value: Defines the maximum length to height ratio that a triangle can have. This helps to avoid long skinny triangles. A value of 0, or not supplying this value indicates that no maximum aspect ratio is specified.
  /// Name: MaxNormalDeviation, Value: Defines the maximum deviation between adjacent vertex normals. This value is the maximum angle allows between normals and is input as radians. A value of 0, or not supplying this value indicates that no normal deviation is specified.
  /// Name: ConversionMode, Value: Specifies the conversion mode (0 or 2).
  /// 0 - Do not convert the display mesh to a Quad-Dominant mesh. This mode instructs the faceter to keep the generated display mesh (i.e., skip the tri-mesh to quad-dominant mesh conversion).
  /// 2 - Convert the triangular display mesh to a triangular mesh suitable for STL output, 3D printing or other similar application requiring a slightly higher quality triangular mesh.</summary>
  ///             </param>
  /// <param name="VertexCount">
  ///     <summary>Output Long that returns the number of vertices that were generated. This is the number of vertices that will be returned by the VertexCoordinates argument.</summary>
  /// </param>
  /// <param name="FacetCount">
  ///     <summary>Output Long that returns the number of facets that were generated.</summary>
  /// </param>
  /// <param name="VertexCoordinates">
  ///     <summary>Output array of Doubles that contains the coordinate locations of the vertices. The values are defined in x, y, z order within the array and represent coordinates within the model space of the faceted object.</summary>
  /// </param>
  /// <param name="NormalVectors">
  ///     <summary>Output array of Doubles that defines the normal for each vertex in the facet mesh. The values are defined in x, y, z order within the array and represent vector components within the model space of the faceted object.</summary>
  /// </param>
  /// <param name="VertexIndices">
  ///     <summary>Output array of Longs that are used as index values to index into the vertex coordinate list. The first coordinate in the vertex coordinate list is index 1. Using vertex indices allows vertex coordinates to be reused by more than one triangle, thus reducing the overall resources required to define the entire mesh.</summary>
  /// </param>
  /// <param name="TextureCoordinates">
  ///     <summary>Optional output array of Doubles that contains the coordinates of the texture map.</summary>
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

  /// <summary>Obtain the facetted representation for the given chord-height tolerance as. Fails if the tolerance supplied is not pre-existing.</summary>
  /// <param name="ToleranceIndex">
  ///     <summary>Input Double that serves as an index as to which set of existing facets you want to retrieve. If the input tolerance does not match an existing set an error will occur. The tolerances for existing facets can be obtained using the GetExistingFacetTolerances method.</summary>
  /// </param>
  /// <param name="VertexCount">
  ///     <summary>Output Long that returns the number of vertices that were generated. This is the number of vertices that will be returned by the VertexCoordinates argument.</summary>
  /// </param>
  /// <param name="FacetCount">
  ///     <summary>Output Long that returns the number of facets that were generated.</summary>
  /// </param>
  /// <param name="VertexCoordinates">
  ///     <summary>Output array of Doubles that contains the coordinate locations of the vertices. The values are defined in x, y, z order within the array and represent coordinates within the model space of the faceted object.</summary>
  /// </param>
  /// <param name="NormalVectors">
  ///     <summary>Output array of Doubles that defines the normal for each vertex in the facet mesh. The values are defined in x, y, z order within the array and represent vector components within the model space of the faceted object.</summary>
  /// </param>
  /// <param name="VertexIndices">
  ///     <summary>Output array of Longs that are used as index values to index into the vertex coordinate list. The first coordinate in the vertex coordinate list is index 1. Using vertex indices allows vertex coordinates to be reused by more than one triangle, thus reducing the overall resources required to define the entire mesh.</summary>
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

  /// <summary>Obtain the stroked or polygonal representation for the given chord-height tolerance. Client to deallocate pointers with CoTaskMemFree.</summary>
  /// <param name="Tolerance">
  ///     <summary>Input Double that specifies the maximum distance that the stroke can deviate from the smooth curve. This value is in centimeters. Smaller values can result in a much greater number of strokes being returned and will require more processing time to calculate.</summary>
  /// </param>
  /// <param name="VertexCount">
  ///     <summary>Output Long that returns the number of vertices that were generated. This is the number of vertices that will be returned by the VertexCoordinates argument.</summary>
  /// </param>
  /// <param name="SegmentCount">
  ///     <summary>Output Long that returns the number of vertices that were generated. This is the number of vertices that will be returned by the VertexCoordinates argument.</summary>
  /// </param>
  /// <param name="VertexCoordinates">
  ///     <summary>Output array of Doubles that contains the coordinate locations of the vertices. The values are defined in x, y, z order within the array and represent coordinates within the model space of the faceted object.</summary>
  /// </param>
  /// <param name="VertexIndices">
  ///     <summary>Output array of Longs that are used as index values to index into the vertex coordinate list. The first coordinate in the vertex coordinate list is index 1.</summary>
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

  /// <summary>Obtain the stroked or polygonal representation for the given chord-height tolerance. Fails if the tolerance supplied is not pre-existing.</summary>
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

  /// <summary>Obtain the set of chord-height tolerances for which this object already stores strokes.</summary>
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

  /// <summary>Method that creates a new set of strokes within the specified conditions.</summary>
  /// <param name="ChordalTolerance">
  ///     <summary>Input Double that specifies the maximum distance that the stroke can deviate from the smooth curve. This value is in centimeters. Smaller values can result in a much greater number of strokes being returned and will require more processing time to calculate.</summary>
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
  ///     <summary>Output array of Doubles that contains the coordinate locations of the vertices. The values are defined in x, y, z order within the array and represent coordinates within the model space of the stroked object.</summary>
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
}
