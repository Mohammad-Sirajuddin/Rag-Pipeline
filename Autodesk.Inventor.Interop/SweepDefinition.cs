// Decompiled with JetBrains decompiler
// Type: Inventor.SweepDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The SweepDefinition object is the base class that defines the variables for sweep features.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("938C8A20-C60B-47C8-A9F4-CDAA7CE06095")]
[ComImport]
public interface SweepDefinition
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent SweepFeature of the definition.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  SweepFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets the collection of bodies affected by this feature.&amp;nbsp;If this property is not set for multi-body parts, the default solid body is used as the affected body.&amp;nbsp;This property applies only to features in a part.</summary>
  [DispId(83973634)]
  ObjectCollection AffectedBodies { [DispId(83973634), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83973634), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the collection of occurrences that should participate in this feature.&amp;nbsp;If this property is not set, all possible occurrences will participate.&amp;nbsp;This property applies only to features in an assembly.</summary>
  [DispId(83973635)]
  ObjectCollection AffectedOccurrences { [DispId(83973635), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83973635), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Method that creates a copy of this SweepDefinition object.&amp;nbsp;The new SweepDefinition object is independent of any feature.&amp;nbsp;It can edited and used as input to edit an existing feature or to create a new Sweep feature.</summary>
  /// <returns />
  [DispId(83973636)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SweepDefinition Copy();

  /// <summary>Method that gets the twisted sweep sections and the twist conditions at these sections. This method is applicable when the SweepType is kPathAndSectionTwistSweepType.</summary>
  /// <param name="SectionTwistPoints">
  ///     <summary>Output ObjectCollection that contains the points along the sweep path at which the sweep twists have been specified. The sweep path points define the positions of the sweep cross-sections at which the twists have been specified. Since the sweep feature is created by sweeping a profile cross-section along a sweep path, the twist of the sweep can theoretically be controlled at all points along the sweep path. But for practical purposes, the creation of a twisted sweep feature is limited to sweep features that are swept along a spline path and the twist can only be specified for cross-sections at fit points of the spline path. Since the sweep feature can only be twisted at fit points of the spline that defines the sweep path, the objects returned in the collection will correspond to those fit points at which the twists have been specified. The objects returned in the collection will be either SketchPoint objects that correspond to one of the fit points of the sweep path if it is a 2D spline or SketchPoint3D objects that correspond to one of the fit points of the sweep path if it is a 3D spline. Since this argument together with the SectionTwistVectors argument defines the twist conditions at the cross-sections of the sweep at which the twists have been specified, the order of the sweep path points in the collection returned by this argument will correspond to the order of the twist unit-vectors in the collection returned by the SectionTwistVectors argument. Therefore, if a particular item number in the collection returned by this argument corresponds to a particular sweep path point at which the sweep section has been twisted, the same item number in the collection returned by the SectionTwistVectors argument will correspond to the twist vector for that sweep section. For example, if a twist condition has been applied for the sweep cross-section at the first fit point of the sweep path and if the first item in the collection returned by this argument is the first fit point of the sweep path, then the first item in the collection returned by the SectionTwistVectors argument will be the twist vector for the cross-section at the first fit point of the sweep path. If no twist conditions have been specified for any of the sweep sections, then this argument will return Nothing.</summary>
  /// </param>
  /// <param name="SectionTwistVectors">
  ///     <summary>Output ObjectCollection object that contains the unit-vectors that define the twists for the sweep sections. The sweep twist vectors define the twists for the sweep cross-sections returned in the SectionTwistPoints argument. The twist vectors are unit-vectors specified in the model space coordinate system. Also, each vector lies on the plane of the sweep cross-section for which it defines the twist. The objects returned in the collection will be UnitVector objects that specify the twist vector directions for the sweep sections. Since this argument together with the SectionTwistPoints argument defines the twist conditions at the cross-sections of the sweep at which the twists have been specified, the order of the twist unit-vectors in the collection returned by this argument will correspond to the order of the sweep path points in the collection returned by the SectionTwistPoints argument. Therefore, if a particular item number in the collection returned by the SectionTwistPoints argument corresponds to a particular sweep path point at which the sweep section has been twisted, the same item number in the collection returned by this argument will correspond to the twist vector for that sweep section. For example, if a twist condition has been applied for the sweep cross-section at the first fit point of the sweep path and if the first item in the collection returned by the SectionTwistPoints argument is the first fit point of the sweep path, then the first item in the collection returned by this argument will be the twist vector for the cross-section at the first fit point of the sweep path.</summary>
  /// </param>
  /// <returns />
  [DispId(83973638)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetSectionTwists(
    [MarshalAs(UnmanagedType.Interface)] out ObjectCollection SectionTwistPoints,
    [MarshalAs(UnmanagedType.Interface)] out ObjectCollection SectionTwistVectors);

  /// <summary>Method that sets the twisted sweep sections and the twist conditions at these sections. This method is applicable when the SweepType is kPathAndSectionTwistSweepType.</summary>
  /// <param name="SectionTwistPoints">
  ///                 <summary>Input ObjectCollection that contains the points along the sweep path at which the sweep twists need to be specified. The sweep path points define the positions of the sweep cross-sections at which the twists need to be specified. Since the sweep feature is created by sweeping a profile cross-section along a sweep path, the twist of the sweep can theoretically be controlled at all points along the sweep path. But for practical purposes, the creation of a twisted sweep feature will be limited to sweep features that are swept along a spline path and the twist can only be specified for cross-sections at fit points of the spline path. Since the sweep feature can only be twisted at fit points of the spline that defines the sweep path, the valid input points are only the fit points of the spline that defines the sweep path. If any of the specified input points are not fit points on the sweep path specified by the Path argument, then setting the twists for the sweep sections will fail. Therefore, the valid input objects can be either SketchPoint objects that correspond to any of the fit points of the sweep path if it is a 2D spline or SketchPoint3D objects that correspond to any of the fit points of the sweep path if it is a 3D spline. Since this argument together with the SectionTwistVectors argument defines the twist conditions at all cross-sections of the sweep at which the twist needs to be specified, valid collection objects need to be specified for both these arguments in order to define twist conditions for the sweep. Also, the following conditions need to be satisfied in order to correctly specify both these arguments:
  /// 
  /// The number of items in the collection specified by this argument must be the same as the number of items in the collection specified by the SectionTwistVectors argument.
  /// The order of the sweep path points in the collection specified by this argument must correspond to the order of the twist unit-vectors in the collection specified by the SectionTwistVectors argument.
  /// Therefore, if a particular item number in the collection specified by this argument corresponds to a particular sweep path point at which the sweep section needs to be twisted, the same item number in the collection specified by the SectionTwistVectors argument should correspond to the twist vector for that sweep section. For example, for a twist condition that needs to be applied for the sweep cross-section at the first fit point of the sweep path, if the first item in the collection specified by this argument is the first fit point of the sweep path, then the first item in the collection specified by the SectionTwistVectors argument must be the twist vector for the cross-section at the first fit point of the sweep path. Setting the twists for the sweep sections will fail for the following cases:
  /// The object collections specified for this argument and the SectionTwistVectors arguments are both empty.
  /// Valid object collections are specified for both this argument and the SectionTwistVectors argument, but any of the sweep path points specified by this argument are not fit points on the sweep path specified by the Path argument. </summary>
  ///             </param>
  /// <param name="SectionTwistVectors">
  ///                 <summary>Input ObjectCollection object that specifies the unit-vectors that define the twists for the sweep sections. The sweep twist vectors define the twists for the sweep cross-sections specified using the SectionTwistPoints argument. The twist vectors are unit-vectors specified in the model space coordinate system. Also, each vector should lie on the plane of the sweep cross-section for which it defines the twist, otherwise, setting the twists for the sweep sections will fail. Therefore, the valid input objects are UnitVector objects that specify the twist vector directions for the sweep sections. Since this argument together with the SectionTwistPoints argument defines the twist conditions at all cross-sections of the sweep at which the twist needs to be specified, valid collection objects need to be specified for both these arguments in order to define twist conditions for the sweep. Also, the following conditions need to be satisfied in order to correctly specify both these arguments:
  /// The number of items in the collection specified by this argument must be the same as the number of items in the collection specified by the SectionTwistPoints argument.
  /// The order of the sweep path points in the collection specified by the SectionTwistPoints argument must correspond to the order of the twist unit-vectors in the collection specified by this argument.
  /// Therefore, if a particular item number in the collection specified by the SectionTwistPoints argument corresponds to a particular sweep path point at which the sweep section needs to be twisted, the same item number in the collection specified by this argument should correspond to the twist vector for that sweep section. For example, for a twist condition that needs to be applied for the sweep cross-section at the first fit point of the sweep path, if the first item in the collection specified by the SectionTwistPoints argument is the first fit point of the sweep path, then the first item in the collection specified by this argument must be the twist vector for the cross-section at the first fit point of the sweep path. Setting the twists for the sweep sections will fail for the following cases: The object collections specified for this argument and the SectionTwistPoints arguments are both empty. Valid object collections are specified for both this argument and the SectionTwistPoints argument, but any of the twist unit-vectors specified by this argument does not lie on the respective sweep cross-section plane for which the unit-vector defines the twist.</summary>
  ///             </param>
  /// <returns />
  [DispId(83973637)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetSectionTwists([MarshalAs(UnmanagedType.Interface), In] ObjectCollection SectionTwistPoints, [MarshalAs(UnmanagedType.Interface), In] ObjectCollection SectionTwistVectors);

  /// <summary>Read-write property that gets and sets the guide rail for the sweep which is the guide curve that controls the scaling and twist of the sweep profile. This property is applicable when the SweepType is kPathAndGuideRailSweepType.</summary>
  [DispId(83973639)]
  Path GuideRail { [DispId(83973639), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83973639), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the guide surface the normal of which controls the twist of the swept profile about the path. This property is applicable when the SweepType is kPathAndGuideSurfaceSweepType.</summary>
  [DispId(83973640)]
  object GuideSurface { [DispId(83973640), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(83973640), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  /// <summary>Read-write property that gets and sets the type of operation used to add the feature to the model.</summary>
  [DispId(83973641)]
  PartFeatureOperationEnum Operation { [DispId(83973641), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83973641), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the entity that defines the path of the sweep.</summary>
  [DispId(83973642)]
  Path Path { [DispId(83973642), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83973642), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the profile object used to define the shape of the sweep.</summary>
  [DispId(83973643)]
  Profile Profile { [DispId(83973643), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83973643), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the orientation of sweep profile. This property is applicable when the SweepType is kPathSweepType and kPathAndSectionTwistSweepType.</summary>
  [DispId(83973644)]
  SweepProfileOrientationEnum ProfileOrientation { [DispId(83973644), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83973644), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the scaling direction for sweep profile. This property is applicable when the SweepType is kPathAndGuideRailSweepType.</summary>
  [DispId(83973645)]
  SweepProfileScalingEnum ProfileScaling { [DispId(83973645), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83973645), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the sweep type. When set this value the properties in this SweepDefinition which are not supported with the sweep type will be reset.</summary>
  [DispId(83973646)]
  SweepTypeEnum SweepType { [DispId(83973646), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83973646), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the taper angle of sweep. This property is applicable when the SweepType is kPathSweepType and kPathAndSectionTwistSweepType and when the ProfileOrientation is kNormalToPath.</summary>
  [DispId(83973647)]
  object TaperAngle { [DispId(83973647), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(83973647), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Read-write property that gets and sets the twist angle of sweep. This property is applicable when the SweepType is kPathSweepType and the ProfileOrientation is kNormalToPath.</summary>
  [DispId(83973648)]
  object TwistAngle { [DispId(83973648), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(83973648), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }
}
