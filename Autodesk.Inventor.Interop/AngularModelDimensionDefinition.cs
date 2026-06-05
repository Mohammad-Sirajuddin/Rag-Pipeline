// Decompiled with JetBrains decompiler
// Type: Inventor.AngularModelDimensionDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The AngularModelDimensionDefinition provides access to all of the information that defines a angular model dimension.  It is derived from the ModelDimensionDefinition object.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("A765255E-0264-4316-9F81-F5B051281001")]
[ComImport]
public interface AngularModelDimensionDefinition
{
  [DispId(84021265)]
  Inventor.Application _Application { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(84021265), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Read-write property that gets and sets whether this is an inspection dimension.&amp;nbsp;Inspection dimensions are used during the quality control process. They are formatted specifically to indicate which dimensions must be checked before accepting a part. The dimens.</summary>
  [DispId(84021250)]
  bool IsInspectionDimension { [DispId(84021250), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84021250), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets whether the model value is overridden for the dimension.&amp;nbsp;Setting the OverrideModelValue property automatically toggles this property to True.</summary>
  [DispId(84021251)]
  bool IsModelValueOverridden { [DispId(84021251), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84021251), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets whether to display the dimension value.</summary>
  [DispId(84021252)]
  bool IsValueHidden { [DispId(84021252), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84021252), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the annotation plane for the dimension.&amp;nbsp;Will return nothing in the case where the ModelDimensionDefinition object is transient and not associated with a dimension.</summary>
  [DispId(84021254)]
  AnnotationPlane AnnotationPlane { [DispId(84021254), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84021254), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the annotation plane definition for the dimension.</summary>
  [DispId(84021253)]
  AnnotationPlaneDefinition AnnotationPlaneDefinition { [DispId(84021253), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84021253), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the display value for the dimension.</summary>
  [DispId(84021255)]
  double OverrideModelValue { [DispId(84021255), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84021255), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that returns the parent model annotation that the definition is associated with.&amp;nbsp;This property will return Nothing in the case where the definition is not associated with any annotation.&amp;nbsp;This is the case when it’s been created using one of the create definition methods and when it’s been copied from another definition object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ModelDimension Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets the number of decimal places displayed for this dimension. Values are truncated and rounded to the specified precision.&amp;nbsp;Valid range of values is 0 to 8.</summary>
  [DispId(84021256)]
  int Precision { [DispId(84021256), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84021256), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the number of decimal places displayed for this dimension tolerance. Values are truncated and rounded to the specified precision.&amp;nbsp;Valid range of values is 0 to 8.</summary>
  [DispId(84021257)]
  int TolerancePrecision { [DispId(84021257), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84021257), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that gets the text of the dimension.&amp;nbsp;Properties on the returned ModelAnnotationText object can be edited to change the displayed text.</summary>
  [DispId(84021258)]
  ModelAnnotationText Text { [DispId(84021258), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that controls the position of the dimension text.&amp;nbsp;When being set, the input point will be projected onto the orientation plane.</summary>
  [DispId(84021259)]
  Point TextPosition { [DispId(84021259), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84021259), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-only property that returns the Tolerance object associated with this dimension. Methods and properties on the returned Tolerance object can be used to add/edit tolerance information for the dimension.</summary>
  [DispId(84021260)]
  Tolerance Tolerance { [DispId(84021260), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that returns the data associated with an inspection dimension. This method returns an error if the IsInspectionDimension property returns False.</summary>
  /// <param name="Shape">
  ///     <summary>Output InspectionDimensionShapeEnum that indicates the border shape surrounding the inspection dimension text.  Valid return values are kNoInspectionBorder, kAngularEndsInspectionBorder and kRoundedEndsInspectionBorder.</summary>
  /// </param>
  /// <param name="Label">
  ///     <summary>Output string that returns the text placed left of the dimension value.  The string can contain symbols specified using the StyleOverride tag.  For instance, it can contain “&amp;lt;StyleOverride Font='AIGDT'&amp;gt;m&amp;lt;/StyleOverride&amp;gt;Hi They'WithI donno p” to specify &lt;img src="..\images\CircleM.png"&gt;.</summary>
  /// </param>
  /// <param name="Rate">
  ///     <summary>Output string that returns the text  (typically a percentage value) placed to the right of the dimension value.  The string can contain symbols specified using the StyleOverride tag.  For instance, it can contain “&amp;lt'StyleOverride&amp;gt; Font='AIGDT'&amp;gt;m&amp;lt;/StyleOverride&amp;gt;” to specify &lt;img src="..\images\CircleM.png"&gt;.</summary>
  /// </param>
  /// <returns />
  [DispId(84021261)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetInspectionDimensionData(
    out InspectionDimensionShapeEnum Shape,
    [MarshalAs(UnmanagedType.BStr)] out string Label,
    [MarshalAs(UnmanagedType.BStr)] out string Rate);

  /// <summary>Method that sets the data associated with an inspection dimension. This method automatically sets the IsInspectionDimension property to True, if it isn’t already.</summary>
  /// <param name="Shape">
  ///     <summary>Optional input InspectionDimensionShapeEnum that specifies the border shape surrounding the inspection dimension text.  Valid values are kNoInspectionBorder, kAngularEndsInspectionBorder and kRoundedEndsInspectionBorder.  If not specified, kNoInspectionBorder is used.</summary>
  /// </param>
  /// <param name="Label">
  ///     <summary>Optional input string that specifies the text placed left of the dimension value.  The string can contain symbols specified using the StyleOverride tag.  For instance, it can contain “&amp;lt;StyleOverride Font='AIGDT'&amp;gt;m&amp;lt;/StyleOverride&amp;gt;” to specify &lt;img src="..\images\CircleM.png"&gt;.</summary>
  /// </param>
  /// <param name="Rate">
  ///     <summary>Optional input string that specifies the text  (typically a percentage value) placed to the right of the dimension value.  The string can contain symbols specified using the StyleOverride tag.  For instance, it can contain “&amp;lt;StyleOverride Font='AIGDT'&amp;gt;m&amp;lt;/StyleOverride&amp;gt;” to specify &lt;img src="..\images\CircleM.png"&gt;.</summary>
  /// </param>
  /// <returns />
  [DispId(84021262)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetInspectionDimensionData([In] InspectionDimensionShapeEnum Shape = InspectionDimensionShapeEnum.kNoInspectionBorder, [MarshalAs(UnmanagedType.BStr), In] string Label = "", [MarshalAs(UnmanagedType.BStr), In] string Rate = "");

  [DispId(84021263)]
  Parameter PromoteParameter { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(84021263), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(84021263), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Method that returns the wheather a planer object is valid to be used as an annotation plane for this model dimension.</summary>
  /// <param name="pPlane">
  ///     <summary>Input planar object to check if it can be an annotation plane for the model dimension. This can be a Face or WorkPlane object.</summary>
  /// </param>
  /// <returns />
  [DispId(84021264)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsValidAnnotationPlane([MarshalAs(UnmanagedType.IDispatch), In] object pPlane);

  /// <summary>Read-write property that gets and sets the type of the first arrowhead. This is a style override.</summary>
  [DispId(84025602)]
  ArrowheadTypeEnum FirstArrowheadType { [DispId(84025602), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84025602), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the first geometry associated with the dimension.</summary>
  [DispId(84025603)]
  GeometryIntent IntentOne { [DispId(84025603), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84025603), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the second geometry associated with the dimension.</summary>
  [DispId(84025604)]
  GeometryIntent IntentTwo { [DispId(84025604), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84025604), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the third geometry associated with the dimension.</summary>
  [DispId(84025605)]
  GeometryIntent IntentThree { [DispId(84025605), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84025605), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets whether the first extension line is visible.</summary>
  [DispId(84025606)]
  bool IsExtensionLineOneVisible { [DispId(84025606), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84025606), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets whether the second extension line is visible.&amp;nbsp;This property returns False and cannot be set to True for Angular symmetric dimensions.&amp;nbsp;For Angular diametric dimensions, this property returns False and cannot be set to Tr.</summary>
  [DispId(84025607)]
  bool IsExtensionLineTwoVisible { [DispId(84025607), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84025607), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets whether the first arrowhead is inside or not.</summary>
  [DispId(84025608)]
  bool IsFirstArrowheadInside { [DispId(84025608), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84025608), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets whether the second arrowhead is inside or not.</summary>
  [DispId(84025612)]
  bool IsSecondArrowheadInside { [DispId(84025612), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84025612), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the type of the second arrowhead. This is a style override.&amp;nbsp;This property returns an error and cannot be set for the following dimension types: radius dimensions, diameter dimensions with the SingleDimensionLine property.</summary>
  [DispId(84025613)]
  ArrowheadTypeEnum SecondArrowheadType { [DispId(84025613), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84025613), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that creates a copy of this AngularModelDimensionDefinition object. The new AngularModelDimensionDefinition object is independent of any dimension. It can edited and used as input to edit an existing dimension or to create a new dimension.</summary>
  /// <returns />
  [DispId(84025614)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AngularModelDimensionDefinition Copy();

  /// <summary>Read-write that property that indicates that indicates whether to dimension the opposite angle.&amp;nbsp;This property defaults to False for a newly created AngularModelDimension object.</summary>
  [DispId(84025615)]
  bool OppositeAngle { [DispId(84025615), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84025615), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write that property that indicates whether to use the quadrant in which the input text point lies to decide which angle to dimension.&amp;nbsp;This property defaults to True for a newly created AngularModelDimension object.</summary>
  [DispId(84025616)]
  bool UseQuadrant { [DispId(84025616), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84025616), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets whether the arrowheads are inside or outside. This is a style override.</summary>
  [DispId(84025617)]
  bool ArrowheadsInside { [DispId(84025617), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84025617), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
