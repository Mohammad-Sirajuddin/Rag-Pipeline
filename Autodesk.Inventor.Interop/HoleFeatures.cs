// Decompiled with JetBrains decompiler
// Type: Inventor.HoleFeatures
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

/// <summary>The HoleFeatures object provides access to all of the objects in a component definition and provides methods to create additional HoleFeature objects.</summary>
[Guid("A0DB05CD-57E9-47C9-9D33-E648BB57226A")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface HoleFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  HoleFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83912449)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HoleTapInfo _CreateTapInfo(
    [In] bool Metric,
    [In] bool Internal,
    [In] bool RightHanded,
    [MarshalAs(UnmanagedType.BStr), In] string NominalSizeDescription,
    [MarshalAs(UnmanagedType.BStr), In] string PitchDesignation,
    [MarshalAs(UnmanagedType.BStr), In] string Class,
    [In] ModelDiameterFromThreadEnum DiameterInModel,
    [In] bool FullTapDepth,
    [MarshalAs(UnmanagedType.BStr), In] string ThreadType = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ThreadDepth,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object MajorDiameterMin,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object MajorDiameterMax,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object MinorDiameterMin,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object MinorDiameterMax,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object PitchDiameterMin,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object PitchDiameterMax,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TapDrillDiameter);

  /// <summary>Method that creates a new drilled HoleFeature using distance extents. The new HoleFeature is returned.</summary>
  /// <param name="PlacementDefinition">
  ///     <summary>Object that defines the centerpoint(s) of the hole feature. This object can be one of the following four objects that derive from the HolePlacementDefinition object: SketchHolePlacementDefinition, LinearHolePlacementDefinition, ConcentricHolePlacementDefinition, PointHolePlacementDefinition. These objects can be created using methods provided on this HoleFeatures object. This argument also supports an ObjectCollection of SketchPoints for compatibility with the older version of this method.</summary>
  /// </param>
  /// <param name="DiameterOrTapInfo">
  ///     <summary>Defines either the diameter of the hole or the tap information (using a HoleTapInfo or a TaperedThreadInfo object). In the case of a tapped hole, the tap information defines the diameter of the hole. When the diameter is supplied, this can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="Depth">
  ///     <summary>Input Variant that defines the depth of the hole. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ExtentDirection">
  ///     <summary>Input constant that indicates which side of the sketch plane to extrude toward. Valid input is kPositive or kNegative. kPositive defines the offset direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <param name="FlatBottom">
  ///     <summary>Optional input Boolean that indicates that the bottom of the hole should be flat or pointed. True indicates a flat hole. If False then the BottomTipAngle argument needs to be provided to specify the angle. The default value is True.</summary>
  /// </param>
  /// <param name="BottomTipAngle">
  ///     <summary>Optional input Variant that defines the angle of the tip at the bottom of a hole. This argument is only used when the FlatBottom argument is False. If FlatBottom is false and this argument is not supplied a default value of 118 degrees is assigned. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(83912450)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HoleFeature AddDrilledByDistanceExtent(
    [MarshalAs(UnmanagedType.IDispatch), In] object PlacementDefinition,
    [MarshalAs(UnmanagedType.Struct), In] object DiameterOrTapInfo,
    [MarshalAs(UnmanagedType.Struct), In] object Depth,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [In] bool FlatBottom = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BottomTipAngle);

  /// <summary>Method that creates a new countersink HoleFeature using distance extents. The new HoleFeature is returned.</summary>
  /// <param name="PlacementDefinition">
  ///     <summary>Object that defines the centerpoint(s) of the hole feature. This object can be one of the following four objects that derive from the HolePlacementDefinition object: SketchHolePlacementDefinition, LinearHolePlacementDefinition, ConcentricHolePlacementDefinition, PointHolePlacementDefinition. These objects can be created using methods provided on this HoleFeatures object. This argument also supports an ObjectCollection of SketchPoints for compatibility with the older version of this method.</summary>
  /// </param>
  /// <param name="DiameterOrTapInfo">
  ///     <summary>Defines either the diameter of the hole or the tap information (using a HoleTapInfo or a TaperedThreadInfo object). In the case of a tapped hole, the tap information defines the diameter of the hole. When the diameter is supplied, this can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="Depth">
  ///     <summary>Input Variant that defines the depth of the hole. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ExtentDirection">
  ///     <summary>Input constant that indicates which side of the sketch plane to extrude toward. Valid input is kPositive or kNegative. kPositive defines the offset direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <param name="CSinkDiameter">
  ///     <summary>Input Variant that defines the diameter of the countersink. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="CSinkAngle">
  ///     <summary>Input Variant that defines the angle of the countersink. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <param name="FlatBottom">
  ///     <summary>Optional input Boolean that indicates that the bottom of the hole should be flat or pointed. True indicates a flat hole. If False then the BottomTipAngle argument needs to be provided to specify the angle. The default value is True.</summary>
  /// </param>
  /// <param name="BottomTipAngle">
  ///     <summary>Optional input Variant that defines the angle of the tip at the bottom of a hole. This argument is only used when the FlatBottom argument is False. If FlatBottom is false and this argument is not supplied a default value of 118 degrees is assigned. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(83912451)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HoleFeature AddCSinkByDistanceExtent(
    [MarshalAs(UnmanagedType.IDispatch), In] object PlacementDefinition,
    [MarshalAs(UnmanagedType.Struct), In] object DiameterOrTapInfo,
    [MarshalAs(UnmanagedType.Struct), In] object Depth,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [MarshalAs(UnmanagedType.Struct), In] object CSinkDiameter,
    [MarshalAs(UnmanagedType.Struct), In] object CSinkAngle,
    [In] bool FlatBottom = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BottomTipAngle);

  /// <summary>Method that creates a new counterbore HoleFeature using distance extents. The new HoleFeature is returned.</summary>
  /// <param name="PlacementDefinition">
  ///     <summary>Object that defines the centerpoint(s) of the hole feature. This object can be one of the following four objects that derive from the HolePlacementDefinition object: SketchHolePlacementDefinition, LinearHolePlacementDefinition, ConcentricHolePlacementDefinition, PointHolePlacementDefinition. These objects can be created using methods provided on this HoleFeatures object. This argument also supports an ObjectCollection of SketchPoints for compatibility with the older version of this method.</summary>
  /// </param>
  /// <param name="DiameterOrTapInfo">
  ///     <summary>Defines either the diameter of the hole or the tap information (using a HoleTapInfo object). In the case of a tapped hole, the tap information defines the diameter of the hole. When the diameter is supplied, this can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter.</summary>
  /// </param>
  /// <param name="Depth">
  ///     <summary>Input Variant that defines the depth of the hole. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ExtentDirection">
  ///     <summary>Input constant that indicates which side of the sketch plane to extrude toward. Valid input is kPositive or kNegative. kPositive defines the offset direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <param name="CBoreDiameter">
  ///     <summary>Input Variant that defines the diameter of the counterbore. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="CBoreDepth">
  ///     <summary>Input Variant that defines the depth of the counterbore. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="FlatBottom">
  ///     <summary>Optional input Boolean that indicates that the bottom of the hole should be flat or pointed. True indicates a flat hole. If False then the BottomTipAngle argument needs to be provided to specify the angle. The default value is True.</summary>
  /// </param>
  /// <param name="BottomTipAngle">
  ///     <summary>Optional input Variant that defines the angle of the tip at the bottom of a hole. This argument is only used when the FlatBottom argument is False. If FlatBottom is false and this argument is not supplied a default value of 118 degrees is assigned. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(83912452)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HoleFeature AddCBoreByDistanceExtent(
    [MarshalAs(UnmanagedType.IDispatch), In] object PlacementDefinition,
    [MarshalAs(UnmanagedType.Struct), In] object DiameterOrTapInfo,
    [MarshalAs(UnmanagedType.Struct), In] object Depth,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [MarshalAs(UnmanagedType.Struct), In] object CBoreDiameter,
    [MarshalAs(UnmanagedType.Struct), In] object CBoreDepth,
    [In] bool FlatBottom = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BottomTipAngle);

  /// <summary>Method that creates a new spotface HoleFeature using distance extents. The new HoleFeature is returned.</summary>
  /// <param name="PlacementDefinition">
  ///     <summary>Input Object that defines the centerpoint(s) of the hole feature. This object can be one of the following four objects that derive from the HolePlacementDefinition object: SketchHolePlacementDefinition, LinearHolePlacementDefinition, ConcentricHolePlacementDefinition, PointHolePlacementDefinition. These objects can be created using methods provided on this HoleFeatures object. This argument also supports an ObjectCollection of SketchPoints for compatibility with the older version of this method.</summary>
  /// </param>
  /// <param name="DiameterOrTapInfo">
  ///     <summary>Input Variant that defines either the diameter of the hole or the tap information (using a HoleTapInfo or a TaperedThreadInfo object). In the case of a tapped hole, the tap information defines the diameter of the hole. When the diameter is supplied, this can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter.</summary>
  /// </param>
  /// <param name="Depth">
  ///     <summary>Input Variant that defines the depth of the hole. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ExtentDirection">
  ///     <summary>Input constant that indicates which side of the sketch plane to extrude towards. Valid input is kPositive or kNegative. kPositive defines the offset direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <param name="SpotFaceDiameter">
  ///     <summary>Input Variant that defines the diameter of the spotface. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="SpotFaceDepth">
  ///     <summary>Input Variant that defines the depth of the spotface. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="FlatBottom">
  ///     <summary>Optional input Boolean that indicates that the bottom of the hole should be flat or pointed. True indicates a flat hole. If False then the BottomTipAngle argument needs to be provided to specify the angle. The default value is True.</summary>
  /// </param>
  /// <param name="BottomTipAngle">
  ///     <summary>Optional input Variant that defines the angle of the tip at the bottom of a hole. This argument is only used when the FlatBottom argument is False. If FlatBottom is false and this argument is not supplied a default value of 118 degrees is assigned. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(83912465)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HoleFeature AddSpotFaceByDistanceExtent(
    [MarshalAs(UnmanagedType.IDispatch), In] object PlacementDefinition,
    [MarshalAs(UnmanagedType.Struct), In] object DiameterOrTapInfo,
    [MarshalAs(UnmanagedType.Struct), In] object Depth,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [MarshalAs(UnmanagedType.Struct), In] object SpotFaceDiameter,
    [MarshalAs(UnmanagedType.Struct), In] object SpotFaceDepth,
    [In] bool FlatBottom = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BottomTipAngle);

  /// <summary>Method that creates a new drilled HoleFeature using 'to face' extents. The new HoleFeature is returned.</summary>
  /// <param name="PlacementDefinition">
  ///     <summary>Object that defines the centerpoint(s) of the hole feature. This object can be one of the following four objects that derive from the HolePlacementDefinition object: SketchHolePlacementDefinition, LinearHolePlacementDefinition, ConcentricHolePlacementDefinition, PointHolePlacementDefinition. These objects can be created using methods provided on this HoleFeatures object. This argument also supports an ObjectCollection of SketchPoints for compatibility with the older version of this method.</summary>
  /// </param>
  /// <param name="DiameterOrTapInfo">
  ///     <summary>Defines either the diameter of the hole or the tap information (using a HoleTapInfo or a TaperedThreadInfo object). In the case of a tapped hole, the tap information defines the diameter of the hole. When the diameter is supplied, this can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ToFace">
  ///     <summary>Input Object that defines the 'to face.' This can be either a or WorkPlane object.</summary>
  /// </param>
  /// <param name="ExtendToFace">
  ///     <summary>Input Boolean that defines whether the 'to face' should be extended to contain the entire hole diameter.</summary>
  /// </param>
  /// <param name="FlatBottom">
  ///     <summary>Optional input Boolean that indicates that the bottom of the hole should be flat or pointed. True indicates a flat hole. If False then the BottomTipAngle argument needs to be provided to specify the angle. The default value is True.</summary>
  /// </param>
  /// <param name="BottomTipAngle">
  ///     <summary>Optional input Variant that defines the angle of the tip at the bottom of a hole. This argument is only used when the FlatBottom argument is False. If FlatBottom is false and this argument is not supplied a default value of 118 degrees is assigned. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(83912453)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HoleFeature AddDrilledByToFaceExtent(
    [MarshalAs(UnmanagedType.IDispatch), In] object PlacementDefinition,
    [MarshalAs(UnmanagedType.Struct), In] object DiameterOrTapInfo,
    [MarshalAs(UnmanagedType.IDispatch), In] object ToFace,
    [In] bool ExtendToFace,
    [In] bool FlatBottom = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BottomTipAngle);

  /// <summary>Method that creates a new countersink HoleFeature using 'to face' extents. The new HoleFeature is returned.</summary>
  /// <param name="PlacementDefinition">
  ///     <summary>Object that defines the centerpoint(s) of the hole feature. This object can be one of the following four objects that derive from the HolePlacementDefinition object: SketchHolePlacementDefinition, LinearHolePlacementDefinition, ConcentricHolePlacementDefinition, PointHolePlacementDefinition. These objects can be created using methods provided on this HoleFeatures object. This argument also supports an ObjectCollection of SketchPoints for compatibility with the older version of this method.</summary>
  /// </param>
  /// <param name="DiameterOrTapInfo">
  ///     <summary>Defines either the diameter of the hole or the tap information (using a HoleTapInfo or a TaperedThreadInfo object). In the case of a tapped hole, the tap information defines the diameter of the hole. When the diameter is supplied, this can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ToFace">
  ///     <summary>Input Object that defines the 'to face.' This can be either a or WorkPlane object.</summary>
  /// </param>
  /// <param name="ExtendToFace">
  ///     <summary>Input Boolean that defines whether the 'to face' should be extended to contain the extents of the hole.</summary>
  /// </param>
  /// <param name="CSinkDiameter">
  ///     <summary>Input Variant that defines the diameter of the countersink. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="CSinkAngle">
  ///     <summary>Input Variant that defines the angle of the countersink. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <param name="FlatBottom">
  ///     <summary>Optional input Boolean that indicates that the bottom of the hole should be flat or pointed. True indicates a flat hole. If False then the BottomTipAngle argument needs to be provided to specify the angle. The default value is True.</summary>
  /// </param>
  /// <param name="BottomTipAngle">
  ///     <summary>Optional input Variant that defines the angle of the tip at the bottom of a hole. This argument is only used when the FlatBottom argument is False. If FlatBottom is false and this argument is not supplied a default value of 118 degrees is assigned. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(83912454)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HoleFeature AddCSinkByToFaceExtent(
    [MarshalAs(UnmanagedType.IDispatch), In] object PlacementDefinition,
    [MarshalAs(UnmanagedType.Struct), In] object DiameterOrTapInfo,
    [MarshalAs(UnmanagedType.IDispatch), In] object ToFace,
    [In] bool ExtendToFace,
    [MarshalAs(UnmanagedType.Struct), In] object CSinkDiameter,
    [MarshalAs(UnmanagedType.Struct), In] object CSinkAngle,
    [In] bool FlatBottom = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BottomTipAngle);

  /// <summary>Method that creates a new counterbore HoleFeature using 'to face' extents. The new HoleFeature is returned.</summary>
  /// <param name="PlacementDefinition">
  ///     <summary>Object that defines the centerpoint(s) of the hole feature. This object can be one of the following four objects that derive from the HolePlacementDefinition object: SketchHolePlacementDefinition, LinearHolePlacementDefinition, ConcentricHolePlacementDefinition, PointHolePlacementDefinition. These objects can be created using methods provided on this HoleFeatures object. This argument also supports an ObjectCollection of SketchPoints for compatibility with the older version of this method.</summary>
  /// </param>
  /// <param name="DiameterOrTapInfo">
  ///     <summary>Defines either the diameter of the hole or the tap information (using a HoleTapInfo object). In the case of a tapped hole, the tap information defines the diameter of the hole. When the diameter is supplied, this can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ToFace">
  ///     <summary>Input Object that defines the 'to face.' This can be either a or WorkPlane object.</summary>
  /// </param>
  /// <param name="ExtendToFace">
  ///     <summary>Input Boolean that defines whether the 'to face' should be extended to contain the extents of the hole.</summary>
  /// </param>
  /// <param name="CBoreDiameter">
  ///     <summary>Input Variant that defines the diameter of the counterbore. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="CBoreDepth">
  ///     <summary>Input Variant that defines the depth of the counterbore. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="FlatBottom">
  ///     <summary>Optional input Boolean that indicates that the bottom of the hole should be flat or pointed. True indicates a flat hole. If False then the BottomTipAngle argument needs to be provided to specify the angle. The default value is True.</summary>
  /// </param>
  /// <param name="BottomTipAngle">
  ///     <summary>Optional input Variant that defines the angle of the tip at the bottom of a hole. This argument is only used when the FlatBottom argument is False. If FlatBottom is false and this argument is not supplied a default value of 118 degrees is assigned. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(83912455)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HoleFeature AddCBoreByToFaceExtent(
    [MarshalAs(UnmanagedType.IDispatch), In] object PlacementDefinition,
    [MarshalAs(UnmanagedType.Struct), In] object DiameterOrTapInfo,
    [MarshalAs(UnmanagedType.IDispatch), In] object ToFace,
    [In] bool ExtendToFace,
    [MarshalAs(UnmanagedType.Struct), In] object CBoreDiameter,
    [MarshalAs(UnmanagedType.Struct), In] object CBoreDepth,
    [In] bool FlatBottom = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BottomTipAngle);

  /// <summary>Method that creates a new spotface HoleFeature using 'to face' extents. The new HoleFeature is returned.</summary>
  /// <param name="PlacementDefinition">
  ///     <summary>Input Object that defines the centerpoint(s) of the hole feature. This object can be one of the following four objects that derive from the HolePlacementDefinition object: SketchHolePlacementDefinition, LinearHolePlacementDefinition, ConcentricHolePlacementDefinition, PointHolePlacementDefinition. These objects can be created using methods provided on this HoleFeatures object. This argument also supports an ObjectCollection of SketchPoints for compatibility with the older version of this method.</summary>
  /// </param>
  /// <param name="DiameterOrTapInfo">
  ///     <summary>Input Variant that defines either the diameter of the hole or the tap information (using a HoleTapInfo or a TaperedThreadInfo object). In the case of a tapped hole, the tap information defines the diameter of the hole. When the diameter is supplied, this can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ToFace">
  ///     <summary>Input Object that defines the 'to face'. This can be either a Face or WorkPlane object.</summary>
  /// </param>
  /// <param name="ExtendToFace">
  ///     <summary>Input Boolean that defines whether the 'to face' should be extended to contain the extents of the hole.</summary>
  /// </param>
  /// <param name="SpotFaceDiameter">
  ///     <summary>Input Variant that defines the diameter of the spotface. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="SpotFaceDepth">
  ///     <summary>Input Variant that defines the depth of the spotface. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="FlatBottom">
  ///     <summary>Optional input Boolean that indicates that the bottom of the hole should be flat or pointed. True indicates a flat hole. If False then the BottomTipAngle argument needs to be provided to specify the angle. The default value is True.</summary>
  /// </param>
  /// <param name="BottomTipAngle">
  ///     <summary>Optional input Variant that defines the angle of the tip at the bottom of a hole. This argument is only used when the FlatBottom argument is False. If FlatBottom is false and this argument is not supplied a default value of 118 degrees is assigned. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(83912466)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HoleFeature AddSpotFaceByToFaceExtent(
    [MarshalAs(UnmanagedType.IDispatch), In] object PlacementDefinition,
    [MarshalAs(UnmanagedType.Struct), In] object DiameterOrTapInfo,
    [MarshalAs(UnmanagedType.IDispatch), In] object ToFace,
    [In] bool ExtendToFace,
    [MarshalAs(UnmanagedType.Struct), In] object SpotFaceDiameter,
    [MarshalAs(UnmanagedType.Struct), In] object SpotFaceDepth,
    [In] bool FlatBottom = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BottomTipAngle);

  /// <summary>Method that creates a new drilled HoleFeature using 'through all' extents. The new HoleFeature is returned.</summary>
  /// <param name="PlacementDefinition">
  ///     <summary>Object that defines the centerpoint(s) of the hole feature. This object can be one of the following four objects that derive from the HolePlacementDefinition object: SketchHolePlacementDefinition, LinearHolePlacementDefinition, ConcentricHolePlacementDefinition, PointHolePlacementDefinition. These objects can be created using methods provided on this HoleFeatures object. This argument also supports an ObjectCollection of SketchPoints for compatibility with the older version of this method.</summary>
  /// </param>
  /// <param name="DiameterOrTapInfo">
  ///     <summary>Defines either the diameter of the hole or the tap information (using a HoleTapInfo or a TaperedThreadInfo object). In the case of a tapped hole, the tap information defines the diameter of the hole. When the diameter is supplied, this can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ExtentDirection">
  ///     <summary>Input constant that indicates which side of the sketch plane to extrude toward. Valid input is kPositive or kNegative. kPositive defines the offset direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <returns />
  [DispId(83912456)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HoleFeature AddDrilledByThroughAllExtent(
    [MarshalAs(UnmanagedType.IDispatch), In] object PlacementDefinition,
    [MarshalAs(UnmanagedType.Struct), In] object DiameterOrTapInfo,
    [In] PartFeatureExtentDirectionEnum ExtentDirection);

  /// <summary>Method that creates a new counter sink HoleFeature using 'through all' extents. The new HoleFeature is returned.</summary>
  /// <param name="PlacementDefinition">
  ///     <summary>Object that defines the centerpoint(s) of the hole feature. This object can be one of the following four objects that derive from the HolePlacementDefinition object: SketchHolePlacementDefinition, LinearHolePlacementDefinition, ConcentricHolePlacementDefinition, PointHolePlacementDefinition. These objects can be created using methods provided on this HoleFeatures object. This argument also supports an ObjectCollection of SketchPoints for compatibility with the older version of this method.</summary>
  /// </param>
  /// <param name="DiameterOrTapInfo">
  ///     <summary>Defines either the diameter of the hole or the tap information (using a HoleTapInfo or a TaperedThreadInfo object). In the case of a tapped hole, the tap information defines the diameter of the hole. When the diameter is supplied, this can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ExtentDirection">
  ///     <summary>Input constant that indicates which side of the sketch plane to extrude toward. Valid input is kPositive or kNegative. kPositive defines the offset direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <param name="CSinkDiameter">
  ///     <summary>Input Variant that defines the diameter of the countersink. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="CSinkAngle">
  ///     <summary>Input Variant that defines the angle of the countersink. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(83912457)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HoleFeature AddCSinkByThroughAllExtent(
    [MarshalAs(UnmanagedType.IDispatch), In] object PlacementDefinition,
    [MarshalAs(UnmanagedType.Struct), In] object DiameterOrTapInfo,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [MarshalAs(UnmanagedType.Struct), In] object CSinkDiameter,
    [MarshalAs(UnmanagedType.Struct), In] object CSinkAngle);

  /// <summary>Method that creates a new counterbore HoleFeature using 'through all' extents. The new HoleFeature is returned.</summary>
  /// <param name="PlacementDefinition">
  ///     <summary>Object that defines the centerpoint(s) of the hole feature. This object can be one of the following four objects that derive from the HolePlacementDefinition object: SketchHolePlacementDefinition, LinearHolePlacementDefinition, ConcentricHolePlacementDefinition, PointHolePlacementDefinition. These objects can be created using methods provided on this HoleFeatures object. This argument also supports an ObjectCollection of SketchPoints for compatibility with the older version of this method.</summary>
  /// </param>
  /// <param name="DiameterOrTapInfo">
  ///     <summary>Defines either the diameter of the hole or the tap information (using a HoleTapInfo object). In the case of a tapped hole, the tap information defines the diameter of the hole. When the diameter is supplied, this can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ExtentDirection">
  ///     <summary>Input constant that indicates which side of the sketch plane to extrude toward. Valid input is kPositive or kNegative. kPositive defines the offset direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <param name="CBoreDiameter">
  ///     <summary>Input Variant that defines the diameter of the counterbore. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="CBoreDepth">
  ///     <summary>Input Variant that defines the depth of the counterbore. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(83912458)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HoleFeature AddCBoreByThroughAllExtent(
    [MarshalAs(UnmanagedType.IDispatch), In] object PlacementDefinition,
    [MarshalAs(UnmanagedType.Struct), In] object DiameterOrTapInfo,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [MarshalAs(UnmanagedType.Struct), In] object CBoreDiameter,
    [MarshalAs(UnmanagedType.Struct), In] object CBoreDepth);

  /// <summary>Method that creates a new spotface HoleFeature using 'through all' extents. The new HoleFeature is returned.</summary>
  /// <param name="PlacementDefinition">
  ///     <summary>Input Object that defines the centerpoint(s) of the hole feature. This object can be one of the following four objects that derive from the HolePlacementDefinition object: SketchHolePlacementDefinition, LinearHolePlacementDefinition, ConcentricHolePlacementDefinition, PointHolePlacementDefinition. These objects can be created using methods provided on this HoleFeatures object. This argument also supports an ObjectCollection of SketchPoints for compatibility with the older version of this method.</summary>
  /// </param>
  /// <param name="DiameterOrTapInfo">
  ///     <summary>Input Variant that defines either the diameter of the hole or the tap information (using a HoleTapInfo or a TaperedThreadInfo object). In the case of a tapped hole, the tap information defines the diameter of the hole. When the diameter is supplied, this can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ExtentDirection">
  ///     <summary>Input constant that indicates which side of the sketch plane to extrude towards. Valid input is kPositive or kNegative. kPositive defines the offset direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <param name="SpotFaceDiameter">
  ///     <summary>Input Variant that defines the diameter of the spotface. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="SpotFaceDepth">
  ///     <summary>Input Variant that defines the depth of the spotface. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(83912467)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HoleFeature AddSpotFaceByThroughAllExtent(
    [MarshalAs(UnmanagedType.IDispatch), In] object PlacementDefinition,
    [MarshalAs(UnmanagedType.Struct), In] object DiameterOrTapInfo,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [MarshalAs(UnmanagedType.Struct), In] object SpotFaceDiameter,
    [MarshalAs(UnmanagedType.Struct), In] object SpotFaceDepth);

  /// <summary>Method that creates a new HoleTapInfo object that can be used in creating threads for Hole features. See the Thread.xls file that is delivered with Autodesk Inventor for examples of valid input for these arguments.</summary>
  /// <param name="RightHanded">
  ///     <summary>Input Boolean that indicates if the thread is right or left-handed thread. A value of True indicates a right-handed thread.</summary>
  /// </param>
  /// <param name="ThreadType">
  ///     <summary>Input String that specifies the sheet in the Thread.xls that this thread information should be validated within. Each sheet within the Excel document is typically used for different thread types. The string is the name of the sheet. For example "ANSI Unified Screw Threads" or "ANSI Metric M Profile" are valid for English versions of Autodesk Inventor.</summary>
  /// </param>
  /// <param name="ThreadDesignation">
  ///     <summary>Input String that contains the thread designation. This is input as the full thread designation that will be used in a drawing for the thread callout. The nominal size and pitch information are extracted from the designation. For example valid inch thread designations are '10-24 UNC' and '7/16-20 UNF'. Examples of valid metric designations are 'M16x1.5' and 'M55x1.5'.</summary>
  /// </param>
  /// <param name="Class">
  ///     <summary>Input String that defines the thread class. For example a valid class for an inch internal thread is 2B. A valid class for a metric external thread is 6g.</summary>
  /// </param>
  /// <param name="FullTapDepth">
  ///     <summary>Input Boolean that indicates if the thread extends the full length of the hole or not. A value of True indicates the thread goes the full extent of the hole.</summary>
  /// </param>
  /// <param name="ThreadDepth">
  ///     <summary>Optional input Variant that defines the thread depth. This is only applicable when the FullDepth argument is False, otherwise this argument is ignored. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(83912459)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HoleTapInfo CreateTapInfo(
    [In] bool RightHanded,
    [MarshalAs(UnmanagedType.BStr), In] string ThreadType,
    [MarshalAs(UnmanagedType.BStr), In] string ThreadDesignation,
    [MarshalAs(UnmanagedType.BStr), In] string Class,
    [In] bool FullTapDepth,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ThreadDepth);

  /// <summary>Method that creates a new TaperedThreadInfo object that can be used in creating HoleFeature objects. See the Thread.xls file that is delivered with Inventor for examples of valid input for these arguments. The spreadsheet columns match one for one with these arguments.</summary>
  /// <param name="RightHanded">
  ///     <summary>Input Boolean that indicates if the thread is right or left-handed thread. A value of True indicates a right-handed thread.</summary>
  /// </param>
  /// <param name="ThreadType">
  ///     <summary>Input String that specifies the thread type. The thread type is the name of the sheet in the Thread.xls file that is used by the Thread command to define valid thread definitions.</summary>
  /// </param>
  /// <param name="ThreadDesignation">
  ///     <summary>Input String that contains the thread designation. This is input as the full thread designation that will be used in a drawing for the thread callout. The nominal size information is extracted from the designation.</summary>
  /// </param>
  /// <returns />
  [DispId(83912460)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TaperedThreadInfo CreateTaperedTapInfo(
    [In] bool RightHanded,
    [MarshalAs(UnmanagedType.BStr), In] string ThreadType,
    [MarshalAs(UnmanagedType.BStr), In] string ThreadDesignation);

  /// <summary>Method that creates a new SketchHolePlacementDefinition object that can be used for defining the placement of Hole features using sketch points.</summary>
  /// <param name="HoleCenterPoints">
  ///     <summary>ObjectCollection object that contains the SketchPoint objects that will be used to define the centers of the holes. All of the SketchPoint objects used as input must be within the same sketch.</summary>
  /// </param>
  /// <returns />
  [DispId(83912461)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchHolePlacementDefinition CreateSketchPlacementDefinition([MarshalAs(UnmanagedType.Interface), In] ObjectCollection HoleCenterPoints);

  /// <summary>Method that creates a new LinearHolePlacementDefinition object that can be used for defining the placement of Hole features with respect to two linear edges.</summary>
  /// <param name="Plane">
  ///     <summary>Object that indicates the plane on which to place the hole feature. Valid inputs are Face and WorkPlane objects. The input Face object needs to be planar else an error will occur.</summary>
  /// </param>
  /// <param name="ReferenceEntityOne">
  ///     <summary>Object that specifies the first entity referenced for dimensioning the placement of the hole. The only valid input is an Edge object and it needs to be linear. An error will occur if the entity is perpendicular to the plane of the input face.</summary>
  /// </param>
  /// <param name="DistanceOne">
  ///     <summary>Specifies the distance of the hole center from the first reference entity. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ReferenceEntityTwo">
  ///     <summary>Object that specifies the second entity referenced for dimensioning the placement of the hole. The only valid input is an Edge object and it needs to be linear. An error will occur if the entity is perpendicular to the plane of the input face. An error will also occur if the entity is parallel to the first reference entity.</summary>
  /// </param>
  /// <param name="DistanceTwo">
  ///     <summary>Specifies the distance of the hole center from the second reference entity. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="BiasPoint">
  ///     <summary>Object that specifies a point to be used as a bias point. This can simply be the location where the hole needs to be placed and is equivalent to the pick point when creating a hole feature with the linear placement option through the user interface. The true location is decided by the DistanceOne and DistanceTwo arguments. The point must lie on the infinite plane defined by the Plane argument input, else an error will occur.</summary>
  /// </param>
  /// <returns />
  [DispId(83912462)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  LinearHolePlacementDefinition CreateLinearPlacementDefinition(
    [MarshalAs(UnmanagedType.IDispatch), In] object Plane,
    [MarshalAs(UnmanagedType.IDispatch), In] object ReferenceEntityOne,
    [MarshalAs(UnmanagedType.Struct), In] object DistanceOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object ReferenceEntityTwo,
    [MarshalAs(UnmanagedType.Struct), In] object DistanceTwo,
    [MarshalAs(UnmanagedType.Interface), In] Point BiasPoint);

  /// <summary>Method that creates a new ConcentricHolePlacementDefinition object that can be used for defining the placement of Hole features concentric with a circular edge or a cylindrical face.</summary>
  /// <param name="Plane">
  ///     <summary>Object that indicates the plane on which to place the hole feature. This can be either a Face or a WorkPlane object. An error will occur if the input Face object is non-planar.</summary>
  /// </param>
  /// <param name="ConcentricReference">
  ///     <summary>Object that specifies the reference for the placement of the hole center. This can either be a circular Edge or a cylindrical Face. If a circular edge is specified, it must lie on a plane parallel to the plane of the input Plane object. If a cylindrical face is specified, its axis must be perpendicular to the plane of the input Plane object.</summary>
  /// </param>
  /// <returns />
  [DispId(83912463)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ConcentricHolePlacementDefinition CreateConcentricPlacementDefinition(
    [MarshalAs(UnmanagedType.IDispatch), In] object Plane,
    [MarshalAs(UnmanagedType.IDispatch), In] object ConcentricReference);

  /// <summary>Method that creates a new PointHolePlacementDefinition object that can be used for defining the placement of Hole features coincident with a work point and positioned with respect to an axis, edge or work plane.</summary>
  /// <param name="Point">
  ///     <summary>Object that specifies the point to set as the hole center. The only valid input is a WorkPoint.</summary>
  /// </param>
  /// <param name="Direction">
  ///     <summary>Object that specifies the direction of the hole axis. This can be a planar Face object or a WorkPlane object with which the axis of the hole is perpendicular, or an Edge or WorkAxis object with which the axis of the hole is parallel.</summary>
  /// </param>
  /// <returns />
  [DispId(83912464)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PointHolePlacementDefinition CreatePointPlacementDefinition([MarshalAs(UnmanagedType.IDispatch), In] object Point, [MarshalAs(UnmanagedType.IDispatch), In] object Direction);

  /// <summary>Creates a new ClearanceInfo object.</summary>
  /// <param name="FastenerStandard">
  ///     <summary>Input String value that specifies the fastener standard. The standard is the name of the sheet in the Clearance.xls file that is used to define the clearance info.</summary>
  /// </param>
  /// <param name="FastenerType">
  ///     <summary>Input String value that specifies the fastener type.</summary>
  /// </param>
  /// <param name="FastenerSize">
  ///     <summary>Input String value that specifies the fastener size.</summary>
  /// </param>
  /// <param name="FastenerFitType">
  ///     <summary>Optinal input FastenerFitTypeEnum value that specifies the fastener fit type. If not provided the default kNormalFitType will be used.</summary>
  /// </param>
  /// <returns />
  [DispId(83912468)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HoleClearanceInfo CreateClearanceInfo(
    [MarshalAs(UnmanagedType.BStr), In] string FastenerStandard,
    [MarshalAs(UnmanagedType.BStr), In] string FastenerType,
    [MarshalAs(UnmanagedType.BStr), In] string FastenerSize,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object FastenerFitType);
}
