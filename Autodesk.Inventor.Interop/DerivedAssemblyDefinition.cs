// Decompiled with JetBrains decompiler
// Type: Inventor.DerivedAssemblyDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The DerivedAssemblyDefinition object is used to describe which parts in an assembly will be used during the creation of the DerivedAssemblyComponent. It is also used when querying and editing an existing derived assembly.</summary>
[Guid("18DED264-417F-4B81-828C-B8806397C7C3")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface DerivedAssemblyDefinition
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that gets the available in the selected assembly. This returns the top-level occurrences in the assembly. You can use the SubOccurrences of the DerivedAssemblyOccurrence object to traverse through the entire occurrence tree.</summary>
  [DispId(83930627)]
  DerivedAssemblyOccurrences Occurrences { [DispId(83930627), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that defines the inclusion status for all of the occurrences in the assembly. Valid options are kDerivedIncludeAll, kDerivedSubtractAll, kDerivedExcludeAll, kDerivedBoundingBox, kDerivedIntersect and kDerivedIndividualDefined.</summary>
  [DispId(83930626)]
  DerivedComponentOptionEnum InclusionOption { [DispId(83930626), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(83930626), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets and sets the name of the active Positional Representation for the derived assembly.</summary>
  [DispId(83930628)]
  string ActivePositionalRepresentation { [DispId(83930628), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(83930628), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Read-write property that gets and sets the name of the active Design View Representation for the derived part.&amp;nbsp;An empty string indicates the Master design view is used.&amp;nbsp;The IsAssociativeDesignView property indicates if an associate link to the design view is created or not.</summary>
  [DispId(83930629)]
  string ActiveDesignViewRepresentation { [DispId(83930629), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(83930629), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(83930630)]
  string ActiveLevelOfDetailRepresentation { [DispId(83930630), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83930630), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Read-write property that gets and sets if there is an associative link to the specified design view.</summary>
  [DispId(83930651)]
  bool IsAssociativeDesignView { [DispId(83930651), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(83930651), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets or sets the scale factor for the derived Assembly.</summary>
  [DispId(83930631)]
  double ScaleFactor { [DispId(83930631), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83930631), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the plane about which the base assembly will be mirrored to create the derived assembly.</summary>
  [DispId(83930632)]
  DerivedPartMirrorPlaneEnum MirrorPlane { [DispId(83930632), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83930632), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets reduced memory mode for the derived Assembly.</summary>
  [DispId(83930633)]
  bool ReducedMemoryMode { [DispId(83930633), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(83930633), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets how bodies are derived. Valid options are kDeriveAsSingleBodyWithSeams, kDeriveAsSingleBodyNoSeams and kDeriveAsMultipleBodies.&amp;nbsp;kDeriveAsWorkSurface is not a valid option for derived assemblies.</summary>
  [DispId(83930634)]
  DerivedComponentStyleEnum DeriveStyle { [DispId(83930634), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83930634), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(83930625)]
  bool KeepSeams { [DispId(83930625), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(83930625), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that returns the hole patching options for the derived assembly.</summary>
  /// <param name="HolePatchType">
  ///     <summary>Output DerivedHolePatchEnum that specifies the holes to patch. Valid values are kDerivedPatchNone, kDerivedPatchAll and kDerivedPatchRange. If kDerivedPatchRange is returned, the MinimumPerimeter and MaximumPerimeter values define the range.</summary>
  /// </param>
  /// <param name="MinimumPerimeter">
  ///     <summary>Output Double that specifies the minimum perimeter value if the HolePatchType is specified to be kDerivedPatchRange.</summary>
  /// </param>
  /// <param name="MaximumPerimeter">
  ///     <summary>Output Double that specifies the maximum perimeter value if the HolePatchType is specified to be kDerivedPatchRange.</summary>
  /// </param>
  /// <param name="Reserved">
  ///     <summary>For future use.</summary>
  /// </param>
  /// <returns />
  [DispId(83930635)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetHolePatchingOptions(
    out DerivedHolePatchEnum HolePatchType,
    out double MinimumPerimeter,
    out double MaximumPerimeter,
    [MarshalAs(UnmanagedType.Interface)] out EdgeCollection Reserved);

  /// <summary>Method that returns the simplification options specifying geometry to remove based on size.</summary>
  /// <param name="Enable">
  ///     <summary>Output Boolean that specifies whether to enable or disable the 'remove by size' simplification option.</summary>
  /// </param>
  /// <param name="SizeRatioPercentage">
  ///     <summary>Output Long that specifies the size ratio percentage value of parts/faces to be removed. Valid range is 0 to 100. The ratio indicates the difference between the part bounding box and the assembly bounding box. This value returns 1 and should be ignored if the Enable argument is returns False.</summary>
  /// </param>
  /// <returns />
  [DispId(83930636)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetRemoveBySizeOptions(out bool Enable, out int SizeRatioPercentage);

  /// <summary>Method that returns the simplification options specifying geometry to remove based on visibility.</summary>
  /// <param name="GeometryToRemove">
  ///     <summary>Output that specifies what geometry to remove. Valid values are kDerivedRemoveNone, kDerivedRemovePartsOnly and kDerivedRemovePartsAndFaces.</summary>
  /// </param>
  /// <param name="VisibilityPercentage">
  ///     <summary>Output Long that specifies the visibility percentage value of parts/faces to be removed. For instance, a value of 0 indicates that parts/faces not visible in any view are to be removed. Valid range is 0 to 100. This value returns 0 and should be ignored if GeometryToRemove returns kDerivedRemoveNone.</summary>
  /// </param>
  /// <param name="IgnoreSurfaceFeatures">
  ///     <summary>Output Boolean that specifies whether to ignore surfaces in visibility detection and removal. This value returns True and should be ignored if GeometryToRemove returns kDerivedRemoveNone.</summary>
  /// </param>
  /// <returns />
  [DispId(83930637)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetRemoveByVisibilityOptions(
    out DerivedGeometryRemovalEnum GeometryToRemove,
    out int VisibilityPercentage,
    out bool IgnoreSurfaceFeatures);

  /// <summary>Method that sets the hole patching options for the derived assembly.</summary>
  /// <param name="HolePatchType">
  ///     <summary>Input DerivedHolePatchEnum that specifies the holes to patch. Valid values are kDerivedPatchNone, kDerivedPatchAll and kDerivedPatchRange. If kDerivedPatchRange is provided, the MinimumPerimeter and MaximumPerimeter values define the range.</summary>
  /// </param>
  /// <param name="MinimumPerimeter">
  ///     <summary>Optional input Double that specifies the minimum perimeter value if the HolePatchType is specified to be kDerivedPatchRange. If not provided, an internal default value is assumed.</summary>
  /// </param>
  /// <param name="MaximumPerimeter">
  ///     <summary>Optional input Double that specifies the maximum perimeter value if the HolePatchType is specified to be kDerivedPatchRange. If not provided, an internal default value is assumed.</summary>
  /// </param>
  /// <param name="Reserved">
  ///     <summary>Optional input Variant reserved for future use. Currently ignored.</summary>
  /// </param>
  /// <returns />
  [DispId(83930638)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetHolePatchingOptions(
    [In] DerivedHolePatchEnum HolePatchType,
    [In] double MinimumPerimeter = 0.0,
    [In] double MaximumPerimeter = 0.0,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Reserved);

  /// <summary>Method that sets the simplification options specifying geometry to remove based on size.</summary>
  /// <param name="Enable">
  ///     <summary>Input Boolean that specifies whether to enable or disable the 'remove by size' simplification option.</summary>
  /// </param>
  /// <param name="SizeRatioPercentage">
  ///     <summary>Optional input Long that specifies the size ratio percentage value of parts/faces to be removed. Valid range is 0 to 100. The ratio indicates the difference between the part bounding box and the assembly bounding box. This input is required if the Enable argument is specified to be True.</summary>
  /// </param>
  /// <returns />
  [DispId(83930639)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetRemoveBySizeOptions([In] bool Enable, [In] int SizeRatioPercentage = 1);

  /// <summary>Method that sets the simplification options specifying geometry to remove based on visibility.</summary>
  /// <param name="GeometryToRemove">
  ///     <summary>Input that specifies what geometry to remove. Valid values are kDerivedRemoveNone, kDerivedRemovePartsOnly and kDerivedRemovePartsAndFaces.</summary>
  /// </param>
  /// <param name="VisibilityPercentage">
  ///     <summary>Optional input Long that specifies the visibility percentage value of parts/faces to be removed. For instance, a value of 0 indicates that parts/faces not visible in any view are to be removed. Valid range is 0 to 100. This input is required if GeometryToRemove is specified to be kDerivedRemovePartsOnly or kDerivedRemovePartsAndFaces.</summary>
  /// </param>
  /// <param name="IgnoreSurfaceFeatures">
  ///     <summary>Optional input Boolean that specifies whether to ignore surfaces in visibility detection and removal. If not specified, a default of True is assumed indicating that surfaces will be ignored.</summary>
  /// </param>
  /// <returns />
  [DispId(83930640)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetRemoveByVisibilityOptions(
    [In] DerivedGeometryRemovalEnum GeometryToRemove,
    [In] int VisibilityPercentage = 0,
    [In] bool IgnoreSurfaceFeatures = true);

  /// <summary>Read-write property that defines whether all top level iMates in the source assembly are included in the derived assembly.</summary>
  [DispId(83930641)]
  DerivedComponentOptionEnum IncludeAllTopLeveliMateDefinitions { [DispId(83930641), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83930641), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that defines whether all top level parameters in the source assembly are included in the derived assembly.</summary>
  [DispId(83930642)]
  DerivedComponentOptionEnum IncludeAllTopLevelParameters { [DispId(83930642), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83930642), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that defines whether all top level sketches in the source assembly are included in the derived assembly.</summary>
  [DispId(83930643)]
  DerivedComponentOptionEnum IncludeAllTopLevelSketches { [DispId(83930643), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83930643), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that defines whether all top level work features in the source assembly are included in the derived assembly.</summary>
  [DispId(83930644)]
  DerivedComponentOptionEnum IncludeAllTopLevelWorkFeatures { [DispId(83930644), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83930644), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that includes all sketches from the source assembly. This includes top level sketches in the source assembly as well as sketches in sub-assemblies and parts.</summary>
  /// <returns />
  [DispId(83930645)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void IncludeAllSketches();

  /// <summary>Method that includes all work features from the source assembly. This includes top level work features in the source assembly as well as work features in sub-assemblies and parts.</summary>
  /// <returns />
  [DispId(83930646)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void IncludeAllWorkFeatures();

  /// <summary>Read-write property that gets and sets whether to create independent solids in the derived part when a Boolean operation fails.</summary>
  [DispId(83930647)]
  bool IndependentSolidsOnFailedBoolean { [DispId(83930647), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(83930647), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets whether internal voids should be removed from the resulting derived part.</summary>
  [DispId(83930648)]
  bool RemoveInternalVoids { [DispId(83930648), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(83930648), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(83930649)]
  bool UseColorOverridesFromSource { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83930649), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(83930649), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that includes all parameters from the source assembly.&amp;nbsp;This includes top level parameters in the source assembly as well as parameters in sub-assemblies and parts.</summary>
  /// <returns />
  [DispId(83930650)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void IncludeAllParameters();

  /// <summary>Read-write property that gets or sets the name of active model state for the derived assembly.</summary>
  [DispId(83930652)]
  string ActiveModelState { [DispId(83930652), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(83930652), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Read-write property that gets and sets whether color override should be removed from the resulting derived part.</summary>
  [DispId(83930653)]
  bool LinkFaceColorFromSource { [DispId(83930653), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(83930653), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets whether color override should be removed from the resulting derived part.</summary>
  [DispId(83930654)]
  bool LinkSketchFormattingFromSource { [DispId(83930654), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(83930654), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write Boolean property that specifies whether to use the oriented minimum bounding box or orthogonal bounding box for the components that are included as bounding box.</summary>
  [DispId(83930655)]
  bool UseOrientedMinimumBoundingBox { [DispId(83930655), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(83930655), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
