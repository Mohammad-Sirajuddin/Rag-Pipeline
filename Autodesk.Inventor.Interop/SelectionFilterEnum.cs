// Decompiled with JetBrains decompiler
// Type: Inventor.SelectionFilterEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enumeration of the selection filters.</summary>
[Guid("34D6CCBE-FC1A-4384-98DB-C4565D24391D")]
public enum SelectionFilterEnum
{
  /// <summary>Part edge filter.</summary>
  kPartEdgeFilter = 15873, // 0x00003E01
  /// <summary>Part edge circular filter.</summary>
  kPartEdgeCircularFilter = 15874, // 0x00003E02
  /// <summary>Part edge linear filter.</summary>
  kPartEdgeLinearFilter = 15875, // 0x00003E03
  /// <summary>Part edge midpoint filter.</summary>
  kPartEdgeMidpointFilter = 15876, // 0x00003E04
  /// <summary>Part face filter.</summary>
  kPartFaceFilter = 15877, // 0x00003E05
  /// <summary>Part face planar filter.</summary>
  kPartFacePlanarFilter = 15878, // 0x00003E06
  /// <summary>Part face cylindrical filter.</summary>
  kPartFaceCylindricalFilter = 15879, // 0x00003E07
  /// <summary>Part face conical filter.</summary>
  kPartFaceConicalFilter = 15880, // 0x00003E08
  /// <summary>Part face toroidal filter.</summary>
  kPartFaceToroidalFilter = 15881, // 0x00003E09
  /// <summary>Part face spherical filter.</summary>
  kPartFaceSphericalFilter = 15882, // 0x00003E0A
  /// <summary>Part vertext filter.</summary>
  kPartVertexFilter = 15883, // 0x00003E0B
  /// <summary>Part feature filter.</summary>
  kPartFeatureFilter = 15884, // 0x00003E0C
  /// <summary>Part surface feature filter.</summary>
  kPartSurfaceFeatureFilter = 15885, // 0x00003E0D
  /// <summary>Part default filter.</summary>
  kPartDefaultFilter = 15886, // 0x00003E0E
  /// <summary>Part body filter.</summary>
  kPartBodyFilter = 15890, // 0x00003E12
  /// <summary>Point cloud filter.</summary>
  kPointCloudFilter = 15891, // 0x00003E13
  /// <summary>Point cloud point filter.</summary>
  kPointCloudPointFilter = 15892, // 0x00003E14
  /// <summary>Point cloud plane filter.</summary>
  kPointCloudPlaneFilter = 15893, // 0x00003E15
  /// <summary>Mesh feature filter.</summary>
  kPartMeshFeatureFilter = 15894, // 0x00003E16
  /// <summary>Mesh feature set filter.</summary>
  kPartMeshFeatureSetFilter = 15895, // 0x00003E17
  /// <summary>Mesh Face filter.</summary>
  kPartMeshFaceFilter = 15896, // 0x00003E18
  /// <summary>Mesh Edge filter.</summary>
  kPartMeshEdgeFilter = 15897, // 0x00003E19
  /// <summary>Mesh Vertex filter.</summary>
  kPartMeshVertexFilter = 15898, // 0x00003E1A
  /// <summary>Part mesh cylindrical face filter.</summary>
  kPartMeshFaceCylindricalFilter = 15899, // 0x00003E1B
  /// <summary>Part mesh conical face filter.</summary>
  kPartMeshFaceConicalFilter = 15900, // 0x00003E1C
  /// <summary>Part mesh planar face filter.</summary>
  kPartMeshFacePlanarFilter = 15901, // 0x00003E1D
  /// <summary>Part mesh spherical face filter.</summary>
  kPartMeshFaceSphericalFilter = 15902, // 0x00003E1E
  /// <summary>Part mesh circular edge filter.</summary>
  kPartMeshEdgeCircularFilter = 15903, // 0x00003E1F
  /// <summary>Part mesh linear edge filter.</summary>
  kPartMeshEdgeLinearFilter = 15904, // 0x00003E20
  /// <summary>DWG underlay entities filter.</summary>
  kDWGEntityFilter = 15905, // 0x00003E21
  /// <summary>DWG underlay linear entities filter.</summary>
  kDWGEntityLinearFilter = 15906, // 0x00003E22
  /// <summary>DWG underlay circular entities filter.</summary>
  kDWGEntityCircularFilter = 15907, // 0x00003E23
  /// <summary>DWG underlay elliptical entities filter.</summary>
  kDWGEntityEllipticalFilter = 15908, // 0x00003E24
  /// <summary>DWG underlay polyline entities filter.</summary>
  kDWGEntityPolylineFilter = 15909, // 0x00003E25
  /// <summary>DWG underlay spline entities filter.</summary>
  kDWGEntitySplineFilter = 15910, // 0x00003E26
  /// <summary>DWG underlay block entities filter.</summary>
  kDWGEntityBlockFilter = 15911, // 0x00003E27
  /// <summary>DWG underlay complex entity segments filter.</summary>
  kDWGEntitySegmentFilter = 15912, // 0x00003E28
  /// <summary>Sketch dimension constraint filter.</summary>
  kSketchDimConstraintFilter = 16128, // 0x00003F00
  /// <summary>Sketch curve filter.</summary>
  kSketchCurveFilter = 16129, // 0x00003F01
  /// <summary>Sketch curve linear filter.</summary>
  kSketchCurveLinearFilter = 16130, // 0x00003F02
  /// <summary>Sketch curve circular filter.</summary>
  kSketchCurveCircularFilter = 16131, // 0x00003F03
  /// <summary>Sketch curve ellipse filter.</summary>
  kSketchCurveEllipseFilter = 16132, // 0x00003F04
  /// <summary>Sketch curve spline filter.</summary>
  kSketchCurveSplineFilter = 16133, // 0x00003F05
  /// <summary>Sketch point filter.</summary>
  kSketchPointFilter = 16134, // 0x00003F06
  /// <summary>Sketch default filter.</summary>
  kSketchDefaultFilter = 16135, // 0x00003F07
  /// <summary>Sketch filter.</summary>
  kSketchObjectFilter = 16136, // 0x00003F08
  /// <summary>SketchImage filter.</summary>
  kSketchImageFilter = 16137, // 0x00003F09
  /// <summary>Sketch TextBox filter.</summary>
  kSketchTextBoxFilter = 16138, // 0x00003F0A
  /// <summary>2D Profile filter.</summary>
  kSketchProfileFilter = 16139, // 0x00003F0B
  /// <summary>ProjectedCut filter.</summary>
  kSketchProjectedCutFilter = 16140, // 0x00003F0C
  /// <summary>SketchBlock definition filter.</summary>
  kSketchBlockDefinitionFilter = 16141, // 0x00003F0D
  /// <summary>SketchBlock filter.</summary>
  kSketchBlockFilter = 16142, // 0x00003F0E
  /// <summary>Work axis filter.</summary>
  kWorkAxisFilter = 16384, // 0x00004000
  /// <summary>Work plane filter.</summary>
  kWorkPlaneFilter = 16385, // 0x00004001
  /// <summary>Work point filter.</summary>
  kWorkPointFilter = 16386, // 0x00004002
  /// <summary>UserCoordinateSystem Filter.</summary>
  kUserCoordinateSystemFilter = 16387, // 0x00004003
  /// <summary>Model annotation filter.</summary>
  kModelAnnotationFilter = 16388, // 0x00004004
  /// <summary>Model datum filter.</summary>
  kModelDatumFilter = 16389, // 0x00004005
  /// <summary>Assembly occurrence filter.</summary>
  kAssemblyOccurrenceFilter = 16640, // 0x00004100
  /// <summary>Assembly leaf occurrence filter.</summary>
  kAssemblyLeafOccurrenceFilter = 16643, // 0x00004103
  /// <summary>Assembly occurrence pattern filter.</summary>
  kAssemblyOccurrencePatternFilter = 16644, // 0x00004104
  /// <summary>Assembly occurrence pattern element filter.</summary>
  kAssemblyOccurrencePatternElementFilter = 16645, // 0x00004105
  /// <summary>Assembly feature filter.</summary>
  kAssemblyFeatureFilter = 16646, // 0x00004106
  /// <summary>Drawing default filter.</summary>
  kDrawingDefaultFilter = 16896, // 0x00004200
  /// <summary>Drawing sheet filter.</summary>
  kDrawingSheetFilter = 16897, // 0x00004201
  /// <summary>Drawing view filter.</summary>
  kDrawingViewFilter = 16898, // 0x00004202
  /// <summary>Drawing note filter.</summary>
  kDrawingNoteFilter = 16899, // 0x00004203
  /// <summary>Drawing dimension filter.</summary>
  kDrawingDimensionFilter = 16900, // 0x00004204
  /// <summary>Drawing parts list filter.</summary>
  kDrawingPartsListFilter = 16901, // 0x00004205
  /// <summary>Drawing hole table filter.</summary>
  kDrawingHoleTableFilter = 16902, // 0x00004206
  /// <summary>Drawing hole tag filter.</summary>
  kDrawingHoleTagFilter = 16903, // 0x00004207
  /// <summary>Drawing revision table filter.</summary>
  kDrawingRevisionTableFilter = 16904, // 0x00004208
  /// <summary>Drawing custom table filter.</summary>
  kDrawingCustomTableFilter = 16905, // 0x00004209
  /// <summary>Drawing balloon filter.</summary>
  kDrawingBalloonFilter = 16906, // 0x0000420A
  /// <summary>Drawing sketched symbol filter.</summary>
  kDrawingSketchedSymbolFilter = 16907, // 0x0000420B
  /// <summary>Drawing sketched symbol definition filter.</summary>
  kDrawingSketchedSymbolDefinitionFilter = 16908, // 0x0000420C
  /// <summary>Drawing border definition filter.</summary>
  kDrawingBorderDefinitionFilter = 16909, // 0x0000420D
  /// <summary>Drawing title block definition filter.</summary>
  kDrawingTitleBlockDefinitionFilter = 16910, // 0x0000420E
  /// <summary>Drawing title block instance filter.</summary>
  kDrawingTitleBlockFilter = 16912, // 0x00004210
  /// <summary>Drawing Border instance filter.</summary>
  kDrawingBorderFilter = 16913, // 0x00004211
  /// <summary>Drawing curve segment filter.</summary>
  kDrawingCurveSegmentFilter = 16914, // 0x00004212
  /// <summary>Drawing Centerline filter.</summary>
  kDrawingCenterlineFilter = 16915, // 0x00004213
  /// <summary>Drawing Centermark filter.</summary>
  kDrawingCentermarkFilter = 16916, // 0x00004214
  /// <summary>Drawing sheet format filter.</summary>
  kDrawingSheetFormatFilter = 16917, // 0x00004215
  /// <summary>Drawing feature control frame filter.</summary>
  kDrawingFeatureControlFrameFilter = 16918, // 0x00004216
  /// <summary>Drawing surfacetexture symbol filter.</summary>
  kDrawingSurfaceTextureSymbolFilter = 16919, // 0x00004217
  /// <summary>Drawing OriginIndicator filter.</summary>
  kDrawingOriginIndicatorFilter = 16920, // 0x00004218
  /// <summary>Drawing surfacetexture symbol filter.</summary>
  kDrawingViewLabelFilter = 16921, // 0x00004219
  /// <summary>Drawing Block Reference filter.</summary>
  kDrawingAutoCADBlockFilter = 16922, // 0x0000421A
  /// <summary>Drawing Block Definition filter.</summary>
  kDrawingAutoCADBlockDefinitionFilter = 16923, // 0x0000421B
  /// <summary>Publication component filter.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kPublicationComponentFilter = 17153, // 0x00004301
  /// <summary>Publication leaf component filter.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kPublicationLeafComponentFilter = 17154, // 0x00004302
  /// <summary>Publication face filter.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kPublicationFaceFilter = 17155, // 0x00004303
  /// <summary>Publication Edge filter.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kPublicationEdgeFilter = 17156, // 0x00004304
  /// <summary>Publication Vertex filter.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kPublicationVertexFilter = 17157, // 0x00004305
  /// <summary>Publication tweakpath filter.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kPublicationTweakPathFilter = 17158, // 0x00004306
  /// <summary>Publication trail node filter.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kPublicationTrailNodeFilter = 17159, // 0x00004307
  /// <summary>Publication trail segment filter.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kPublicationTrailSegmentFilter = 17160, // 0x00004308
  /// <summary>3D Sketch curve filter.</summary>
  kSketch3DCurveFilter = 17664, // 0x00004500
  /// <summary>3D Sketch curve linear filter.</summary>
  kSketch3DCurveLinearFilter = 17665, // 0x00004501
  /// <summary>3D Sketch curve circular filter.</summary>
  kSketch3DCurveCircularFilter = 17666, // 0x00004502
  /// <summary>3D Sketch curve ellipse filter.</summary>
  kSketch3DCurveEllipseFilter = 17667, // 0x00004503
  /// <summary>3D Sketch curve spline filter.</summary>
  kSketch3DCurveSplineFilter = 17668, // 0x00004504
  /// <summary>3D Sketch point filter.</summary>
  kSketch3DPointFilter = 17669, // 0x00004505
  /// <summary>3D Sketch default filter.</summary>
  kSketch3DDefaultFilter = 17670, // 0x00004506
  /// <summary>3D Sketch filter.</summary>
  kSketch3DObjectFilter = 17671, // 0x00004507
  /// <summary>3D Sketch dimension constraint filter.</summary>
  kSketch3DDimConstraintFilter = 17672, // 0x00004508
  /// <summary>3D Sketch profile filter.</summary>
  kSketch3DProfileFilter = 17673, // 0x00004509
  /// <summary>All planar entities filter.</summary>
  kAllPlanarEntities = 18432, // 0x00004800
  /// <summary>All linear entities filter.</summary>
  kAllLinearEntities = 18433, // 0x00004801
  /// <summary>All point entities filter.</summary>
  kAllPointEntities = 18434, // 0x00004802
  /// <summary>All circular entities filter.</summary>
  kAllCircularEntities = 18435, // 0x00004803
  /// <summary>All custom graphics.</summary>
  kAllCustomGraphicsFilter = 18436, // 0x00004804
  /// <summary>Custom browser node.</summary>
  kCustomBrowserNodeFilter = 18437, // 0x00004805
  /// <summary>Feature dimension filter.</summary>
  kFeatureDimensionFilter = 18438, // 0x00004806
  /// <summary>All entities filter(all entities should be selectable).</summary>
  kAllEntitiesFilter = 18439, // 0x00004807
}
