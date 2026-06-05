// Decompiled with JetBrains decompiler
// Type: Inventor.CommandIDEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Command IDs.</summary>
[Guid("207D3494-FF0C-11D2-B785-0060B0F159EF")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public enum CommandIDEnum
{
  /// <summary>Current default command.</summary>
  kDefaultCommand = 2048, // 0x00000800
  /// <summary>Create a new sketch.</summary>
  kCreateSketchCommand = 2049, // 0x00000801
  /// <summary>Create an Extrude feature.</summary>
  kCreateExtrudeCommand = 2050, // 0x00000802
  /// <summary>Create a Revolve feature.</summary>
  kCreateRevolveCommand = 2051, // 0x00000803
  /// <summary>Create a Sweep feature.</summary>
  kCreateSweepCommand = 2052, // 0x00000804
  /// <summary>Create a Loft feature.</summary>
  kCreateLoftCommand = 2053, // 0x00000805
  /// <summary>Place existing Component in Assembly.</summary>
  kPlaceComponentCommand = 2054, // 0x00000806
  /// <summary>Rebuild all features in the active Part.</summary>
  kRebuildPartCommand = 2055, // 0x00000807
  /// <summary>Save a copy of active Document to a file.</summary>
  kFileSaveCopyAsCommand = 2056, // 0x00000808
  /// <summary>Open a file.</summary>
  kFileOpenCommand = 2057, // 0x00000809
  /// <summary>Measure.</summary>
  kMeasureCommand = 2058, // 0x0000080A
  /// <summary>Add a polygon.</summary>
  kAddPolygonCommand = 2059, // 0x0000080B
  /// <summary>Mirror a sketch.</summary>
  kCreateSketchMirrorCommand = 2060, // 0x0000080C
  /// <summary>Create a parameter equation.</summary>
  kCreateEquationParamCommand = 2061, // 0x0000080D
  /// <summary>*** DEFUNCT SINCE R9.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kCreateTextStylesCommand = 2062, // 0x0000080E
  /// <summary>Create a rib or a web.</summary>
  kCreateRibCommand = 2064, // 0x00000810
  /// <summary>Edit Sketch coordinates.</summary>
  kEditSketchCoordCommand = 2065, // 0x00000811
  /// <summary>Create a new line.</summary>
  kLineCommand = 2066, // 0x00000812
  /// <summary>Create a new spline.</summary>
  kSplineCommand = 2067, // 0x00000813
  /// <summary>Create a circle by center point.</summary>
  kCenterPointCircleCommand = 2068, // 0x00000814
  /// <summary>Create a tangent circle.</summary>
  kTangentCircleCommand = 2069, // 0x00000815
  /// <summary>Create an ellipse.</summary>
  kEllipseCommand = 2070, // 0x00000816
  /// <summary>Create an arc by three points.</summary>
  kThreePointArcCommand = 2071, // 0x00000817
  /// <summary>Create a tangent arc.</summary>
  kTangentArcCommand = 2072, // 0x00000818
  /// <summary>Create an arc by center point.</summary>
  kCenterPointArcCommand = 2073, // 0x00000819
  /// <summary>Import.</summary>
  kInsertImportCommand = 2074, // 0x0000081A
  /// <summary>Punch tool.</summary>
  kCreatePunchCommand = 2075, // 0x0000081B
  /// <summary>Create a broken view.</summary>
  kCreateBrokenViewCommand = 2076, // 0x0000081C
  /// <summary>Create a hole table from the selected view.</summary>
  kCreateHoleTableFromViewCommand = 2077, // 0x0000081D
  /// <summary>Create a mate constraint.</summary>
  kCreateMateConstraintCommand = 2078, // 0x0000081E
  /// <summary>Create baseline dimension.</summary>
  kCreateBaselineDimensionCommand = 2079, // 0x0000081F
  /// <summary>Add a point.</summary>
  kAddPointCommand = 2080, // 0x00000820
  /// <summary>Create a rectangle by two points.</summary>
  kTwoPointRectangleCommand = 2081, // 0x00000821
  /// <summary>Create a rectangle by three points.</summary>
  kThreePointRectangleCommand = 2082, // 0x00000822
  /// <summary>Create a sketch fillet.</summary>
  kSketchFilletCommand = 2083, // 0x00000823
  /// <summary>Create an extend.</summary>
  kSketchExtendCommand = 2084, // 0x00000824
  /// <summary>Create a trim.</summary>
  kSketchTrimCommand = 2085, // 0x00000825
  /// <summary>Create an Offset.</summary>
  kSketchOffsetCommand = 2086, // 0x00000826
  /// <summary>Create a general dimension.</summary>
  kSketchGeneralDimCommand = 2087, // 0x00000827
  /// <summary>Create a perpendicular constraint.</summary>
  kConsPerpendicularCommand = 2088, // 0x00000828
  /// <summary>Create a parallel constraint.</summary>
  kConsParallelCommand = 2089, // 0x00000829
  /// <summary>Delete Face.</summary>
  kDeleteFaceCommand = 2090, // 0x0000082A
  /// <summary>Replace Face.</summary>
  kReplaceFaceCommand = 2091, // 0x0000082B
  /// <summary>Knit Surface.</summary>
  kCreateKnitSurfaceCommand = 2092, // 0x0000082C
  /// <summary>Thicken.</summary>
  kThickenCommand = 2093, // 0x0000082D
  /// <summary>Create an emboss.</summary>
  kCreateEmbossCommand = 2094, // 0x0000082E
  /// <summary>Create Grounded Work Point.</summary>
  kCreateGroundedWorkPointCommand = 2095, // 0x0000082F
  /// <summary>Create a tangent constraint.</summary>
  kConsTangentCommand = 2096, // 0x00000830
  /// <summary>Create a coincident constraint.</summary>
  kConsCoincidentCommand = 2097, // 0x00000831
  /// <summary>Create a concentric constraint.</summary>
  kConsConcentricCommand = 2098, // 0x00000832
  /// <summary>Create a collinear constraint.</summary>
  kConsCollinearCommand = 2099, // 0x00000833
  /// <summary>Create a horizontal constraint.</summary>
  kConsHorizontalCommand = 2100, // 0x00000834
  /// <summary>Create a vertical constraint.</summary>
  kConsVerticalCommand = 2101, // 0x00000835
  /// <summary>Create an equal radius constraint.</summary>
  kConsEqualCommand = 2102, // 0x00000836
  /// <summary>Create a fix constraint.</summary>
  kConsFixCommand = 2103, // 0x00000837
  /// <summary>Show sketch constraints.</summary>
  kShowConstraintsCommand = 2104, // 0x00000838
  /// <summary>Project geometry.</summary>
  kProjectGeometryCommand = 2105, // 0x00000839
  /// <summary>Create text.</summary>
  kCreateTextCommand = 2106, // 0x0000083A
  /// <summary>Create Decal.</summary>
  kCreateDecalCommand = 2107, // 0x0000083B
  /// <summary>Create area fill.</summary>
  kCreateAreaFillCommand = 2108, // 0x0000083C
  /// <summary>Insert image.</summary>
  kInsertImageCommand = 2109, // 0x0000083D
  /// <summary>Project view edges.</summary>
  kProjectViewEdgesCommand = 2110, // 0x0000083E
  /// <summary>Create a caterpillar.</summary>
  kCreateCaterpillarCommand = 2111, // 0x0000083F
  /// <summary>Project cut edges.</summary>
  kProjectCutEdgesCommand = 2112, // 0x00000840
  /// <summary>Create a hole.</summary>
  kCreateHoleCommand = 2113, // 0x00000841
  /// <summary>Create a shell.</summary>
  kCreateShellCommand = 2114, // 0x00000842
  /// <summary>Create a coil.</summary>
  kCreateCoilCommand = 2115, // 0x00000843
  /// <summary>Create a fillet.</summary>
  kCreateFilletCommand = 2116, // 0x00000844
  /// <summary>Create a chamfer.</summary>
  kCreateChamferCommand = 2117, // 0x00000845
  /// <summary>Create a face draft.</summary>
  kCreateFaceDraftCommand = 2118, // 0x00000846
  /// <summary>Create a split.</summary>
  kCreateSplitCommand = 2119, // 0x00000847
  /// <summary>View catalog.</summary>
  kViewCatalogCommand = 2120, // 0x00000848
  /// <summary>Create a design element.</summary>
  kCreateDesignElementCommand = 2121, // 0x00000849
  /// <summary>Create a breakout view.</summary>
  kCreateBreakoutViewCommand = 2122, // 0x0000084A
  /// <summary>Create an end treatment.</summary>
  kCreateEndTreatmentCommand = 2123, // 0x0000084B
  /// <summary>Edit view.</summary>
  kEditViewCommand = 2124, // 0x0000084C
  /// <summary>Revision Table.</summary>
  kCreateRevisionTableCommand = 2125, // 0x0000084D
  /// <summary>Revision Tag.</summary>
  kCreateRevisionTagCommand = 2126, // 0x0000084E
  /// <summary>Edit the position of a fixed work point.</summary>
  kEditFixedWorkPointCommand = 2127, // 0x0000084F
  /// <summary>Insert a design element.</summary>
  kInsertDesignElementCommand = 2128, // 0x00000850
  /// <summary>Create a derived part.</summary>
  kCreateDerivedPartCommand = 2129, // 0x00000851
  /// <summary>Create a rectangular pattern.</summary>
  kCreateRectPatternCommand = 2130, // 0x00000852
  /// <summary>Create a circular pattern.</summary>
  kCreateCircularPatternCommand = 2131, // 0x00000853
  /// <summary>Create a mirror feature.</summary>
  kCreateMirrorCommand = 2132, // 0x00000854
  /// <summary>Create a work plane.</summary>
  kCreateWorkPlaneCommand = 2133, // 0x00000855
  /// <summary>Create a work axis.</summary>
  kCreateWorkAxisCommand = 2134, // 0x00000856
  /// <summary>Create a work point.</summary>
  kCreateWorkPointCommand = 2135, // 0x00000857
  /// <summary>Move a face.</summary>
  kMoveFaceCommand = 2136, // 0x00000858
  /// <summary>Extend or contract a body.</summary>
  kExtendBodyCommand = 2137, // 0x00000859
  /// <summary>Refresh View.</summary>
  kRefreshViewCommand = 2138, // 0x0000085A
  /// <summary>Pushback LBOM item numbers.</summary>
  kPushBackLocalBOMItemNumbersCommand = 2139, // 0x0000085B
  /// <summary>Save active document.</summary>
  kFileSaveCommand = 2140, // 0x0000085C
  /// <summary>Set sheet metal settings.</summary>
  kSheetMetalSettingsCommand = 2144, // 0x00000860
  /// <summary>Create a flat pattern.</summary>
  kCreateFlatPatternCommand = 2145, // 0x00000861
  /// <summary>Create a face.</summary>
  kCreateFaceCommand = 2146, // 0x00000862
  /// <summary>Create a cut.</summary>
  kCreateCutCommand = 2147, // 0x00000863
  /// <summary>Create a flange.</summary>
  kCreateFlangeCommand = 2148, // 0x00000864
  /// <summary>Create a corner seam.</summary>
  kCreateCornerSeamCommand = 2149, // 0x00000865
  /// <summary>Create a bend.</summary>
  kCreateBendCommand = 2150, // 0x00000866
  /// <summary>Create a corner round.</summary>
  kCreateCornerRoundCommand = 2151, // 0x00000867
  /// <summary>Create a corner chamfer.</summary>
  kCreateCornerChamferCommand = 2152, // 0x00000868
  /// <summary>Create a hem.</summary>
  kCreateHemCommand = 2153, // 0x00000869
  /// <summary>Create a fold.</summary>
  kCreateFoldCommand = 2160, // 0x00000870
  /// <summary>Create a contour flange.</summary>
  kCreateContourFlangeCommand = 2161, // 0x00000871
  /// <summary>Auto dimension.</summary>
  kCreateAutoDimCommand = 2162, // 0x00000872
  /// <summary>Create a sketch chamfer.</summary>
  kCreateSketchChamferCommand = 2163, // 0x00000873
  /// <summary>Create thread.</summary>
  kCreateThreadCommand = 2164, // 0x00000874
  /// <summary>Edit thread.</summary>
  kEditThreadCommand = 2165, // 0x00000875
  /// <summary>Fill or hatch a sketch region.</summary>
  kFillHatchSketchRegionCommand = 2166, // 0x00000876
  /// <summary>Create 3D sketch.</summary>
  kCreate3DSketchCommand = 2167, // 0x00000877
  /// <summary>Create a new part.</summary>
  kCreateComponentCommand = 2168, // 0x00000878
  /// <summary>Pattern a component.</summary>
  kPatternComponentCommand = 2169, // 0x00000879
  /// <summary>Replace all components.</summary>
  kReplaceAllComponentsCommand = 2170, // 0x0000087A
  /// <summary>Place a constraint.</summary>
  kPlaceConstraintCommand = 2176, // 0x00000880
  /// <summary>Replace a component.</summary>
  kReplaceComponentCommand = 2177, // 0x00000881
  /// <summary>Create a component interface.</summary>
  kCreateInterfaceCommand = 2178, // 0x00000882
  /// <summary>Move a component.</summary>
  kMoveComponentCommand = 2179, // 0x00000883
  /// <summary>Rotate a component.</summary>
  kRotateComponentCommand = 2180, // 0x00000884
  /// <summary>Create a quarter section view.</summary>
  kCreateQuarterSectionViewCommand = 2181, // 0x00000885
  /// <summary>Create a half section view.</summary>
  kCreateHalfSectionViewCommand = 2182, // 0x00000886
  /// <summary>Create a three quarter section view.</summary>
  kCreate3QuarterSectionViewCommand = 2183, // 0x00000887
  /// <summary>Create an unsectioned view.</summary>
  kCreateUnsectionedViewCommand = 2184, // 0x00000888
  /// <summary>Popup browser filters.</summary>
  kPopupBrowserFiltersCommand = 2185, // 0x00000889
  /// <summary>Design views.</summary>
  kDesignViewsCommand = 2192, // 0x00000890
  /// <summary>Create a presentation view.</summary>
  kCreatePresentationViewCommand = 2193, // 0x00000891
  /// <summary>Tweak components.</summary>
  kTweakComponentsCommand = 2194, // 0x00000892
  /// <summary>Precise view rotation.</summary>
  kPreciseViewRotationCommand = 2195, // 0x00000893
  /// <summary>Animate.</summary>
  kAnimateCommand = 2196, // 0x00000894
  /// <summary>Create a drawing view.</summary>
  kCreateDrawingViewCommand = 2197, // 0x00000895
  /// <summary>Create a projected view.</summary>
  kCreateProjectedViewCommand = 2198, // 0x00000896
  /// <summary>Create an auxiliary view.</summary>
  kCreateAuxiliaryViewCommand = 2199, // 0x00000897
  /// <summary>Create a section view.</summary>
  kCreateSectionViewCommand = 2200, // 0x00000898
  /// <summary>Create a detail view.</summary>
  kCreateDetailViewCommand = 2201, // 0x00000899
  /// <summary>Create a hole table.</summary>
  kCreateHoleTableGroupCommand = 2210, // 0x000008A2
  /// <summary>Create a hole table from a selected hole.</summary>
  kCreateSelectedHoleTableCommand = 2226, // 0x000008B2
  /// <summary>Modify standard settings.</summary>
  kModifyStandardSettingsCommand = 2242, // 0x000008C2
  /// <summary>Create a draft view.</summary>
  kCreateDraftViewCommand = 2304, // 0x00000900
  /// <summary>Create a new sheet.</summary>
  kCreateNewSheetCommand = 2305, // 0x00000901
  /// <summary>Create a general dimension.</summary>
  kCreateGeneralDimensionCommand = 2306, // 0x00000902
  /// <summary>Create an ordinate dimension set.</summary>
  kCreateOrdinateDimensionCommand = 2307, // 0x00000903
  /// <summary>Insert hole/thread notes.</summary>
  kInsertHoleNotesCommand = 2308, // 0x00000904
  /// <summary>create a center mark.</summary>
  kCreateCenterMarkCommand = 2309, // 0x00000905
  /// <summary>create a center line.</summary>
  kCreateCenterLineCommand = 2310, // 0x00000906
  /// <summary>Rotate view.</summary>
  kRotateViewCommand = 2311, // 0x00000907
  /// <summary>Edit tweaks and trails.</summary>
  kEditTweaksCommand = 2312, // 0x00000908
  /// <summary>Create a center line bisector.</summary>
  kCreateCenterLineBisectorCommand = 2313, // 0x00000909
  /// <summary>Insert edge symbol.</summary>
  kInsertEdgeSymbolCommand = 2314, // 0x0000090A
  /// <summary>Create a centered pattern.</summary>
  kCreateCenteredPatternCommand = 2320, // 0x00000910
  /// <summary>Insert surface texture.</summary>
  kInsertSurfaceTextureCommand = 2321, // 0x00000911
  /// <summary>Create a weld symbol.</summary>
  kCreateWeldSymbolCommand = 2322, // 0x00000912
  /// <summary>Insert a feature control frame symbol.</summary>
  kInsertFeatureControlFrameCommand = 2323, // 0x00000913
  /// <summary>Insert a feature identifier symbol.</summary>
  kInsertFeatureIdentifierCommand = 2324, // 0x00000914
  /// <summary>Insert a datum identifier symbol.</summary>
  kInsertDatumIdentifierCommand = 2325, // 0x00000915
  /// <summary>Insert a datum target leader.</summary>
  kInsertDatumTargetLeaderCommand = 2326, // 0x00000916
  /// <summary>Insert a datum target circle.</summary>
  kInsertDatumTargetCircleCommand = 2327, // 0x00000917
  /// <summary>Insert a datum target line.</summary>
  kInsertDatumTargetLineCommand = 2328, // 0x00000918
  /// <summary>Insert a datum target point.</summary>
  kInsertDatumTargetPointCommand = 2329, // 0x00000919
  /// <summary>Insert a datum target rectangle.</summary>
  kInsertDatumTargetRectCommand = 2336, // 0x00000920
  /// <summary>Insert general text.</summary>
  kInsertTextCommand = 2337, // 0x00000921
  /// <summary>Insert leader text.</summary>
  kInsertLeaderTextCommand = 2338, // 0x00000922
  /// <summary>Insert a balloon.</summary>
  kInsertBalloonCommand = 2339, // 0x00000923
  /// <summary>Balloon all.</summary>
  kInsertBalloonAllCommand = 2340, // 0x00000924
  /// <summary>Insert a parts list.</summary>
  kInsertPartsListCommand = 2341, // 0x00000925
  /// <summary>Add parameters.</summary>
  kAddParametersCommand = 2342, // 0x00000926
  /// <summary>Zoom.</summary>
  kZoomCommand = 2343, // 0x00000927
  /// <summary>Zoom all.</summary>
  kZoomAllCommand = 2344, // 0x00000928
  /// <summary>Zoom window.</summary>
  kZoomWindowCommand = 2345, // 0x00000929
  /// <summary>Zoom select.</summary>
  kZoomSelectCommand = 2352, // 0x00000930
  /// <summary>Pan.</summary>
  kPanCommand = 2353, // 0x00000931
  /// <summary>Rotate.</summary>
  kRotateCommand = 2354, // 0x00000932
  /// <summary>Look at view.</summary>
  kLookAtViewCommand = 2355, // 0x00000933
  /// <summary>Display wireframe.</summary>
  kViewWireframeCommand = 2356, // 0x00000934
  /// <summary>Display hidden edges.</summary>
  kViewHiddenEdgeCommand = 2357, // 0x00000935
  /// <summary>Display shaded view.</summary>
  kViewShadedCommand = 2358, // 0x00000936
  /// <summary>Create iParts.</summary>
  kDeselAuthorCommand = 2359, // 0x00000937
  /// <summary>Create 3D line.</summary>
  kCreate3DLineCommand = 2360, // 0x00000938
  /// <summary>Create 3D bend.</summary>
  kCreate3DBendCommand = 2361, // 0x00000939
  /// <summary>Include geometry.</summary>
  kIncludeGeometry3DCommand = 2368, // 0x00000940
  /// <summary>Create an ordinate dimension.</summary>
  kCreateSingleOrdinateDimCommand = 2369, // 0x00000941
  /// <summary>Format dimension styles.</summary>
  kFormatDimStylesCommand = 2370, // 0x00000942
  /// <summary>Create a symmetry constraint.</summary>
  kConsSymmetricCommand = 2371, // 0x00000943
  /// <summary>Create 3D intersection curves.</summary>
  kCreateIntersectionCurveCommand = 2372, // 0x00000944
  /// <summary>Insert a table.</summary>
  kInsertTableCommand = 2373, // 0x00000945
}
