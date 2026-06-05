// Decompiled with JetBrains decompiler
// Type: Inventor.FilletDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The FilletDefinition object is used to define all of the input required for fillet features. It is also used to query and edit existing fillet features.</summary>
[Guid("448C7AED-838C-44DB-87FC-2D18E74AA05A")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface FilletDefinition
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent FilletFeature of the definition.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  FilletFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the type of the fillet. Possible return values are kEdgeFillet, kFaceFillet and kFullRoundFillet.</summary>
  [DispId(83926279)]
  FilletTypeEnum FilletType { [DispId(83926279), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(83926273)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FilletRadiusEdgeSet get_EdgeSetItem([In] int Index);

  /// <summary>Property that specifies the number of edge sets currently defined in the definition. This property always returns 0 if the FilletType is not kEdgeFillet.</summary>
  [DispId(83926274)]
  int EdgeSetCount { [DispId(83926274), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(83926275)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FilletSetbackVertex get_SetbackVertexItem([In] int Index);

  /// <summary>Property that specifies the number of possible vertex setbacks available for the current set of edges in the definition. This property always returns 0 if the FilletType is not kEdgeFillet.</summary>
  [DispId(83926276)]
  int SetbackVertexCount { [DispId(83926276), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that creates a new constant radius edge set. The new FilletDefinition is returned.</summary>
  /// <param name="Edges">
  ///     <summary>Input object that contains edges for the fillet feature.</summary>
  /// </param>
  /// <param name="ConstantRadius">
  ///     <summary>Input Variant that defines the radius of the fillet. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current distance units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(83926277)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FilletConstantRadiusEdgeSet AddConstantRadiusEdgeSet([MarshalAs(UnmanagedType.Interface), In] EdgeCollection Edges, [MarshalAs(UnmanagedType.Struct), In] object ConstantRadius);

  /// <summary>Method that creates a new variable radius edge set. Intermediate radii can be defined using the AddIntermediatePoint method of the FilletVariableRadiusEdgeSet object returned by this method.</summary>
  /// <param name="Edges">
  ///     <summary>Input object that contains edges for the fillet feature. For variable radius fillets, this can contain more than one edge only if the edges are tangentially connected.</summary>
  /// </param>
  /// <param name="StartRadius">
  ///     <summary>Input Variant that defines the start radius of the variable radius fillet. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current distance units of the document.</summary>
  /// </param>
  /// <param name="EndRadius">
  ///     <summary>Input Variant that defines the end radius of the variable radius fillet. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current distance units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(83926278)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FilletVariableRadiusEdgeSet AddVariableRadiusEdgeSet(
    [MarshalAs(UnmanagedType.Interface), In] EdgeCollection Edges,
    [MarshalAs(UnmanagedType.Struct), In] object StartRadius,
    [MarshalAs(UnmanagedType.Struct), In] object EndRadius);

  /// <summary>Method that creates a new constant radius face set used to create a face fillet. The new FilletFaceSet is returned. If a FilletFaceSet already exists in the definition, it is replaced with this new one.</summary>
  /// <param name="FacesOne">
  ///     <summary>FaceCollection object that contains the first set of faces for the face fillet feature. This can contain more than one face only if the faces are tangentially connected. The Face.TangentiallyConnectedFaces property can be used to get a collection of faces that are tangent to a given face.</summary>
  /// </param>
  /// <param name="FacesTwo">
  ///     <summary>FaceCollection object that contains the second set of faces for the face fillet feature. This can contain more than one face only if the faces are tangentially connected. The Face.TangentiallyConnectedFaces property can be used to get a collection of faces that are tangent to a given face.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Defines the radius of the face fillet. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current distance units of the document.</summary>
  /// </param>
  /// <param name="IncludeTangentFaces">
  ///     <summary>Boolean that specifies whether to include faces that are tangential to the faces input in the FacesOne and FacesTwo arguments for the fillet creation. If not specified, a default of True is used, indicating that the tangential faces will be used in feature creation.</summary>
  /// </param>
  /// <param name="BiasPoint">
  ///     <summary>Optional input Point object that specifies a bias point to help choose between solutions if there are multiple possibilities.</summary>
  /// </param>
  /// <param name="FacesOneReverseDirection">
  ///     <summary>Optional input Boolean that specifies whether to flip the side of the surface on which the fillet will be created. This argument only applies to faces of a surface and is ignored for faces of a solid. Default value is False.</summary>
  /// </param>
  /// <param name="FacesTwoReverseDirection">
  ///     <summary>Optional input Boolean that specifies whether to flip the side of the surface on which the fillet will be created. This argument only applies to faces of a surface and is ignored for faces of a solid. Default value is False.</summary>
  /// </param>
  /// <returns />
  [DispId(83926280)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FilletConstantRadiusFaceSet AddFaceSet(
    [MarshalAs(UnmanagedType.Interface), In] FaceCollection FacesOne,
    [MarshalAs(UnmanagedType.Interface), In] FaceCollection FacesTwo,
    [MarshalAs(UnmanagedType.Struct), In] object Radius,
    [In] bool IncludeTangentFaces = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPoint,
    [In] bool FacesOneReverseDirection = false,
    [In] bool FacesTwoReverseDirection = false);

  /// <summary>Method that creates a new full round set used to create a full round fillet. The new FilletFullRoundSet is returned. If a FilletFullRoundSet already exists in the definition, it is replaced with this new one.</summary>
  /// <param name="SideFacesOne">
  ///     <summary>FaceCollection object that contains the first set of side faces for the full round fillet feature. This can contain more than one face only if the faces are tangentially connected. The Face.TangentiallyConnectedFaces property can be used to get a collection of faces that are tangent to a given face.</summary>
  /// </param>
  /// <param name="CenterFaces">
  ///     <summary>FaceCollection object that contains the center faces for the full round fillet feature. This can contain more than one face only if the faces are tangentially connected. The Face.TangentiallyConnectedFaces property can be used to get a collection of faces that are tangent to a given face.</summary>
  /// </param>
  /// <param name="SideFacesTwo">
  ///     <summary>FaceCollection object that contains the second set of side faces for the full round fillet feature. This can contain more than one face only if the faces are tangentially connected. The Face.TangentiallyConnectedFaces property can be used to get a collection of faces that are tangent to a given face.</summary>
  /// </param>
  /// <param name="IncludeTangentFaces">
  ///     <summary>Optional input Boolean that specifies whether to include faces that are tangential to the faces input in the SideFacesOne, CenterFaces and SideFacesTwo arguments for the fillet creation. If not specified, a default of True is used, indicating that the tangential faces will be used in feature creation.</summary>
  /// </param>
  /// <returns />
  [DispId(83926281)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FilletFullRoundSet AddFullRoundSet(
    [MarshalAs(UnmanagedType.Interface), In] FaceCollection SideFacesOne,
    [MarshalAs(UnmanagedType.Interface), In] FaceCollection CenterFaces,
    [MarshalAs(UnmanagedType.Interface), In] FaceCollection SideFacesTwo,
    [In] bool IncludeTangentFaces = true);

  /// <summary>Property that returns the FilletConstantRadiusFaceSet object that defines the inputs used to create a face fillet. This property returns Nothing if the FilletType is not kFaceFillet.</summary>
  [DispId(83926282)]
  FilletConstantRadiusFaceSet FaceSet { [DispId(83926282), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>property that returns the FilletFullRoundSet object that defines the inputs used to create a full round fillet. This property returns Nothing if the FilletType is not kFullRoundFillet.</summary>
  [DispId(83926283)]
  FilletFullRoundSet FullRoundSet { [DispId(83926283), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
