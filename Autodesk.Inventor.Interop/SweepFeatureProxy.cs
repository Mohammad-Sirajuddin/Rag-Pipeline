// Decompiled with JetBrains decompiler
// Type: Inventor.SweepFeatureProxy
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>This is an assembly-context proxy object derived from its native definition-context object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("2A5668A8-5EA5-45AE-B3DB-A4C7BD2F7E9D")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface SweepFeatureProxy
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

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83886859 /*0x0500030B*/)]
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

  /// <summary>Property that returns the set of that cap one end of the sweep that are coincident with the sketch plane. The end faces are those not coincident to the sketch plane of the feature's profile. In the case of a symmetric revolution these faces are the ones on the negative normal side of the sketch plane. In the cases where there aren't any end faces this property will return Nothing.</summary>
  [DispId(83916289)]
  Faces EndFaces { [DispId(83916289), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a object that provides access to all of the faces created around the perimeter of the feature.</summary>
  [DispId(83916290)]
  Faces SideFaces { [DispId(83916290), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83916291)]
  PartFeatureOperationEnum Operation { [DispId(83916291), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83916291), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(83916292)]
  Path Path { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83916292), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83916292), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  [DispId(83916293)]
  Profile Profile { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83916293), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83916293), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  [DispId(83916294)]
  Faces StartFaces { [DispId(83916294), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83916295)]
  Parameter TaperAngle { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83916295), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83916296)]
  _SweepDefinition _Definition { [DispId(83916296), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(83916297)]
  SweepDefinitionTypeEnum DefinitionType { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83916297), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(83916298)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetUsingPath([In] SweepProfileOrientationEnum ProfileOrientation = SweepProfileOrientationEnum.kNormalToPath, [MarshalAs(UnmanagedType.Struct), In, Optional] object TaperAngle);

  [DispId(83916299)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetUsingPathAndGuideRail([MarshalAs(UnmanagedType.Interface), In] Path GuideRail, [In] SweepProfileScalingEnum ProfileScaling = SweepProfileScalingEnum.kXYProfileScaling);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83916300)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetUsingPathAndGuideSurface([MarshalAs(UnmanagedType.IDispatch), In] object GuideSurface);

  [DispId(83916301)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetUsingPathAndSectionTwists(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection SectionTwistPoints,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection SectionTwistVectors,
    [In] SweepProfileOrientationEnum ProfileOrientation = SweepProfileOrientationEnum.kNormalToPath,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TaperAngle);

  /// <summary>Read-write property that gets and sets the SweepDefinition object associated with this sweep feature.</summary>
  [DispId(83916303)]
  SweepDefinition Definition { [DispId(83916303), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83916303), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Add the specified occurrence from the list of participants for this feature. This method only applies to assembly features.</summary>
  /// <param name="Occurrence">
  ///     <summary>Input ComponentOccurrence object that specifies the participant to be added. An error occurs if the input ComponentOccurrence is not a leaf occurrence.</summary>
  /// </param>
  /// <returns />
  [DispId(83916302)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AddParticipant([MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence);

  /// <summary>Read-only property that returns whether the feature is a solid sweep feature.</summary>
  [DispId(83916304)]
  bool IsSolidSweep { [DispId(83916304), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets the SolidSweepDefinition object associated with this sweep feature.</summary>
  [DispId(83916305)]
  SolidSweepDefinition SolidSweepDefinition { [DispId(83916305), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83916305), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets the object in the context of the definition instead of the containing assembly.</summary>
  [DispId(67114033)]
  SweepFeature NativeObject { [DispId(67114033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ComponentOccurrence that the native object is being referenced through. The returned occurrence is the containing occurrence.</summary>
  [DispId(67114035)]
  ComponentOccurrence ContainingOccurrence { [DispId(67114035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
