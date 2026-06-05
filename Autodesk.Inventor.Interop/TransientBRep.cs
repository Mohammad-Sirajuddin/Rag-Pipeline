// Decompiled with JetBrains decompiler
// Type: Inventor.TransientBRep
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The TransientBRep object is used to create and manipulate B-Rep objects within a transient space.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("2BFE4397-C369-4CEF-90C9-D5C8AE90BC9F")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface TransientBRep
{
  /// <summary>Method that calculates the silhouette curve geometry for a given face as viewed from a given direction.</summary>
  /// <param name="Face">
  ///     <summary>Input Face object to calculate the silhouette curve for.</summary>
  /// </param>
  /// <param name="ViewDirection">
  ///     <summary>Input UnitVector that defines the view direction to calculate the silhouette curve relative to. The silhouette curve will lie on the input where the face normal is perpendicular to the view direction.</summary>
  /// </param>
  /// <param name="ReturnCoincidentSilhouettes">
  ///     <summary>Input Boolean that specifies if silhouette curves that are coincident to the edges of the face should be returned or not. If True, these curves will be returned.</summary>
  /// </param>
  /// <returns />
  [DispId(50417409)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SurfaceBody CreateSilhouetteCurve(
    [MarshalAs(UnmanagedType.Interface), In] Face Face,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector ViewDirection,
    [In] bool ReturnCoincidentSilhouettes);

  /// <summary>Method that create a solid cylinder or cone.</summary>
  /// <param name="BottomPoint">
  ///     <summary>Input Point that defines the center of the bottom of the cylinder or cone.</summary>
  /// </param>
  /// <param name="TopPoint">
  ///     <summary>Input Point that defines the center of the top of the cylinder or cone.</summary>
  /// </param>
  /// <param name="BottomMajorRadius">
  ///     <summary>Input Double that defines the major axis radius at the bottom of an elliptical cylinder or cone or the radius at the bottom of a circular cylinder or cone.</summary>
  /// </param>
  /// <param name="BottomMinorRadius">
  ///     <summary>Input Double that define the minor axis radius at the bottom of an elliptical cylinder or cone. For a circular cylinder or cone this value should be the same at the BottomMajorRadius argument.</summary>
  /// </param>
  /// <param name="TopMajorRadius">
  ///     <summary>Input Double that specifies the radius at the top of the cylinder or cone. In the case of an elliptical cylinder or cone this is the radius of the major axis.</summary>
  /// </param>
  /// <param name="MajorAxisPosition">
  ///     <summary>Optional input Point that specifies the orientation of the major axis. This is only needed in the case of an elliptical cylinder or cone. If not provided the major axis is determined based on the model coordinate system.</summary>
  /// </param>
  /// <returns />
  [DispId(50417412)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SurfaceBody CreateSolidCylinderCone(
    [MarshalAs(UnmanagedType.Interface), In] Point BottomPoint,
    [MarshalAs(UnmanagedType.Interface), In] Point TopPoint,
    [In] double BottomMajorRadius,
    [In] double BottomMinorRadius,
    [In] double TopMajorRadius,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object MajorAxisPosition);

  /// <summary>Method that create a solid sphere.</summary>
  /// <param name="Center">
  ///     <summary>Input Point that defines the center of the sphere.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Input Point Double that defines the radius of the sphere in centimeters</summary>
  /// </param>
  /// <returns />
  [DispId(50417413)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SurfaceBody CreateSolidSphere([MarshalAs(UnmanagedType.Interface), In] Point Center, [In] double Radius);

  /// <summary>Method that creates a solid torus.</summary>
  /// <param name="Center">
  ///     <summary>Input Point that defines the center of the torus.</summary>
  /// </param>
  /// <param name="MajorRadius">
  ///     <summary>Input Double that defines the major radius of the torus in centimeters.</summary>
  /// </param>
  /// <param name="MinorRadius">
  ///     <summary>Input Double that defines the minor radius of the torus in centimeters.</summary>
  /// </param>
  /// <returns />
  [DispId(50417420)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SurfaceBody CreateSolidTorus([MarshalAs(UnmanagedType.Interface), In] Point Center, [In] double MajorRadius, [In] double MinorRadius);

  /// <summary>Method that creates a solid box.</summary>
  /// <param name="Box">
  ///     <summary>Input Box object that defines the size of the solid block.</summary>
  /// </param>
  /// <returns />
  [DispId(50417414)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SurfaceBody CreateSolidBlock([MarshalAs(UnmanagedType.Interface), In] Box Box);

  /// <summary>Method that performs the specified Boolean operation between the blank and tool bodies.</summary>
  /// <param name="BlankBody">
  ///     <summary>Input/Output SurfaceBody that will be modified as a result.</summary>
  /// </param>
  /// <param name="ToolBody">
  ///     <summary>Input SurfaceBody that is used to operate on the blank body.</summary>
  /// </param>
  /// <param name="BooleanType">
  ///     <summary>Input BooleanTypeEnum that specifies the type of Boolean operation to perform. Valid values are kBooleanTypeDifference, kBooleanTypeUnion, and kBooleanTypeIntersect.</summary>
  /// </param>
  /// <returns />
  [DispId(50417415)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void DoBoolean([MarshalAs(UnmanagedType.Interface), In] SurfaceBody BlankBody, [MarshalAs(UnmanagedType.Interface), In] SurfaceBody ToolBody, [In] BooleanTypeEnum BooleanType);

  /// <summary>Method that transforms the input SurfaceBody.</summary>
  /// <param name="SurfaceBody">
  ///     <summary>Input SurfaceBody object.</summary>
  /// </param>
  /// <param name="Transform">
  ///     <summary>Input Matrix that defines the transform to apply to the input B-Rep entity. This matrix can only define rotations and translations, it cannot define scaling, shearing, or perspective and will fail for these cases.</summary>
  /// </param>
  /// <returns />
  [DispId(50417416)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Transform([MarshalAs(UnmanagedType.Interface), In] SurfaceBody SurfaceBody, [MarshalAs(UnmanagedType.Interface), In] Matrix Transform);

  /// <summary>Method that creates a copy of the input SurfaceBody, Face, or Edge object.</summary>
  /// <param name="Entity">
  ///     <summary>The input B-Rep entity, which can be a SurfaceBody, Face, or Edge object.</summary>
  /// </param>
  /// <returns />
  [DispId(50417417)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SurfaceBody Copy([MarshalAs(UnmanagedType.IDispatch), In] object Entity);

  /// <summary>Method that intersects a body with a plane.</summary>
  /// <param name="Body">
  ///     <summary>Input SurfaceBody to intersect.</summary>
  /// </param>
  /// <param name="Plane">
  ///     <summary>Input Plane that defines the plane to intersect the body with.</summary>
  /// </param>
  /// <returns />
  [DispId(50417418)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SurfaceBody CreateIntersectionWithPlane([MarshalAs(UnmanagedType.Interface), In] SurfaceBody Body, [MarshalAs(UnmanagedType.Interface), In] Plane Plane);

  /// <summary>Method that modifies an existing transient surface body by deleting specified faces.</summary>
  /// <param name="Faces">
  ///     <summary>Input Object to specifies the Face object(s) to either delete or save. This argument can be a single Face object or it can be a FaceCollection to specify more than one face. Depending on the value of the second argument these faces will be deleted or saved in the SurfaceBody. If a FaceCollection is provided as input all of the input faces must exist within the same transient SurfaceBody object.</summary>
  /// </param>
  /// <param name="DeleteSpecifiedFaces">
  ///     <summary>Input Boolean that indicates if the face(s) specified in the Faces argument should be deleted or saved. If True, then the specified face(s) will be deleted from the SurfaceBody. If False, the specified face(s) will be saved and all other faces in the SurfaceBody will be deleted.</summary>
  /// </param>
  /// <returns />
  [DispId(50417419)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void DeleteFaces([MarshalAs(UnmanagedType.IDispatch), In] object Faces, [In] bool DeleteSpecifiedFaces);

  /// <summary>Method that creates a new SurfaceBodyDefinition object.</summary>
  /// <returns />
  [DispId(50417422)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SurfaceBodyDefinition CreateSurfaceBodyDefinition();

  /// <summary>Method that creates one or more new SurfaceBody objects based on the content of the input file. A SurfaceBodies collection is returned that can contain one or more SurfaceBody object.</summary>
  /// <param name="FileName">
  ///     <summary>Input String that defines the full filename of the file to read in. This can be either a SAT, SAB, or a DWG file that contains solids or surfaces.</summary>
  /// </param>
  /// <returns />
  [DispId(50417425)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SurfaceBodies ReadFromFile([MarshalAs(UnmanagedType.BStr), In] string FileName);

  [DispId(50417426)]
  ApplicationUtilities ApplicationUtilities { [DispId(50417426), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that creates a ruled surface between the two sections.</summary>
  /// <param name="SectionOne">
  ///     <summary>Input Wire that defines the shape of the first section.</summary>
  /// </param>
  /// <param name="SectionTwo">
  ///     <summary>Input Wire that defines the shape of the second section.</summary>
  /// </param>
  /// <returns />
  [DispId(50417427)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SurfaceBody CreateRuledSurface([MarshalAs(UnmanagedType.Interface), In] Wire SectionOne, [MarshalAs(UnmanagedType.Interface), In] Wire SectionTwo);

  /// <summary>Writes out the specified bodies as a file.</summary>
  /// <param name="Bodies">
  ///     <summary>Input ObjectCollection of Bodies that are to be written out.</summary>
  /// </param>
  /// <param name="FileName">
  ///     <summary>Input String containing the full filename of the file to write to.</summary>
  /// </param>
  /// <param name="Format">
  ///     <summary>Input String that defines the file format to write the body information.  This can be one of the formats defined in SDK\DeveloperTools\Include\ClipboardFormats.h</summary>
  /// </param>
  /// <returns />
  [DispId(50417428)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void WriteToFile([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Bodies, [MarshalAs(UnmanagedType.BStr), In] string FileName, [MarshalAs(UnmanagedType.BStr), In] string Format = "");

  /// <summary>Method that finds regions of faces on two bodies which overlap and creates new bodies where the faces are split at the edges of the overlaps. This does not modify the original bodies but creates new transient bodies that contain the imprints.</summary>
  /// <param name="InputBodyOne">
  ///     <summary>Input SurfaceBody that will participate in the imprint operation.  This body can be either a parametric or transient body.</summary>
  /// </param>
  /// <param name="InputBodyTwo">
  ///     <summary>Input SurfaceBody that will participate in the imprint operation.  This body can be either a parametric or transient body.</summary>
  /// </param>
  /// <param name="ImprintCoincidentEdges">
  ///     <summary>Input Boolean that indicates if overlapping edges should be included in the result. The picture below shows an example of when this argument will make a difference. The two bodies have overlapping faces and there is also an overlapping edge. If this argument is True, then the edge shown in red below will be included in the output as an overlapping edge. If False it will not be included and only the edges of the overlapping faces will be in the overlapping faces collections.</summary>
  /// </param>
  /// <param name="OutputBodyOne">
  ///     <summary>Output transient SurfaceBody that contains the imprinted body that corresponds to the body provided through InputBodyOne argument.</summary>
  /// </param>
  /// <param name="OutputBodyTwo">
  ///     <summary>Output transient SurfaceBody that contains the imprinted body that corresponds to the body provided through InputBodyTwo argument.</summary>
  /// </param>
  /// <param name="BodyOneOverlappingFaces">
  ///     <summary>Output Faces collection that contains the overlapping faces that are part of OutputBodyOne.  The faces from OutputBodyTwo are returned in the BodyTwoOverlappingFaces argument.  Faces at the same index within the two collections are overlapping.</summary>
  /// </param>
  /// <param name="BodyTwoOverlappingFaces">
  ///     <summary>Output Faces collection that contains the overlapping faces that are part of OutputBodyTwo.  The faces from OutputBodyOne are returned in the BodyOneOverlappingFaces argument.  Faces at the same index within the two collections are overlapping.</summary>
  /// </param>
  /// <param name="BodyOneOverlappingEdges">
  ///     <summary>Output Edges collection that returns edges in body one that overlap with edges in body two, which are returned in the BodyTwoOverlappingEdges argument.  Edges as the same index within the two collection are overlapping.</summary>
  /// </param>
  /// <param name="BodyTwoOverlappingEdges">
  ///     <summary>Output Edges collection that returns edges in body two that overlap with edges in body one, which are returned in the BodyOneOverlappingEdges argument.  Edges as the same index within the two collection are overlapping.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Optional Input Double that specifies the tolerance to use when comparing the bodies.  If not specified, or a value of zero is specified, the internal modeling tolerance will be used.</summary>
  /// </param>
  /// <returns />
  [DispId(50417429)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ImprintBodies(
    [MarshalAs(UnmanagedType.Interface), In] SurfaceBody InputBodyOne,
    [MarshalAs(UnmanagedType.Interface), In] SurfaceBody InputBodyTwo,
    [In] bool ImprintCoincidentEdges,
    [MarshalAs(UnmanagedType.Interface)] out SurfaceBody OutputBodyOne,
    [MarshalAs(UnmanagedType.Interface)] out SurfaceBody OutputBodyTwo,
    [MarshalAs(UnmanagedType.Interface)] out Faces BodyOneOverlappingFaces,
    [MarshalAs(UnmanagedType.Interface)] out Faces BodyTwoOverlappingFaces,
    [MarshalAs(UnmanagedType.Interface)] out Edges BodyOneOverlappingEdges,
    [MarshalAs(UnmanagedType.Interface)] out Edges BodyTwoOverlappingEdges,
    [In] double Tolerance = 0.0);

  /// <summary>Method that find the identical SurfaceBody objects in a SurfaceBody objects collection. In the return value, all the identical surface bodies will be placed in the same ObjectCollection.</summary>
  /// <param name="InputSurfaceBodies">
  ///     <summary>Input ObjectCollection that includes the SurfaceBody objects to compute the identity ones in it.</summary>
  /// </param>
  /// <param name="Options">
  ///                 <summary>Optional input NameValueMap that specifies the options when compute the comparison. Valid options includes:
  /// Name = Tolerance. Value = Double that specifies the tolerance when compare the surface bodies. If this is not specified, the default tolerance value 0.000001 will be used.</summary>
  ///             </param>
  /// <returns />
  [DispId(50417430)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectCollection GetIdenticalBodies([MarshalAs(UnmanagedType.Interface), In] ObjectCollection InputSurfaceBodies, [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);
}
