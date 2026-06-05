// Decompiled with JetBrains decompiler
// Type: Inventor.SurfaceEvaluator
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The SurfaceEvaluator object. See the article in the overviews section.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("5DF860B2-6B16-11D3-B794-0060B0F159EF")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface SurfaceEvaluator
{
  /// <summary>Property that returns a Box object which contains the opposing points of a rectangular box that is guaranteed to enclose this object.</summary>
  [DispId(67120690)]
  Box RangeBox { [DispId(67120690), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a that defines the parameter range for this surface.</summary>
  [DispId(67120691)]
  Box2d ParamRangeRect { [DispId(67120691), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Calculates the parameter value on the surface that is equal to the specified point. The point must lie on the surface.</summary>
  /// <param name="Points">
  ///     <summary>Input/output double that specifies the points.</summary>
  /// </param>
  /// <param name="GuessParams">
  ///     <summary>Input array of parameter points that are an initial guess to optimize the calculation.</summary>
  /// </param>
  /// <param name="MaxDeviations">
  ///     <summary>Output array of Doubles that returns the maximum deviation achieved from the input points.</summary>
  /// </param>
  /// <param name="Params">
  ///     <summary>Input/output array of Doubles that specifies the parameters.</summary>
  /// </param>
  /// <param name="SolutionNatures">
  ///     <summary>Output SolutionNatureEnum that returns the nature of the solution found.</summary>
  /// </param>
  /// <returns />
  [DispId(67120692)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetParamAtPoint(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Points,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] GuessParams,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] MaxDeviations,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Params,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4), In, Out] ref SolutionNatureEnum[] SolutionNatures);

  /// <summary>Calculates the coordinate points at the given parameter values on the surface.</summary>
  /// <param name="Params">
  ///     <summary>Input/output array of Doubles that specifies the u-v parameters. The array is a single dimension array containing sequential u and v values.</summary>
  /// </param>
  /// <param name="Points">
  ///     <summary>Input/output double that specifies the points.</summary>
  /// </param>
  /// <returns />
  [DispId(67120693)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetPointAtParam([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Params, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Points);

  /// <summary>Method that gets the surface normal.</summary>
  /// <param name="Params">
  ///     <summary>Input/output array of Doubles that specifies the parameters.</summary>
  /// </param>
  /// <param name="Normals">
  ///     <summary>Input/output array of Doubles that contains the x-y-z values of the normals. The array is a single dimension array containing sequential x, y, and z values.</summary>
  /// </param>
  /// <returns />
  [DispId(67120694)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetNormal([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Params, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Normals);

  /// <summary>Calculates the tangency directions at the given parameter values on the curve.</summary>
  /// <param name="Params">
  ///     <summary>Input/output array of Doubles that specifies the parameters.</summary>
  /// </param>
  /// <param name="UTangents">
  ///     <summary>Output Double array that returns the tangent vectors in the U parameter direction at the specified parameter points.</summary>
  /// </param>
  /// <param name="VTangents">
  ///     <summary>Output Double array that returns the tangent vectors in the V parameter direction at the specified parameter points.</summary>
  /// </param>
  /// <returns />
  [DispId(67120695)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetTangents([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Params, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] UTangents, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] VTangents);

  /// <summary>Calculates the curvature direction and magnitude of the curve at the given parameter values.</summary>
  /// <param name="Params">
  ///     <summary>Input/output array of Doubles that specifies the parameters.</summary>
  /// </param>
  /// <param name="MaxTangents">
  ///     <summary>Output Double array that returns the maximum curvature direction vector at each specified parameter point.</summary>
  /// </param>
  /// <param name="MaxCurvatures">
  ///     <summary>Output Double array that returns the maximum curvature value at each specified parameter point.</summary>
  /// </param>
  /// <param name="MinCurvatures">
  ///     <summary>Output Double array that returns the minimum curvature value at each specified parameter point.</summary>
  /// </param>
  /// <returns />
  [DispId(67120696)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetCurvatures(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Params,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] MaxTangents,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] MaxCurvatures,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] MinCurvatures);

  /// <summary>Calculates the first order derivatives at the given parameter values on the surface.</summary>
  /// <param name="Params">
  ///     <summary>Input/output array of Doubles that specifies the parameters.</summary>
  /// </param>
  /// <param name="UPartials">
  ///     <summary>Output Double array that returns the first U partial derivatives.</summary>
  /// </param>
  /// <param name="VPartials">
  ///     <summary>Output Double array that returns the first V partial derivatives.</summary>
  /// </param>
  /// <returns />
  [DispId(67120697)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetFirstDerivatives([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Params, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] UPartials, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] VPartials);

  /// <summary>Calculates the second order derivatives at the given parameter values on the surface.</summary>
  /// <param name="Params">
  ///     <summary>Input/output array of Doubles that specifies the parameters.</summary>
  /// </param>
  /// <param name="UUPartials">
  ///     <summary>Output Double array that returns the second U partial derivatives.</summary>
  /// </param>
  /// <param name="UVPartials">
  ///     <summary>Output Double array that returns the second mixed UV partial derivatives.</summary>
  /// </param>
  /// <param name="VVPartials">
  ///     <summary>Output Double array that returns the second V partial derivatives.</summary>
  /// </param>
  /// <returns />
  [DispId(67120698)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetSecondDerivatives(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Params,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] UUPartials,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] UVPartials,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] VVPartials);

  /// <summary>Calculates the third order derivatives at the given parameter values on the surface.</summary>
  /// <param name="Params">
  ///     <summary>Input/output array of Doubles that specifies the parameters.</summary>
  /// </param>
  /// <param name="UUUPartials">
  ///     <summary>Output Double array that returns the third U partial derivatives.</summary>
  /// </param>
  /// <param name="VVVPartials">
  ///     <summary>Output Double array that returns the third V partial derivatives.</summary>
  /// </param>
  /// <returns />
  [DispId(67120699)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetThirdDerivatives([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Params, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] UUUPartials, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] VVVPartials);

  [DispId(67120700)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool get_IsParamOnFace([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Params);

  /// <summary>Property that returns the area of the entity.</summary>
  [DispId(67120701)]
  double Area { [DispId(67120701), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the level of continuity of the curve. The continuity is the largest order of continuity maintained for the entire curve.</summary>
  [DispId(67120702)]
  int Continuity { [DispId(67120702), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets general information about the parameterization of the surface, such as whether or not it is periodic, singular, or unbounded in the parameter domain.</summary>
  /// <param name="PeriodicityU">
  ///     <summary>Output two element Double array that returns whether the surface is periodic in the U parameter direction. If the surface is periodic in U, the first array element is the period of the surface in U and the second element is the starting U parameter of the principle period. If the surface is not periodic in U, the first element is zero, and the second element is unused.</summary>
  /// </param>
  /// <param name="PeriodicityV">
  ///     <summary>Output two element Double array that returns whether the surface is periodic in the V parameter direction. If the surface is periodic in V, the first array element is the period of the surface in V and the second element is the starting V parameter of the principle period. If the surface is not periodic in V, the first element is zero, and the second element is unused.</summary>
  /// </param>
  /// <param name="NumEndSingularitiesU">
  ///     <summary>Output Double that returns the number of singularities in the U parameter direction. Valid values are zero to indicate no singularities, one to indicate one end singularity, or two to indicate a singularity at both ends.</summary>
  /// </param>
  /// <param name="SingularitiesU">
  ///     <summary>Output Double array that returns the U parameter values at which there is a singularity. If NumEndSingularitiesU returns zero, this argument is not used.</summary>
  /// </param>
  /// <param name="NumEndSingularitiesV">
  ///     <summary>Output Double that returns the number of singularities in the V parameter direction. Valid values are zero to indicate no singularities, one to indicate one end singularity, or two to indicate a singularity at both ends.</summary>
  /// </param>
  /// <param name="SingularitiesV">
  ///     <summary>Output Double array that returns the V parameter values at which there is a singularity. If NumEndSingularitiesV returns zero, this argument is not used.</summary>
  /// </param>
  /// <param name="UnboundedParams">
  ///     <summary>Input/output Boolean array of two elements that returns whether the surface is unbounded in the U or V parameter directions.</summary>
  /// </param>
  /// <returns />
  [DispId(67120703)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetParamAnomaly(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] PeriodicityU,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] PeriodicityV,
    out int NumEndSingularitiesU,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] SingularitiesU,
    out int NumEndSingularitiesV,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] SingularitiesV,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BOOL), In, Out] ref bool[] UnboundedParams);

  /// <summary>Function that calculates the equivalent 3D curve for a 2D curve defined in the parametric space of the surface associated with the evaluator.&amp;nbsp;The resulting transient geometry 3D curve is returned.&amp;nbsp;The type of curve(s) returned is dependent on the shape of the input curve and the surface.</summary>
  /// <param name="Curve2d">
  ///     <summary>Input 2d transient geometry entity that defines geometry in the parametric space of the surface associated with the evaluator.</summary>
  /// </param>
  /// <returns />
  [DispId(67120704)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.IDispatch)]
  object Get3dCurveFrom2dCurve([MarshalAs(UnmanagedType.IDispatch), In] object Curve2d);

  /// <summary>Function that extracts a curve from the surface that follows a constant u or v parameter along the surface.&amp;nbsp;It will have the same properties of the surface in the direction of the extraction.&amp;nbsp;For example, if a curve is extracted from a periodic surface in the direction where it is periodic, the extracted curve will also be periodic.&amp;nbsp;The type of curve returned is dependent on the shape the surface.</summary>
  /// <param name="Parameter">
  ///     <summary>Input Double that specifies the parameter value to indicate where the curve should be extracted.  It can be either a U or V parameter depending on the value of the next argument.</summary>
  /// </param>
  /// <param name="UDirection">
  ///     <summary>Input Boolean indicating if the parameter value is a U or V parameter value.  If True, then the parameter value is a V parameter indicating that the position of the U iso curve.</summary>
  /// </param>
  /// <returns />
  [DispId(67120705)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectCollection GetIsoCurve([In] double Parameter, [In] bool UDirection);

  /// <summary>Function that returns the normal vectors for the specified points.</summary>
  /// <param name="Points">
  ///     <summary>Input Double array that specifies the x,y,z values of the point(s) to calculate the normal vector(s) for.  The array consists of x,y,z values where each triplet defines a point in the model space of the surface.  The points specified must lie on the surface.</summary>
  /// </param>
  /// <param name="Normals">
  ///                 <summary>Output Double array that contains the x,y,z components of the normal vector(s). A triplet containing the x,y,z components of each vector is returned for each input point.
  /// If an input point did not lie on the surface and a normal could not be computed, a zero length vector is returned.</summary>
  ///             </param>
  /// <returns />
  [DispId(67120706)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetNormalAtPoint([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Points, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Normals);

  /// <summary>Read-only property that returns whether the surface resulted from an extrusion.</summary>
  [DispId(67120707)]
  bool IsExtrudedShape { [DispId(67120707), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns whether the surface resulted from a revolution.</summary>
  [DispId(67120708)]
  bool IsRevolvedShape { [DispId(67120708), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
