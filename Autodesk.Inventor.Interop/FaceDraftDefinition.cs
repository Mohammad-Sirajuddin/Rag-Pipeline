// Decompiled with JetBrains decompiler
// Type: Inventor.FaceDraftDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The FaceDraftDefinition object represents the definition for a FaceDraftFeature.</summary>
[DefaultMember("Type")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("8A551127-A520-46FD-A9C4-5ECD271576FC")]
[ComImport]
public interface FaceDraftDefinition
{
  /// <summary>Read-write property that gets and sets whether the draft angle of the face draft is absolute against the pull direction.</summary>
  [DispId(84046337)]
  bool AbsoluteDraftAngle { [DispId(84046337), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84046337), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Read-write property that gets and sets whether include the blended features in the face draft feature.</summary>
  [DispId(84046338)]
  bool AutomaticBlending { [DispId(84046338), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84046338), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that creates a copy of this FaceDraftDefinition object.&amp;nbsp;The new FaceDraftDefinition object is independent of any feature.&amp;nbsp;It can be edited and used as input to edit an existing feature or to create a new face draft feature.</summary>
  /// <returns />
  [DispId(84046339)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FaceDraftDefinition Copy();

  /// <summary>Read-write property that gets and sets whether to cut material or not when create a draft face feature using parting tool. This is applicable only when the DefinitionType is&amp;nbsp;kPartingToolFaceDraftDefinitionType.</summary>
  [DispId(84046340)]
  bool CutMaterial { [DispId(84046340), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84046340), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that returns the FaceDraftDefinitionTypeEnum indicating which face draft type the definition is.</summary>
  [DispId(84046341)]
  FaceDraftDefinitionTypeEnum DefinitionType { [DispId(84046341), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets the draft angle of the face draft. For parting line face draft, this DraftAngle will be the minimum draft angle value for the two sides face draft.</summary>
  [DispId(84046342)]
  object DraftAngle { [DispId(84046342), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(84046342), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Read-write property that gets and sets the draft angle constraint type for the face draft.</summary>
  [DispId(84046343)]
  DraftAngleConstraintTypeEnum DraftAngleConstraintType { [DispId(84046343), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84046343), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the draft angle two of the face draft. This property is applicable only when the DraftAngleConstraintType is set to kAsymmetricDraftAngles.</summary>
  [DispId(84046344)]
  object DraftAngleTwo { [DispId(84046344), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(84046344), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Read-write property that gets and sets the fixed edges on the input faces.&amp;nbsp;This property is applicable when the DefinitionType is kFixedEdgeFaceDraftDefinitionType or kPartingToolFaceDraftDefinitionType and the CutMaterial is False.</summary>
  [DispId(84046345)]
  EdgeCollection FixedEdges { [DispId(84046345), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84046345), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that specifies the faces used to create the feature.</summary>
  [DispId(84046346)]
  FaceCollection InputFaces { [DispId(84046346), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84046346), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  FaceDraftFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that specifies the object used to determine the pull direction.&amp;nbsp;For a fixed edge face draft this could be a planar Face, an Edge, a WorkPlane or a WorkAxis.&amp;nbsp;For a fixed plane face draft this could either be a planar Face or a WorkPlane.</summary>
  [DispId(84046347)]
  object PullDirection { [DispId(84046347), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Read-write property that gets and sets whether reverse the pull direction.</summary>
  [DispId(84046348)]
  bool PullDirectionReversed { [DispId(84046348), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84046348), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that set the face draft definition to be kFixedEdgeFaceDraftDefinitionType with input values.</summary>
  /// <param name="InputFaces">
  ///     <summary>Input FaceCollection object that specifies the faces to draft.</summary>
  /// </param>
  /// <param name="FixedEdges">
  ///     <summary>Input EdgeCollection object that specifies the fixed edges for face draft.</summary>
  /// </param>
  /// <param name="PullDirection">
  ///     <summary>Input Object that specifies an object to define the pull direction. This could be a planar Face, an Edge, a WorkPlane or a WorkAxis.</summary>
  /// </param>
  /// <param name="DraftAngle">
  ///     <summary>Input Variant value that specifies the draft angle for face draft.  A numeric or string value can be supplied for this property and a parameter will be automatically created after the face draft feature is created. If a numeric value is supplied, the value is in radian, and the parameter is set to the value specified. If a string value is supplied it will be used as the expression for the newly created parameter, if the value is supplied without a unit qualifier it will default to the current document angle unit. The following is a valid entry for it, assuming the parameter d1 already exists and defines a angle “d1+3 deg”.</summary>
  /// </param>
  /// <param name="PullDirectionReversed">
  ///     <summary>Optioanl input Boolean that specifies whether reverse the pull direction.</summary>
  /// </param>
  /// <param name="AbsoluteDraftAngle">
  ///     <summary>Optioanl input Boolean that specifies whether the DraftAngle is absolute angle or relative angle against the pull direction. This defaults to True indicating the draft angle is absolute angle value.</summary>
  /// </param>
  /// <returns />
  [DispId(84046349)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetFixedEdge(
    [MarshalAs(UnmanagedType.Interface), In] FaceCollection InputFaces,
    [MarshalAs(UnmanagedType.Interface), In] EdgeCollection FixedEdges,
    [MarshalAs(UnmanagedType.IDispatch), In] object PullDirection,
    [MarshalAs(UnmanagedType.Struct), In] object DraftAngle,
    [In] bool PullDirectionReversed = false,
    [In] bool AbsoluteDraftAngle = true);

  /// <summary>Method that set the face draft definition to be kFixedPlaneFaceDraftDefinitionType with input values.</summary>
  /// <param name="InputFaces">
  ///     <summary>Input FaceCollection object that specifies the faces to draft.</summary>
  /// </param>
  /// <param name="FixedPlane">
  ///     <summary>Input object that specifies the fixed plane for face draft.  This can be a planar Face, or a WorkPlane.</summary>
  /// </param>
  /// <param name="DraftAngle">
  ///     <summary>Input Variant value that specifies the draft angle for face draft.  A numeric or string value can be supplied for this property and a parameter will be automatically created after the face draft feature is created. If a numeric value is supplied, the value is in radian, and the parameter is set to the value specified. If a string value is supplied it will be used as the expression for the newly created parameter, if the value is supplied without a unit qualifier it will default to the current document angle unit. The following is a valid entry for it, assuming the parameter d1 already exists and defines a angle “d1+3 deg”.</summary>
  /// </param>
  /// <param name="DraftAngleConstraintType">
  ///     <summary>Optioanl input DraftAngleConstraintTypeEnum that specifies how the draft angle will be applied to the draft faces on two sides of the fixed plane. Valid inputs are kOneWayDraftAngle ,kSymmetricDraftAngles and kAsymmetricDraftAngles. This defaults to kOneWayDraftAngle. When the kAsymmetricDraftAngles is specified for this argument the DraftAngleTwo is required to specify the draft angle two for the face draft feature.</summary>
  /// </param>
  /// <param name="DraftAngleTwo">
  ///                 <summary>Optional input Variant value that specifies the draft angle two for face draft.  A numeric or string value can be supplied for this property and a parameter will be automatically created after the face draft feature is created. If a numeric value is supplied, the value is in radian, and the parameter is set to the value specified. If a string value is supplied it will be used as the expression for the newly created parameter, if the value is supplied without a unit qualifier it will default to the current document angle unit. The following is a valid entry for it, assuming the parameter d1 already exists and defines a angle “d1+3 deg”.
  /// This is ignored if the DraftAngleConstraintType is not equal to kAsymmetricDraftAngles.</summary>
  ///             </param>
  /// <param name="AbsoluteDraftAngle">
  ///     <summary>Optioanl input Boolean that specifies whether the DraftAngle is absolute angle or relative angle against the pull direction. This defaults to True indicating the draft angle is absolute angle value.</summary>
  /// </param>
  /// <returns />
  [DispId(84046350)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetFixedPlane(
    [MarshalAs(UnmanagedType.Interface), In] FaceCollection InputFaces,
    [MarshalAs(UnmanagedType.IDispatch), In] object FixedPlane,
    [MarshalAs(UnmanagedType.Struct), In] object DraftAngle,
    [In] DraftAngleConstraintTypeEnum DraftAngleConstraintType = DraftAngleConstraintTypeEnum.kOneWayDraftAngle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DraftAngleTwo,
    [In] bool AbsoluteDraftAngle = true);

  /// <summary>Method that set the face draft definition to be kPartingToolFaceDraftDefinitionType with input values.</summary>
  /// <param name="InputFaces">
  ///     <summary>Input FaceCollection object that specifies the faces to draft.</summary>
  /// </param>
  /// <param name="PartingTool">
  ///     <summary>Input object that specifies the parting tool for face draft.  This can be a 2D&amp;3D sketch profile or work plane or work surface. Valid parting tool should be intersecting with the input faces for drafting.</summary>
  /// </param>
  /// <param name="PullDirection">
  ///     <summary>Input Object that specifies an object to define the pull direction. This could be a planar Face, an Edge, a WorkPlane or a WorkAxis.</summary>
  /// </param>
  /// <param name="DraftAngle">
  ///     <summary>Input Variant value that specifies the draft angle for face draft.  A numeric or string value can be supplied for this property and a parameter will be automatically created after the face draft feature is created. If a numeric value is supplied, the value is in radian, and the parameter is set to the value specified. If a string value is supplied it will be used as the expression for the newly created parameter, if the value is supplied without a unit qualifier it will default to the current document angle unit. The following is a valid entry for it, assuming the parameter d1 already exists and defines a angle “d1+3 deg”.</summary>
  /// </param>
  /// <param name="CutMaterial">
  ///     <summary>Optioanl input Boolean that specifies whether the draft face feature is to cut material. This defaults to True indicating the draft face feature is to cut material.</summary>
  /// </param>
  /// <param name="FixedEdges">
  ///     <summary>Optioanl input EdgeCollection object that specifies the fixed edges for face draft.  This is ignored if the CutMaterial is True.</summary>
  /// </param>
  /// <param name="DraftAngleConstraintType">
  ///     <summary>Optioanl input DraftAngleConstraintTypeEnum that specifies how the draft angle will be applied to the draft faces on two sides of the parting tool. When the CutMaterial is True you can specify the kSymmetricDraftAngles and kAsymmetricDraftAngles, and the kSymmetricDraftAngles is default value in this case. While the CutMaterial is False, valid input values are kSideOneMinDraftAngle, kSideTwoMinDraftAngle and kBothSidesMinDraftAngle, and the kSideOneMinDraftAngle is default value in this case.</summary>
  /// </param>
  /// <param name="DraftAngleTwo">
  ///     <summary>Optional input Variant value that specifies the draft angle two for face draft.  A numeric or string value can be supplied for this property and a parameter will be automatically created after the face draft feature is created. If a numeric value is supplied, the value is in radian, and the parameter is set to the value specified. If a string value is supplied it will be used as the expression for the newly created parameter, if the value is supplied without a unit qualifier it will default to the current document angle unit. The following is a valid entry for it, assuming the parameter d1 already exists and defines a angle “d1+3 deg”.</summary>
  /// </param>
  /// <param name="PullDirectionReversed">
  ///     <summary>Optioanl input Boolean that specifies whether reverse the pull direction.</summary>
  /// </param>
  /// <param name="AbsoluteDraftAngle">
  ///     <summary>Optioanl input Boolean that specifies whether the DraftAngle is absolute angle or relative angle against the pull direction. This defaults to True indicating the draft angle is absolute angle value.</summary>
  /// </param>
  /// <returns />
  [DispId(84046351)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetPartingTool(
    [MarshalAs(UnmanagedType.Interface), In] FaceCollection InputFaces,
    [MarshalAs(UnmanagedType.IDispatch), In] object PartingTool,
    [MarshalAs(UnmanagedType.IDispatch), In] object PullDirection,
    [MarshalAs(UnmanagedType.Struct), In] object DraftAngle,
    [In] bool CutMaterial = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object FixedEdges,
    [In] DraftAngleConstraintTypeEnum DraftAngleConstraintType = DraftAngleConstraintTypeEnum.kSymmetricDraftAngles,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DraftAngleTwo,
    [In] bool PullDirectionReversed = false,
    [In] bool AbsoluteDraftAngle = true);

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
