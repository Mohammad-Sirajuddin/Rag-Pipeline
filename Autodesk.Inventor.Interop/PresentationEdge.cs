// Decompiled with JetBrains decompiler
// Type: Inventor.PresentationEdge
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>PresentationEdge Object.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("59EE8744-CA2F-4E38-B19A-D99EAACE0219")]
[ComImport]
public interface PresentationEdge
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Read-only property that returns the CurveEvaluator for this presentation edge.</summary>
  [DispId(134232833)]
  CurveEvaluator Evaluator { [DispId(134232833), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the PresentationFace objects that are adjacent to this edge.</summary>
  [DispId(134232834)]
  PresentationFacesEnumerator Faces { [DispId(134232834), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the underlying geometry of the edge (e.g. Arc2D, Circle, Cone etc.).</summary>
  [DispId(134232835)]
  object Geometry { [DispId(134232835), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Read-only property that returns the form of the underlying geometry as a combination of one or more CurveGeometryFormEnum values.</summary>
  [DispId(134232836)]
  int GeometryForm { [DispId(134232836), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the curve type of the curve that will be returned from the Geometry property.</summary>
  [DispId(134232837)]
  CurveTypeEnum GeometryType { [DispId(134232837), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that gets whether the parameterization of the geometry obtained from the Geometry property is aligned or opposed to the topological sense of this edge.</summary>
  [DispId(134232838)]
  bool IsParamReversed { [DispId(134232838), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns a characteristic somewhere in the middle of the edge.</summary>
  [DispId(134232839)]
  Point PointOnEdge { [DispId(134232839), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the PresentationVertex object referenced at the start of this presentation edge.</summary>
  [DispId(134232840)]
  PresentationVertex StartVertex { [DispId(134232840), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the PresentationVertex object referenced at the end of this presentation edge.</summary>
  [DispId(134232841)]
  PresentationVertex StopVertex { [DispId(134232841), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  PresentationBody Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Obtain the stroked or polygonal representation for the given chord-height tolerance. Client to deallocate pointers with CoTaskMemFree.</summary>
  /// <param name="Tolerance">
  ///     <summary>Input Double that defines the accuracy of the strokes. This is a "chord height" tolerance. This is the maximum distance the stroke can be from the actual curve.</summary>
  /// </param>
  /// <param name="VertexCount">
  ///     <summary>Output Long that returns the number of vertices that were generated for the strokes. This is the number of vertices that will be returned by the VertexCoordinates argument.</summary>
  /// </param>
  /// <param name="SegmentCount">
  ///     <summary>Output Long that returns the number of line segments represented by the strokes.</summary>
  /// </param>
  /// <param name="VertexCoordinates">
  ///     <summary>Output array of Doubles that contains the coordinates of the vertices.</summary>
  /// </param>
  /// <param name="VertexIndices">
  ///     <summary>Output array of Longs that are used to index into the vertex coordinates array. These indices provide the information that defines how the vertices are connected to create the strokes.</summary>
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
  ///     <summary>Output Long that returns the number of vertices that were generated for the strokes. This is the number of vertices will be returned by the VertexCoordinates argument.</summary>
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
  /// Name: MaxSideLength, Value: Defines the maximum side of any stroke in the polyline. A value of 0, or not supplying this value indicates that no maximum length is specified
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
