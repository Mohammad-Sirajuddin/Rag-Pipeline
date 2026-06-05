// Decompiled with JetBrains decompiler
// Type: Inventor.EdgeProxy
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
[Guid("46AEA72F-4302-11D4-B7AB-0060B0F159EF")]
[DefaultMember("Type")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface EdgeProxy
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

  /// <summary>Get the Wire containing this Edge. Returns Nothing if this Edge does not belong to a Wire.</summary>
  [DispId(67120191)]
  Wire Wire { [DispId(67120191), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the Vertex referenced at the start of this Edge.</summary>
  [DispId(67120177)]
  Vertex StartVertex { [DispId(67120177), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the Vertex referenced at the end of this Edge.</summary>
  [DispId(67120178)]
  Vertex StopVertex { [DispId(67120178), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the that reference this Edge.</summary>
  [DispId(67120179)]
  EdgeUses EdgeUses { [DispId(67120179), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the that this Edge is referenced from.</summary>
  [DispId(67120180)]
  Faces Faces { [DispId(67120180), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets whether the parameterization of the geometry obtained from the Geometry property is aligned or opposed to the topological sense of this Edge.</summary>
  [DispId(67120181)]
  bool IsParamReversed { [DispId(67120181), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Get the curve type of the curve that will be returned from the Geometry property.</summary>
  [DispId(67120192)]
  CurveTypeEnum GeometryType { [DispId(67120192), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the underlying geometry of the edge (e.g. Arc2D, Circle, Cone etc.)</summary>
  [DispId(67120187)]
  object Geometry { [DispId(67120187), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the form of the underlying geometry as a combination of one or more CurveGeometryFormEnum values.</summary>
  [DispId(67120184)]
  int GeometryForm { [DispId(67120184), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the CurveEvaluator for this Edge.</summary>
  [DispId(67120185)]
  CurveEvaluator Evaluator { [DispId(67120185), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns an that contains the input edge and all tangentially connected edges. The CollectionType of the output EdgeCollection is set to kTangentiallyConnected.</summary>
  [DispId(67120186)]
  EdgeCollection TangentiallyConnectedEdges { [DispId(67120186), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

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

  /// <summary>Method that calculates the set of strokes that approximate all of the edges of the SurfaceBody, Face or Edge from which the method was called. The Tolerance argument defines the accuracy of the strokes. The output from this method represents a series of line segments, not connected polylines.</summary>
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

  /// <summary>Method that returns the specified set of strokes from the SurfaceBody, Face or Edge the method was called from. Existing strokes are stored to single-precision floating point accuracy. This is typically adequate accuracy for display purposes. If a more accurate result is required you can use the CalculateStrokes method, which will calculate new strokes to a given tolerance at double-precision accuracy. If you are using this method within Apprentice, you can use the DisplayAffinity property to optimize Apprentice for access to strokes. Setting this property to True before you begin to traverse an assembly notifies Apprentice not to load any B-rep entities.</summary>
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

  /// <summary>Property that returns a characteristic somewhere in the middle of the Edge.</summary>
  [DispId(67120188)]
  Point PointOnEdge { [DispId(67120188), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Indicates if this Edge is using tolerant modeling to allow a non-exact model.</summary>
  [DispId(67120194)]
  bool IsTolerant { [DispId(67120194), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the tolerance being used for modeling calculations and this Edge.</summary>
  [DispId(67120195)]
  double Tolerance { [DispId(67120195), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that gets the source edge that has been overridden by this edge. The method returns Nothing if this edge is not an override. An error is returned if this method is called on an edge in a part.</summary>
  /// <param name="GetLeafSource">
  ///     <summary>Optional input Boolean that specifies whether to get the 'leaf' source edge in the case where there are multiple levels of override. If specified to be False, the method returns the next level override edge. If not specified, the argument defaults to True indicating that the leaf source will be returned.</summary>
  /// </param>
  /// <returns />
  [DispId(67120189)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Edge GetSourceEdge([In] bool GetLeafSource = true);

  /// <summary>Method that returns a point on the edge that is closest to the input point. A single point is returned even if multiple equidistant points are found. To get the u parameter of the returned point on the edge, use Edge.Evaluator.GetParamAtPoint method.</summary>
  /// <param name="InputPoint">
  ///     <summary>Point object that specifies the point for which the closest point on the edge is to be located. If the input point lies on the Edge, the coordinates of the input point are returned.</summary>
  /// </param>
  /// <returns />
  [DispId(67120190)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point GetClosestPointTo([MarshalAs(UnmanagedType.Interface), In] Point InputPoint);

  [DispId(67120193)]
  int AssociativeID { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(67120193), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67120193), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that creates a new set of strokes within the specified conditions.</summary>
  /// <param name="ChordalTolerance">
  ///     <summary>Input Double that specifies the maximum distance that the stroke can deviate from the smooth curve.  This value is in centimeters.  Smaller values can result in a much greater number of strokes being returned and will require more processing time to calculate.</summary>
  /// </param>
  /// <param name="Options">
  ///                 <summary>Input NameValueMap that specifies additional tolerances that can be used to control the output strokes.  The supported options are:
  /// &lt;P&gt;Name: MaxSideLength, Value: Defines the maximum side of any stroke in the polyline.  A value of 0, or not supplying this value indicates that no maximum length is specified
  /// &lt;P&gt;Name: MaxNormalDeviation, Value: Defines the maximum deviation between adjacent vertex normals.  This value is the maximum angle allowed between normals and is input as radians.  A value of 0, or not supplying this value indicates that no normal deviation is supplied.</summary>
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

  [DispId(67120182)]
  CurveTypeEnum CurveType { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(67120182), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(67120183)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.IDispatch)]
  object get_Curve([In] CurveTypeEnum Type);

  /// <summary>Gets the object in the context of the definition instead of the containing assembly.</summary>
  [DispId(67114033)]
  Edge NativeObject { [DispId(67114033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ComponentOccurrence that the native object is being referenced through. The returned occurrence is the containing occurrence.</summary>
  [DispId(67114035)]
  ComponentOccurrence ContainingOccurrence { [DispId(67114035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
