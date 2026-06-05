// Decompiled with JetBrains decompiler
// Type: Inventor.RevolveFeatureProxy
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>This is an assembly-context proxy object derived from its native definition-context object.</summary>
[Guid("FD16E33C-AE0F-4CB3-8E44-9C6F2A9A8FF6")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface RevolveFeatureProxy
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent of the feature.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ComponentDefinition Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets/Sets the name of this Part Feature within the scope of this Document.</summary>
  [DispId(83886849 /*0x05000301*/)]
  string Name { [DispId(83886849 /*0x05000301*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(83886849 /*0x05000301*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that returns an enum indicating the current state of the object.</summary>
  [DispId(83886850 /*0x05000302*/)]
  HealthStatusEnum HealthStatus { [DispId(83886850 /*0x05000302*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets whether this feature is adaptive or not.</summary>
  [DispId(83886853 /*0x05000305*/)]
  bool Adaptive { [DispId(83886853 /*0x05000305*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83886853 /*0x05000305*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that deletes the feature. The arguments allow control over which dependent objects are also deleted.</summary>
  /// <param name="RetainConsumedSketches">
  ///     <summary>Optional input Boolean indicating if consumed sketches within the feature should be deleted. If the feature being deleted is not a sketch based feature this argument is ignored.</summary>
  /// </param>
  /// <param name="RetainDependentFeaturesAndSketches">
  ///     <summary>Optional input Boolean that specifies if dependent features should be deleted. If there are no dependent features this argument is ignored.</summary>
  /// </param>
  /// <param name="RetainDependentWorkFeatures">
  ///     <summary>Optional input Boolean that specifies if dependent work features should be deleted. If there are no dependent work features this argument is ignored.</summary>
  /// </param>
  /// <returns />
  [DispId(83886851 /*0x05000303*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete(
    [In] bool RetainConsumedSketches = false,
    [In] bool RetainDependentFeaturesAndSketches = false,
    [In] bool RetainDependentWorkFeatures = false);

  /// <summary>Property that returns a Box object which contains the opposing points of a rectangular box that is guaranteed to enclose this object.</summary>
  [DispId(83886852 /*0x05000304*/)]
  Box RangeBox { [DispId(83886852 /*0x05000304*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a collection that provides access to all of the faces of the feature. The Faces collection object will return the faces that still currently exist in the part. For example, if a face has been consumed by additional modeling operations it will not be returned.</summary>
  [DispId(83886854 /*0x05000306*/)]
  Faces Faces { [DispId(83886854 /*0x05000306*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83886857 /*0x05000309*/)]
  SurfaceBody SurfaceBody { [DispId(83886857 /*0x05000309*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets whether this feature is suppressed or not.</summary>
  [DispId(83886858 /*0x0500030A*/)]
  bool Suppressed { [DispId(83886858 /*0x0500030A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83886858 /*0x0500030A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(83886859 /*0x0500030B*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RenderStyle GetRenderStyle(out StyleSourceTypeEnum StyleSourceType);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83886861 /*0x0500030D*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetRenderStyle([In] StyleSourceTypeEnum StyleSourceType, [MarshalAs(UnmanagedType.Struct), In, Optional] object RenderStyle);

  /// <summary>Method that generates and returns the reference key for this entity.</summary>
  /// <param name="ReferenceKey">
  ///     <summary>Input/output array of Bytes that contains the reference key.</summary>
  /// </param>
  /// <param name="KeyContext">
  ///     <summary>Input Long that specifies the key context. The key context must be supplied when working with any B-Rep entities (and SurfaceBody, FaceShell, Face, Edge, EdgeUse and Vertex objects). A key context is created using the CreateKeyContext method of the ReferenceKeyManager object. For all other object types, the key context argument is not used and is ignored if provided.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706454)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetReferenceKey([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] ReferenceKey, [In] int KeyContext = 0);

  /// <summary>Method that repositions the end-of-part marker relative to the object this method is called from.</summary>
  /// <param name="Before">
  ///     <summary>Input Boolean that indicates if the end of part marker should be immediately before or after this work feature. A value of True indicates before and False indicates after.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706472)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetEndOfPart([In] bool Before);

  /// <summary>Property that returns the list of participants for an assembly feature. This list is empty for features in a part.</summary>
  [DispId(83886862 /*0x0500030E*/)]
  ComponentOccurrencesEnumerator Participants { [DispId(83886862 /*0x0500030E*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that removes the specified participant from the assembly feature. This method fails for features in a part.</summary>
  /// <param name="Occurrence">
  ///     <summary>ComponentOccurrence object that specifies the participant to be removed. An error occurs if the input ComponentOccurrence is not a participant.</summary>
  /// </param>
  /// <returns />
  [DispId(83886863 /*0x0500030F*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemoveParticipant([MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence);

  /// <summary>Property that returns all the parameters associated with the feature.</summary>
  [DispId(83886864 /*0x05000310*/)]
  ParametersEnumerator Parameters { [DispId(83886864 /*0x05000310*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets whether the part feature is shared or not, applies only to surface features.</summary>
  [DispId(83886865)]
  bool Shared { [DispId(83886865), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83886865), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that gets the suppression condition for the feature. The method returns False if no condition has been applied.</summary>
  /// <param name="Parameter">
  ///     <summary>Parameter object that specifies the parameter whose value is to be checked for feature suppression.</summary>
  /// </param>
  /// <param name="ComparisonType">
  ///     <summary>ComparisonTypeEnum that specifies the type of comparison. Valid return types are kEqualToComparison, kNotEqualToComparison, kLessThanComparison, kGreaterThanComparison, kLessThanOrEqualToComparison, kGreaterThanOrEqualToComparison.</summary>
  /// </param>
  /// <param name="Expression">
  ///     <summary>Specifies the expression used for the comparison with the parameter value. This can either be a string or a parameter object.</summary>
  /// </param>
  /// <returns />
  [DispId(83886866)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool GetSuppressionCondition(
    [MarshalAs(UnmanagedType.Interface)] out Parameter Parameter,
    out ComparisonTypeEnum ComparisonType,
    [MarshalAs(UnmanagedType.Struct)] out object Expression);

  /// <summary>Method that sets the suppression condition for the feature.</summary>
  /// <param name="Parameter">
  ///     <summary>Parameter object that specifies the parameter whose value is to be checked for feature suppression.</summary>
  /// </param>
  /// <param name="ComparisonType">
  ///     <summary>ComparisonTypeEnum that specifies the type of comparison. Valid types are kEqualToComparison, kNotEqualToComparison, kLessThanComparison, kGreaterThanComparison, kLessThanOrEqualToComparison, kGreaterThanOrEqualToComparison.</summary>
  /// </param>
  /// <param name="Expression">
  ///     <summary>Specifies the expression used for the comparison with the parameter value. This can either be a string, a value or a parameter object. If a value is input, the database units for the units defined by the parameter are used. For instance, if the parameter defines length units, the value is assumed to be in centimeters. If a string is input, the units can be specified as part of the string or it will default to the current units of the document. For instance, if the parameter defines length units, the current length units of the document are used.</summary>
  /// </param>
  /// <returns />
  [DispId(83886867)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetSuppressionCondition(
    [MarshalAs(UnmanagedType.Interface), In] Parameter Parameter,
    [In] ComparisonTypeEnum ComparisonType,
    [MarshalAs(UnmanagedType.Struct), In] object Expression);

  /// <summary>Gets and sets whether the inputs to this feature should be nested under this feature in the browser.</summary>
  [DispId(83886868)]
  bool ConsumeInputs { [DispId(83886868), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83886868), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns whether this object is owned by a feature. If True, the OwnedBy property returns the owning feature.</summary>
  [DispId(83886869)]
  bool IsOwnedByFeature { [DispId(83886869), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the owning PartFeature object. This property returns Nothing if the IsOwnedByFeature property returns False.</summary>
  [DispId(83886870)]
  PartFeature OwnedBy { [DispId(83886870), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the FeatureDimensions collection object.</summary>
  [DispId(83886871)]
  FeatureDimensions FeatureDimensions { [DispId(83886871), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the bodies that this feature has created or modified.</summary>
  [DispId(83886872)]
  SurfaceBodies SurfaceBodies { [DispId(83886872), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that sets a collection of SurfaceBody objects affected by this feature.</summary>
  /// <param name="Bodies">
  ///     <summary>ObjectCollection of SurfaceBody objects.</summary>
  /// </param>
  /// <returns />
  [DispId(83886873)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetAffectedBodies([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Bodies);

  /// <summary>Read-only property that returns the full feature name including any extended information.</summary>
  [DispId(83886874)]
  string ExtendedName { [DispId(83886874), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets and sets the current appearance of the feature.</summary>
  [DispId(83886875)]
  Asset Appearance { [DispId(83886875), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83886875), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the source of the appearance for the feature.</summary>
  [DispId(83886876)]
  AppearanceSourceTypeEnum AppearanceSourceType { [DispId(83886876), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83886876), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the entity used to define the axis of revolution.</summary>
  [DispId(83914254)]
  object AxisEntity { [DispId(83914254), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(83914254), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  [DispId(83914250)]
  SketchLine _AxisEntity { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83914250), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83914250), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that returns the set of that cap one end of the revolution that are coincident with the sketch plane. In the case of a symmetric revolution these faces are the ones on the positive normal side of the sketch plane. In the cases where there aren't any start faces this property will return Nothing.</summary>
  [DispId(83914241)]
  Faces StartFaces { [DispId(83914241), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the set of that cap one end of the revolution that are coincident with the sketch plane. The end faces are those not coincident to the sketch plane of the feature's profile. In the case of a symmetric revolution these faces are the ones on the negative normal side of the sketch plane. In the cases where there aren't any end faces this property will return Nothing.</summary>
  [DispId(83914242)]
  Faces EndFaces { [DispId(83914242), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a object that provides access to all of the faces created around the perimeter of the feature.</summary>
  [DispId(83914243)]
  Faces SideFaces { [DispId(83914243), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the Profile that defines the shape of the feature.</summary>
  [DispId(83914244)]
  Profile Profile { [DispId(83914244), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83914244), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that gets and sets the type of operation used to add the feature to the model. Valid input is kJoinOperation, kCutOperation, kIntersectOperation, or kSurfaceOperation.</summary>
  [DispId(83914245)]
  PartFeatureOperationEnum Operation { [DispId(83914245), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83914245), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns an enum indicating how the extent of the feature is defined. This indicates the type of object returned by the Extent property. The valid possibilities returned are kAngleExtent and kFullSweepExtent.</summary>
  [DispId(83914246)]
  PartFeatureExtentEnum ExtentType { [DispId(83914246), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the object that defines how the extent of the feature is defined. The type of extent object that this property will return can be determined by using the ExtentType property.</summary>
  [DispId(83914247)]
  PartFeatureExtent Extent { [DispId(83914247), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that changes the angle of the revolve to a full (360-degree) revolution.</summary>
  /// <returns />
  [DispId(83914251)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetFullExtent();

  /// <summary>Method that changes the extents of the revolution to the given angle</summary>
  /// <param name="Angle">
  ///     <summary>Defines the sweep angle of the revolution. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <param name="ExtentDirection">
  ///     <summary>constant that indicates the direction of the sweep. Valid input is kPositive, kNegative, or kSymmetric. The sweep direction is defined relative to the natural direction of the axis entity. kPositive defines the sweep to be in a positive direction using the right-hand rule about the axis.</summary>
  /// </param>
  /// <returns />
  [DispId(83914252)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetAngleExtent([MarshalAs(UnmanagedType.Struct), In] object Angle, [In] PartFeatureExtentDirectionEnum ExtentDirection);

  /// <summary>Method that changes the extents to be 'from and to face' extents.</summary>
  /// <param name="FromFace">
  ///     <summary>Input Object that defines the 'from face'. This can be either a Face or WorkPlane object.</summary>
  /// </param>
  /// <param name="ExtendFromFace">
  ///     <summary>Input Boolean that defines whether the 'from face' should be extended to contain the extents of the profile.</summary>
  /// </param>
  /// <param name="ToFace">
  ///     <summary>Input Object that defines the 'to face'. This can be either a Face or WorkPlane object.</summary>
  /// </param>
  /// <param name="ExtendToFace">
  ///     <summary>Input Boolean that defines whether the 'to face' should be extended to contain the extents of the profile.</summary>
  /// </param>
  /// <param name="ExtentDirection">
  ///     <summary>Input constant that indicates which side of the sketch plane to extrude towards. Valid input is kPositiveExtentDirection or kNegativeExtentDirection. kPositiveExtentDirection defines the offset direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <param name="MinimumSolution">
  ///     <summary>Input Boolean that defines whether the feature terminates on the nearest valid face when there are multiple options for valid termination faces.</summary>
  /// </param>
  /// <returns />
  [DispId(83914255)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetFromToExtent(
    [MarshalAs(UnmanagedType.IDispatch), In] object FromFace,
    [In] bool ExtendFromFace,
    [MarshalAs(UnmanagedType.IDispatch), In] object ToFace,
    [In] bool ExtendToFace,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [In] bool MinimumSolution);

  /// <summary>Method that changes the extents to be 'to face' extents.</summary>
  /// <param name="ToFace">
  ///     <summary>Input Object that defines the 'to face'. This can be either a Face or WorkPlane object.</summary>
  /// </param>
  /// <param name="ExtendToFace">
  ///     <summary>Input Boolean that defines whether the 'to face' should be extended to contain the extents of the profile.</summary>
  /// </param>
  /// <param name="ExtentDirection">
  ///     <summary>Input constant that indicates which side of the sketch plane to extrude towards. Valid input is kPositiveExtentDirection, kNegativeExtentDirection or kSymmetricExtentDirection. kPositiveExtentDirection defines the offset direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <param name="MinimumSolution">
  ///     <summary>Input Boolean that defines whether the feature terminates on the nearest valid face when there are multiple options for valid termination faces.</summary>
  /// </param>
  /// <returns />
  [DispId(83914256)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToFaceExtent(
    [MarshalAs(UnmanagedType.IDispatch), In] object ToFace,
    [In] bool ExtendToFace,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [In] bool MinimumSolution);

  /// <summary>Method that changes the extents to be 'to next face' extents.</summary>
  /// <param name="ExtentDirection">
  ///     <summary>Input constant that indicates which side of the sketch plane to extrude towards. Valid input is kPositiveExtentDirection or kNegativeExtentDirection. kPositiveExtentDirection defines the offset direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <param name="Terminator">
  ///     <summary>Input SurfaceBody object that specifies the solid or the surface on which to terminate the revolution.</summary>
  /// </param>
  /// <returns />
  [DispId(83914257)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToNextExtent([In] PartFeatureExtentDirectionEnum ExtentDirection, [MarshalAs(UnmanagedType.Interface), In] SurfaceBody Terminator);

  /// <summary>Method that adds the specified participant to the assembly feature. This method fails for features in a part.</summary>
  /// <param name="Occurrence">
  ///     <summary>ComponentOccurrence object that specifies the participant to be added. An error occurs if the input ComponentOccurrence is not a leaf occurrence.</summary>
  /// </param>
  /// <returns />
  [DispId(83914253)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AddParticipant([MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence);

  /// <summary>Property that returns the PartFeatureExtent object that defines how the second direction extent of the feature is defined. The type of extent object returned can be determined by using the ExtentTwoType property. This property returns Nothing if the IsTwoDirectional property returns False.</summary>
  [DispId(83914258)]
  PartFeatureExtent ExtentTwo { [DispId(83914258), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns an enum indicating how the second direction extent of the feature is defined. This indicates the type of object returned by the Extent property. This property returns a failure if the IsTwoDirectional property \returns False.</summary>
  [DispId(83914259)]
  PartFeatureExtentEnum ExtentTwoType { [DispId(83914259), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns whether extents have been defined in two directions for the revolve. If this property returns True, the ExtentTwoType and ExtentTwo properties can be used to query details about the second direction extent.</summary>
  [DispId(83914260)]
  bool IsTwoDirectional { [DispId(83914260), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the object in the context of the definition instead of the containing assembly.</summary>
  [DispId(67114033)]
  RevolveFeature NativeObject { [DispId(67114033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ComponentOccurrence that the native object is being referenced through. The returned occurrence is the containing occurrence.</summary>
  [DispId(67114035)]
  ComponentOccurrence ContainingOccurrence { [DispId(67114035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
