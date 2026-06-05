// Decompiled with JetBrains decompiler
// Type: Inventor.SheetMetalFeatures
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.CustomMarshalers;

#nullable disable
namespace Inventor;

/// <summary>The SheetMetalFeaturesFeatures collection object provides access to all of the SheetMetalFeature objects in a sheet metal component definition.</summary>
[Guid("41ADE507-16D9-4103-BD0C-FA1C196B9DAA")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface SheetMetalFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  PartFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [DispId(83887121)]
  NonParametricBaseFeature NonParametricBaseFeature { [DispId(83887121), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ChamferFeatures collection object. This collection provides access to existing ChamferFeature objects and provides functionality to create new ChamferFeature objects.</summary>
  [DispId(83887105 /*0x05000401*/)]
  ChamferFeatures ChamferFeatures { [DispId(83887105 /*0x05000401*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the CircularPatternFeatures collection object. This collection provides access to existing CircularPatternFeature objects and provides functionality to create new CircularPatternFeature objects.</summary>
  [DispId(83887106 /*0x05000402*/)]
  CircularPatternFeatures CircularPatternFeatures { [DispId(83887106 /*0x05000402*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the CoilFeatures collection object. This collection provides access to existing CoilFeature objects and provides functionality to create new CoilFeature objects.</summary>
  [DispId(83887107 /*0x05000403*/)]
  CoilFeatures CoilFeatures { [DispId(83887107 /*0x05000403*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the DecalFeatures collection object. This collection provides access to existing DecalFeature objects.</summary>
  [DispId(83887124)]
  DecalFeatures DecalFeatures { [DispId(83887124), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the DeleteFaceFeatures collection object. This collection provides access to existing DeleteFaceFeature objects.</summary>
  [DispId(83887125)]
  DeleteFaceFeatures DeleteFaceFeatures { [DispId(83887125), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the EmbossFeatures collection object. This collection provides access to existing EmbossFeature objects.</summary>
  [DispId(83887126)]
  EmbossFeatures EmbossFeatures { [DispId(83887126), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the collection object. This collection provides access to existing ExtrudeFeature objects and provides functionality to create new ExtrudeFeature objects.</summary>
  [DispId(83887108 /*0x05000404*/)]
  ExtrudeFeatures ExtrudeFeatures { [DispId(83887108 /*0x05000404*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the FaceDraftFeatures collection object. This collection provides access to existing FaceDraftFeature objects.</summary>
  [DispId(83887109 /*0x05000405*/)]
  FaceDraftFeatures FaceDraftFeatures { [DispId(83887109 /*0x05000405*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the FilletFeatures collection object. This collection provides access to existing FilletFeature objects and provides functionality to create new FilletFeature objects.</summary>
  [DispId(83887110 /*0x05000406*/)]
  FilletFeatures FilletFeatures { [DispId(83887110 /*0x05000406*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the collection object that besides listing out the subset of part features that are Freeform features, allows the creations of new Freeform features.</summary>
  [DispId(83887152 /*0x05000430*/)]
  FreeformFeatures FreeformFeatures { [DispId(83887152 /*0x05000430*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the collection object that besides listing out the subset of part features that are DirectEdit features.</summary>
  [DispId(83887153)]
  DirectEditFeatures DirectEditFeatures { [DispId(83887153), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the HoleFeatures collection object. This collection provides access to existing HoleFeature objects and provides functionality to create new HoleFeature objects.</summary>
  [DispId(83887111 /*0x05000407*/)]
  HoleFeatures HoleFeatures { [DispId(83887111 /*0x05000407*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the KnitFeatures collection object. This collection provides access to existing KnitFeature objects.</summary>
  [DispId(83887127)]
  KnitFeatures KnitFeatures { [DispId(83887127), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that gets the collection object. Besides listing out the subset of part features that are BoundaryPatches, it allows the creation of new BoundaryPatches.</summary>
  [DispId(83887132)]
  BoundaryPatchFeatures BoundaryPatchFeatures { [DispId(83887132), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the LoftFeatures collection object. This collection provides access to existing LoftFeature objects and provides functionality to create new LoftFeature objects.</summary>
  [DispId(83887112 /*0x05000408*/)]
  LoftFeatures LoftFeatures { [DispId(83887112 /*0x05000408*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the MirrorFeatures collection object. This collection provides access to existing MirrorFeature objects and provides functionality to create new MirrorFeature objects.</summary>
  [DispId(83887113 /*0x05000409*/)]
  MirrorFeatures MirrorFeatures { [DispId(83887113 /*0x05000409*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the NonParametericBaseFeatures collection object. This collection provides access to existing NonParametericBaseFeature objects and provides functionality to create new NonParametericBaseFeature objects.</summary>
  [DispId(83887123)]
  NonParametricBaseFeatures NonParametricBaseFeatures { [DispId(83887123), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the RectangularPatternFeatures collection object. This collection provides access to existing RectangularPatternFeature objects and provides functionality to create new RectangularPatternFeature objects.</summary>
  [DispId(83887114 /*0x0500040A*/)]
  RectangularPatternFeatures RectangularPatternFeatures { [DispId(83887114 /*0x0500040A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the collection object that besides listing out the subset of part features that are SketchDrivenPatterns, allows the creations of new SketchDrivenPatterns.</summary>
  [DispId(83887155)]
  SketchDrivenPatternFeatures SketchDrivenPatternFeatures { [DispId(83887155), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ReplaceFaceFeatures collection object. This collection provides access to existing ReplaceFaceFeature objects.</summary>
  [DispId(83887128)]
  ReplaceFaceFeatures ReplaceFaceFeatures { [DispId(83887128), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the RevolveFeatures collection object. This collection provides access to existing RevolveFeature objects and provides functionality to create new RevolveFeature objects.</summary>
  [DispId(83887115 /*0x0500040B*/)]
  RevolveFeatures RevolveFeatures { [DispId(83887115 /*0x0500040B*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the RibFeatures collection object. This collection provides access to existing RibFeature objects.</summary>
  [DispId(83887116 /*0x0500040C*/)]
  RibFeatures RibFeatures { [DispId(83887116 /*0x0500040C*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the collection object that lists the subset of part features that are RuledSurfaceFeatures.</summary>
  [DispId(83887154)]
  RuledSurfaceFeatures RuledSurfaceFeatures { [DispId(83887154), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ShellFeatures collection object. This collection provides access to existing ShellFeature objects.</summary>
  [DispId(83887117 /*0x0500040D*/)]
  ShellFeatures ShellFeatures { [DispId(83887117 /*0x0500040D*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the SplitFeatures collection object. This collection provides access to existing SplitFeature objects.</summary>
  [DispId(83887118 /*0x0500040E*/)]
  SplitFeatures SplitFeatures { [DispId(83887118 /*0x0500040E*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the SweepFeatures collection object. This collection provides access to existing SweepFeature objects and provides functionality to create new SweepFeature objects.</summary>
  [DispId(83887119 /*0x0500040F*/)]
  SweepFeatures SweepFeatures { [DispId(83887119 /*0x0500040F*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ThickenFeatures collection object. This collection provides access to existing ThickenFeature objects.</summary>
  [DispId(83887129)]
  ThickenFeatures ThickenFeatures { [DispId(83887129), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ThreadFeatures collection object. This collection provides access to existing ThreadFeature objects and provides functionality to create new ThreadFeature objects.</summary>
  [DispId(83887120 /*0x05000410*/)]
  ThreadFeatures ThreadFeatures { [DispId(83887120 /*0x05000410*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ReferenceFeatures collection object.</summary>
  [DispId(83887122)]
  ReferenceFeatures ReferenceFeatures { [DispId(83887122), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that creates a path used to define the shape of several part features such as sweep, rectangular pattern, split, etc. All other 2D and 3D curves that are connected to the input curve are obtained and used to create a Path object. The new Path is returned.</summary>
  /// <param name="SketchCurve">
  ///     <summary>Input sketch (planar or 3D) entity. This can be any entity that is part of the desired path. All curves that are end point connected will be found and used to create the path.</summary>
  /// </param>
  /// <returns />
  [DispId(83887130)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Path CreatePath([MarshalAs(UnmanagedType.IDispatch), In] object SketchCurve);

  /// <summary>Method that creates a path used to define the shape of several part features such as sweep, rectangular pattern, split, etc. The new path is returned. This method will fail if the input curves are not connected end-to-end.</summary>
  /// <param name="SketchCurves">
  ///     <summary>Input (planar or 3D) sketch entities. These are entities that are part of the desired path. The input curves must form a contiguous set.</summary>
  /// </param>
  /// <returns />
  [DispId(83887131)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Path CreateSpecifiedPath([MarshalAs(UnmanagedType.Interface), In] ObjectCollection SketchCurves);

  /// <summary>Property that returns the MoveFaceFeatures collection object.</summary>
  [DispId(83887133)]
  MoveFaceFeatures MoveFaceFeatures { [DispId(83887133), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the SculptFeatures collection object. This collection provides access to existing SculptFeature objects and provides functionality to create new SculptFeature objects.</summary>
  [DispId(83887134)]
  SculptFeatures SculptFeatures { [DispId(83887134), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the TrimFeatures collection object. This collection provides access to existing TrimFeature objects and provides functionality to create new TrimFeature objects.</summary>
  [DispId(83887135)]
  TrimFeatures TrimFeatures { [DispId(83887135), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ExtendFeatures collection object. This collection provides access to existing ExtendFeature objects and provides functionality to create new ExtendFeature objects.</summary>
  [DispId(83887136 /*0x05000420*/)]
  ExtendFeatures ExtendFeatures { [DispId(83887136 /*0x05000420*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property returning the client features collection object.</summary>
  [DispId(83887137)]
  ClientFeatures ClientFeatures { [DispId(83887137), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the collection object that besides listing out the subset of part features that are BendPartFeatures, allows the creations of BendPartFeatures.</summary>
  [DispId(83887138)]
  BendPartFeatures BendPartFeatures { [DispId(83887138), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the iFeatures collection object.</summary>
  [DispId(83887139)]
  iFeatures iFeatures { [DispId(83887139), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the CombineFeatures collection object.</summary>
  [DispId(83887140)]
  CombineFeatures CombineFeatures { [DispId(83887140), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the collection object that besides listing out the subset of part features that are Moves, allows the creations of new Moves.</summary>
  [DispId(83887141)]
  MoveFeatures MoveFeatures { [DispId(83887141), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the collection object that lists the subset of part features that are BossFeatures.</summary>
  [DispId(83887142)]
  BossFeatures BossFeatures { [DispId(83887142), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the collection object that lists the subset of part features that are GrillFeatures.</summary>
  [DispId(83887143)]
  GrillFeatures GrillFeatures { [DispId(83887143), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the collection object that lists the subset of part features that are LipFeatures.</summary>
  [DispId(83887144)]
  LipFeatures LipFeatures { [DispId(83887144), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the collection object that lists the subset of part features that are RestFeatures.</summary>
  [DispId(83887145)]
  RestFeatures RestFeatures { [DispId(83887145), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the collection object that lists the subset of part features that are RuleFilletFeatures.</summary>
  [DispId(83887146)]
  RuleFilletFeatures RuleFilletFeatures { [DispId(83887146), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the collection object that lists the subset of part features that are SnapFitFeatures.</summary>
  [DispId(83887147)]
  SnapFitFeatures SnapFitFeatures { [DispId(83887147), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the collection object that lists the subset of part features that are UnwrapFeatures.</summary>
  [DispId(83887156)]
  UnwrapFeatures UnwrapFeatures { [DispId(83887156), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83887148)]
  CoreCavityFeatures CoreCavityFeatures { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83887148), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the AliasFrreeformFeatures collection object.</summary>
  [DispId(83887149)]
  AliasFreeformFeatures AliasFreeformFeatures { [DispId(83887149), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83887150)]
  MidSurfaceFeatures MidSurfaceFeatures { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83887150), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83887151)]
  FaceOffsetFeatures FaceOffsetFeatures { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83887151), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the collection object that lists the subset of part features that are MarkFeatures.</summary>
  [DispId(83887157)]
  MarkFeatures MarkFeatures { [DispId(83887157), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the collection object that lists the subset of part features that are FinishFeatures.</summary>
  [DispId(83887158)]
  FinishFeatures FinishFeatures { [DispId(83887158), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the CornerFeatures collection object.</summary>
  [DispId(150995457 /*0x09000201*/)]
  CornerFeatures CornerFeatures { [DispId(150995457 /*0x09000201*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the BendFeatures collection object. This collection provides access to existing BendFeature objects.</summary>
  [DispId(150995458 /*0x09000202*/)]
  BendFeatures BendFeatures { [DispId(150995458 /*0x09000202*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the CutFeatures object.</summary>
  [DispId(150995459 /*0x09000203*/)]
  CutFeatures CutFeatures { [DispId(150995459 /*0x09000203*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the HemFeatures collection object. This collection provides access to existing HemFeature objects.</summary>
  [DispId(150995460 /*0x09000204*/)]
  HemFeatures HemFeatures { [DispId(150995460 /*0x09000204*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the FoldFeatures collection object. This collection provides access to existing FoldFeature objects.</summary>
  [DispId(150995461 /*0x09000205*/)]
  FoldFeatures FoldFeatures { [DispId(150995461 /*0x09000205*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the CornerRoundFeatures collection object.</summary>
  [DispId(150995462 /*0x09000206*/)]
  CornerRoundFeatures CornerRoundFeatures { [DispId(150995462 /*0x09000206*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the CornerChamferFeatures collection object.</summary>
  [DispId(150995463 /*0x09000207*/)]
  CornerChamferFeatures CornerChamferFeatures { [DispId(150995463 /*0x09000207*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the FaceDraftFeatures collection object. This collection provides access to existing FaceFeature objects.</summary>
  [DispId(150995464 /*0x09000208*/)]
  FaceFeatures FaceFeatures { [DispId(150995464 /*0x09000208*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the FlangeFeatures collection object. This collection provides access to existing FlangeFeature objects.</summary>
  [DispId(150995465 /*0x09000209*/)]
  FlangeFeatures FlangeFeatures { [DispId(150995465 /*0x09000209*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the CounterFlangeFeatures collection object.</summary>
  [DispId(150995466 /*0x0900020A*/)]
  ContourFlangeFeatures ContourFlangeFeatures { [DispId(150995466 /*0x0900020A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the PunchToolFeatures collection object.</summary>
  [DispId(150995467 /*0x0900020B*/)]
  PunchToolFeatures PunchToolFeatures { [DispId(150995467 /*0x0900020B*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the RefoldFeatures collection object. This collection provides access to existing RefoldFeature objects and provides functionality to create new RefoldFeature objects.</summary>
  [DispId(150995468 /*0x0900020C*/)]
  RefoldFeatures RefoldFeatures { [DispId(150995468 /*0x0900020C*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the UnfoldFeatures collection object. This collection provides access to existing UnfoldFeature objects and provides functionality to create new UnfoldFeature objects.</summary>
  [DispId(150995469 /*0x0900020D*/)]
  UnfoldFeatures UnfoldFeatures { [DispId(150995469 /*0x0900020D*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the RipFeatures collection object.</summary>
  [DispId(150995470 /*0x0900020E*/)]
  RipFeatures RipFeatures { [DispId(150995470 /*0x0900020E*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ContourRollFeatures Object.</summary>
  [DispId(150995471 /*0x0900020F*/)]
  ContourRollFeatures ContourRollFeatures { [DispId(150995471 /*0x0900020F*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the LoftedFlangeFeatures collection object.</summary>
  [DispId(150995472 /*0x09000210*/)]
  LoftedFlangeFeatures LoftedFlangeFeatures { [DispId(150995472 /*0x09000210*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
