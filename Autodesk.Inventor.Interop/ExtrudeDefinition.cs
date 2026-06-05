// Decompiled with JetBrains decompiler
// Type: Inventor.ExtrudeDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>ExtrudeDefinition Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("3098A39F-CCD6-4163-8ADC-2E9504F3E00C")]
[ComImport]
public interface ExtrudeDefinition
{
  /// <summary>Read-write property that gets and sets the collection of bodies affected by this feature.&amp;nbsp;If this property is not set for multi-body parts, the default solid body is used as the affected body.&amp;nbsp;This property applies only to features in a part.</summary>
  [DispId(84014081)]
  ObjectCollection AffectedBodies { [DispId(84014081), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84014081), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the collection of occurrences that should participate in this feature.&amp;nbsp;If this property is not set, all possible occurrences will participate.&amp;nbsp;This property applies only to features in an assembly.</summary>
  [DispId(84014082)]
  ObjectCollection AffectedOccurrences { [DispId(84014082), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84014082), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Read-only property that returns the PartFeatureExtent object that defines how the extent of the feature is defined.&amp;nbsp;The type of extent object returne.</summary>
  [DispId(84014083)]
  PartFeatureExtent Extent { [DispId(84014083), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the PartFeatureExtent object that defines how the second direction extent of the feature is defined.&amp;nbsp;The type of exte.</summary>
  [DispId(84014084)]
  PartFeatureExtent ExtentTwo { [DispId(84014084), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns an enum indicating how the extent of the feature is defined.&amp;nbsp;This indicates the type of object returned by the Extent.</summary>
  [DispId(84014085)]
  PartFeatureExtentEnum ExtentType { [DispId(84014085), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns an enum indicating how the second direction extent of the feature is defined.&amp;nbsp;This indicates the type of object retur.</summary>
  [DispId(84014086)]
  PartFeatureExtentEnum ExtentTwoType { [DispId(84014086), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets whether to automatically place iMates on full circular edges.&amp;nbsp;If set to True, Inventor places the iMates on cl.</summary>
  [DispId(84014087)]
  bool InferiMates { [DispId(84014087), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84014087), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that returns whether extents have been defined in two directions for the extrude.&amp;nbsp;If this property returns True, the ExtentTwoType.</summary>
  [DispId(84014088)]
  bool IsTwoDirectional { [DispId(84014088), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets how open profiles are handled.</summary>
  [DispId(84014089)]
  bool MatchShape { [DispId(84014089), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84014089), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the type of operation used to add the feature to the model.&amp;nbsp;Valid inputs are kNewBodyOperation, kJoinOperation, kCutOperation, kIntersectOperation and kSurfaceOperation.</summary>
  [DispId(84014090)]
  PartFeatureOperationEnum Operation { [DispId(84014090), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84014090), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ExtrudeFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property gets and sets the sketch profile used for the extrude feature.</summary>
  [DispId(84014091)]
  Profile Profile { [DispId(84014091), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84014091), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that provides access to the taper angle of an extrude feature.&amp;nbsp;If not supplied, the feature will be created with a taper angle of.</summary>
  [DispId(84014092)]
  object TaperAngle { [DispId(84014092), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(84014092), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Read-write property that provides access to the second direction taper angle of an asymmetric extrude feature. This property is not applicable and ret.</summary>
  [DispId(84014093)]
  object TaperAngleTwo { [DispId(84014093), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(84014093), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that creates a copy of this ExtrudeDefinition object.&amp;nbsp;The new ExtrudeDefinition object is independent of any feature.&amp;nbsp;It can edited and used as input to edit an existing feature or to create a new Extrude feature.</summary>
  /// <returns />
  [DispId(84014094)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ExtrudeDefinition Copy();

  /// <summary>Method that changes the extents to be “distance” extents.&amp;nbsp;If this method is called on an asymmetric extrude, the second direction extent is removed.&amp;nbsp;To change extent values, use the properties on the object returned by the Extent property.</summary>
  /// <param name="Distance">
  ///     <summary>Input Variant that defines the length of the extrusion.  This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ExtentDirection">
  ///     <summary>Input constant that indicates which side of the sketch plane to extrude towards.  Valid input is kPositiveExtentDirection, kNegativeExtentDirection, or kSymmetricExtentDirection.  kPositiveExtentDirection defines the offset direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <returns />
  [DispId(84014095)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetDistanceExtent([MarshalAs(UnmanagedType.Struct), In] object Distance, [In] PartFeatureExtentDirectionEnum ExtentDirection);

  /// <summary>Method that sets the second direction extent to be “distance” extents.&amp;nbsp;This method returns an error if the first extent type is not distance extent.</summary>
  /// <param name="Distance">
  ///     <summary>Input Variant that defines the length of the extrusion in the other direction for an asymmetric extrude.  This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(84014096)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetDistanceExtentTwo([MarshalAs(UnmanagedType.Struct), In] object Distance);

  /// <summary>Method that changes the extents to be “from and to face” extents.</summary>
  /// <param name="FromFace">
  ///     <summary>Input Object that defines the “from face”.  This can be either a Face or WorkPlane object.</summary>
  /// </param>
  /// <param name="ExtendFromFace">
  ///     <summary>Input Boolean that defines whether the “from face” should be extended to contain the extents of the profile.</summary>
  /// </param>
  /// <param name="ToFace">
  ///     <summary>Input Object that defines the “to face”.  This can be either a Face or WorkPlane object.</summary>
  /// </param>
  /// <param name="ExtendToFace">
  ///     <summary>Input Boolean that defines whether the “to face” should be extended to contain the extents of the profile.</summary>
  /// </param>
  /// <returns />
  [DispId(84014097)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetFromToExtent([MarshalAs(UnmanagedType.IDispatch), In] object FromFace, [In] bool ExtendFromFace, [MarshalAs(UnmanagedType.IDispatch), In] object ToFace, [In] bool ExtendToFace);

  /// <summary>Method that changes the extents to be “through all” extents.</summary>
  /// <param name="ExtentDirection">
  ///     <summary>Input constant that indicates which side of the sketch plane to extrude towards.  Valid input is kPositiveExtentDirection, kNegativeExtentDirection, or kSymmetricExtentDirection.  kPositiveExtentDirection defines the offset direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <returns />
  [DispId(84014098)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetThroughAllExtent([In] PartFeatureExtentDirectionEnum ExtentDirection);

  /// <summary>Method that changes the extents to be “to entity” extents.</summary>
  /// <param name="ToEntity">
  ///                 <summary>Input Object that defines the “to entity”.
  /// This can be one of the following types:
  /// Planar entity: Face or WorkPlane object.
  /// Point entity: Vertex, SketchPoint, SketchPoint3D, WorkPoint or Edge object.
  /// 
  /// If an Edge object is specified, only its mid-point will be used as input. If other points (e.g. start point or end point) of the edge need to be used as input, they have to be specified using the corresponding Vertex object.</summary>
  ///             </param>
  /// <param name="ExtendToFace">
  ///                 <summary>Optional Input Boolean that defines whether the plane defined by the “to entity” should be extended to contain the extents of the profile.
  /// This argument is applicable only if the ToEntity argument is a Face. If no value is explicitly specified, a default value of False will be assumed.
  /// If the ToEntity argument is not a Face, this argument will be ignored.</summary>
  ///             </param>
  /// <returns />
  [DispId(84014099)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToExtent([MarshalAs(UnmanagedType.IDispatch), In] object ToEntity, [In] bool ExtendToFace = false);

  /// <summary>Method that changes the extents to be “to next face” extents.</summary>
  /// <param name="ExtentDirection">
  ///     <summary>Input constant that indicates which side of the sketch plane to extrude towards.  Valid input is kPositiveExtentDirection or kNegativeExtentDirection.  kPositiveExtentDirection defines the offset direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <param name="Terminator">
  ///     <summary>Input SurfaceBody object that specifies the solid or the surface on which to terminate the extrude.</summary>
  /// </param>
  /// <returns />
  [DispId(84014100)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToNextExtent([In] PartFeatureExtentDirectionEnum ExtentDirection, [MarshalAs(UnmanagedType.Interface), In] SurfaceBody Terminator);

  /// <summary>Method that changes the extents to be “Distance From Face” extents.</summary>
  /// <param name="FromFace">
  ///     <summary>Input object that indicates from which to do the offset extrusion. This can be a Face or WorkPlane object.</summary>
  /// </param>
  /// <param name="ExtendFromFace">
  ///     <summary>Input Boolean that defines whether the “from face” should be extended to contain the extents of the profile.</summary>
  /// </param>
  /// <param name="ExtentDirection">
  ///     <summary>Input PartFeatureExtentDirectionEnum that defines the distance direction of the feature.  Valid input is kPositiveExtentDirection, kNegativeExtentDirection, or kSymmetricExtentDirection. kPositiveExtentDirection defines the offset direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <param name="Distance">
  ///     <summary>Input Variant that defines the length of the extrusion.  This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="IsTwoDirectional">
  ///     <summary>Optional input Boolean that indicates if the extents have been defined in two directions for the extrusion. This is ignored if the ExtentDirection is set to kSymmetricExtentDirection. This defaults to False if not specified.</summary>
  /// </param>
  /// <param name="DistanceTwo">
  ///     <summary>Optional input Variant that defines the length of the extrusion in the other direction for an asymmetric extrude. This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document. This is ignored if the IsTwoDirectional is set to False, otherwise this is required to specify the distance for the extrusion in the other direction for an asymmetric extrude.</summary>
  /// </param>
  /// <returns />
  [DispId(84014101)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetDistanceFromFaceExtent(
    [MarshalAs(UnmanagedType.IDispatch), In] object FromFace,
    [In] bool ExtendFromFace,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [MarshalAs(UnmanagedType.Struct), In] object Distance,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object IsTwoDirectional,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DistanceTwo);
}
