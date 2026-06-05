// Decompiled with JetBrains decompiler
// Type: Inventor.SweepFeatures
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

/// <summary>The SweepFeatures collection object provides access to all of the objects in a component definition and provides methods to create additional SweepFeature objects.</summary>
[Guid("CADFFDB1-11E6-4684-A35E-7EE2064AA46C")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface SweepFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  SweepFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [DispId(83916546)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Path CreatePath([MarshalAs(UnmanagedType.IDispatch), In] object SketchCurve);

  [DispId(83916545)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SweepFeature _Add(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [MarshalAs(UnmanagedType.Interface), In] Path Path,
    [In] PartFeatureOperationEnum Operation,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TaperAngle);

  [DispId(83916547)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SweepFeature AddUsingPath(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [MarshalAs(UnmanagedType.Interface), In] Path SweepPath,
    [In] PartFeatureOperationEnum Operation,
    [In] SweepProfileOrientationEnum ProfileOrientation = SweepProfileOrientationEnum.kNormalToPath,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TaperAngle);

  [DispId(83916548)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SweepFeature AddUsingPathAndGuideRail(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [MarshalAs(UnmanagedType.Interface), In] Path SweepPath,
    [MarshalAs(UnmanagedType.Interface), In] Path GuideRail,
    [In] PartFeatureOperationEnum Operation,
    [In] SweepProfileScalingEnum ProfileScaling = SweepProfileScalingEnum.kXYProfileScaling);

  [DispId(83916549)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SweepFeature AddUsingPathAndGuideSurface(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [MarshalAs(UnmanagedType.Interface), In] Path SweepPath,
    [MarshalAs(UnmanagedType.IDispatch), In] object GuideSurface,
    [In] PartFeatureOperationEnum Operation);

  [DispId(83916552)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SweepFeature AddUsingPathAndSectionTwists(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [MarshalAs(UnmanagedType.Interface), In] Path SweepPath,
    [In] PartFeatureOperationEnum Operation,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection SectionTwistPoints,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection SectionTwistVectors,
    [In] SweepProfileOrientationEnum ProfileOrientation = SweepProfileOrientationEnum.kNormalToPath,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TaperAngle);

  [DispId(83916550)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectsEnumerator GetProfileOrientationAtParam(
    [MarshalAs(UnmanagedType.IDispatch), In] object PathCurve,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector StartProfileOrientation,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector StartProfileNormal,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In] ref double[] Params);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83916551)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.IDispatch)]
  object GetTruePath([MarshalAs(UnmanagedType.IDispatch), In] object PathCurves, [MarshalAs(UnmanagedType.Interface), In] Point TrueStartPoint);

  /// <summary>Method that creates the SweepDefinition object.</summary>
  /// <param name="SweepType">
  ///     <summary>Input SweepTypeEnum indicates which sweep type you will use to create the sweep feature.</summary>
  /// </param>
  /// <param name="Profile">
  ///     <summary>Input Profile object used to define the shape of the sweep.</summary>
  /// </param>
  /// <param name="Path">
  ///     <summary>Input entity that defines the path of the sweep.  Use the CreatePath or CreateSpecifiedPath methods on the PartFeatures object to create a Path.  The path can be a combination of 2D and 3D sketch elements and can be open or closed.</summary>
  /// </param>
  /// <param name="Operation">
  ///     <summary>Input constant that indicates the type of operation to perform.  Valid input is kJoinOperation, kCutOperation, kIntersectOperation, kSurfaceOperation or kNewBodyOperation.</summary>
  /// </param>
  /// <returns />
  [DispId(83916554)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SweepDefinition CreateSweepDefinition(
    [In] SweepTypeEnum SweepType,
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [MarshalAs(UnmanagedType.Interface), In] Path Path,
    [In] PartFeatureOperationEnum Operation);

  /// <summary>Method that creates the SolidSweepDefinition object.</summary>
  /// <param name="ToolBody">
  ///     <summary />
  /// </param>
  /// <param name="Path">
  ///     <summary />
  /// </param>
  /// <param name="Operation">
  ///     <summary />
  /// </param>
  /// <param name="AffectedBodies">
  ///     <summary />
  /// </param>
  /// <param name="KeepToolbody">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(83916555)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SolidSweepDefinition CreateSolidSweepDefinition(
    [MarshalAs(UnmanagedType.Interface), In] SurfaceBody ToolBody,
    [MarshalAs(UnmanagedType.Interface), In] Path Path,
    [In] PartFeatureOperationEnum Operation,
    [MarshalAs(UnmanagedType.Interface)] ObjectCollection AffectedBodies,
    [In] bool KeepToolbody = false);

  /// <summary>Method that creates a new SweepFeature object.</summary>
  /// <param name="Definition">
  ///     <summary>Input SweepDefinition object that defines the input for the sweep feature. An SweepDefinition object can be created using the SweepFeatures.CreateSweepDefinition method. It can also be obtained from an existing SweepFeature object.</summary>
  /// </param>
  /// <returns />
  [DispId(83916553)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SweepFeature Add([MarshalAs(UnmanagedType.Interface), In] SweepDefinition Definition);

  /// <summary>Method that creates a new SweepFeature object based on a surfacebody.</summary>
  /// <param name="Definition">
  ///     <summary>Input SolidSweepDefinition object that defines the input for the sweep feature. An SolidSweepDefinition object can be created using the SweepFeatures.CreateSolidSweepDefinition method. It can also be obtained from an existing SweepFeature object.</summary>
  /// </param>
  /// <returns />
  [DispId(83916556)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SweepFeature AddSolidSweep([MarshalAs(UnmanagedType.Interface), In] SolidSweepDefinition Definition);
}
