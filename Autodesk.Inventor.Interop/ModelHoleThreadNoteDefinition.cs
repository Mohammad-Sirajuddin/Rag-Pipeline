// Decompiled with JetBrains decompiler
// Type: Inventor.ModelHoleThreadNoteDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The ModelHoleThreadNoteDefinition provides access to all of the information that defines a hole or thread note.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("90ED1343-7C9E-4042-9664-93D821AF88CC")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ModelHoleThreadNoteDefinition
{
  [DispId(84029465)]
  Inventor.Application _Application { [DispId(84029465), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Read-only property that returns the parent model annotation that the definition is associated with.&amp;nbsp;This property will return Nothing in the case where the definition is not associated with any annotation.&amp;nbsp;This is the case when it’s been created using one of the create definition methods and when it’s been copied from another definition object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ModelAnnotation Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets the geometry associated with the hole or thread note.</summary>
  [DispId(84029441)]
  GeometryIntent Intent { [DispId(84029441), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84029441), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the fully formatted string that defines the contents of the hole or thread text.
  /// 
  /// The formatting is specified using XML tags within the string. By default, all text in the string will be displayed using the defaults specified in the dimension style. You can use the XML tags to override the default style and apply style overrides for all or portions of the text.
  /// 
  /// The formatting overrides are defined using tags. There is an opening tag and closing tag for each formatting override you define. The text between the opening and closing tags is affected by the override.</summary>
  [DispId(84029442)]
  string FormattedHoleThreadNote { [DispId(84029442), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(84029442), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Read-write property that indicates if this note is for a hole or thread feature. Returns True if it is for a hole note. This is true even in the case where the hole is tapped and has threads. Returns False in the case where the note is for a thread feature. Th.</summary>
  [DispId(84029444)]
  bool IsHoleNote { [DispId(84029444), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84029444), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets whether to set the hole note as tap drill type. This property only applies to tapped hole features. In other cases the value of this property should be ignored and setting it will fail.</summary>
  [DispId(84029446)]
  bool IsTapDrill { [DispId(84029446), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84029446), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to use the custom thread designation, as defined in the Thread.xls spreadsheet for thread notes.</summary>
  [DispId(84029447)]
  bool UseCustomThreadDesignation { [DispId(84029447), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84029447), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to use the default format for hole notes.</summary>
  [DispId(84029448)]
  bool UseDefaultFormat { [DispId(84029448), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84029448), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the annotation plane for the hole or thread note. Will return nothing in case where the ModelHoleThreadNodeDefinition object is transient and not associated with a hole or thread note.</summary>
  [DispId(84029450)]
  AnnotationPlane AnnotationPlane { [DispId(84029450), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84029450), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the annotation plane definition for the hole or thread note.</summary>
  [DispId(84029459)]
  AnnotationPlaneDefinition AnnotationPlaneDefinition { [DispId(84029459), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84029459), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the type of the arrowhead. This is a style override.</summary>
  [DispId(84029451)]
  ArrowheadTypeEnum ArrowheadType { [DispId(84029451), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84029451), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that creates a copy of this ModelHoleThreadNoteDefinition object. The new ModelHoleThreadNoteDefinition object is independent of any note. It can be edited and used as input to edit an existing note or to create a new note.</summary>
  /// <returns />
  [DispId(84029452)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ModelHoleThreadNoteDefinition Copy();

  /// <summary>Read-only property that gets the text of the dimension.&amp;nbsp;Properties on the returned ModelAnnotationText object can be edited to change the displayed text.</summary>
  [DispId(84029453)]
  ModelAnnotationText Text { [DispId(84029453), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that controls the position of the hole or thread note text.&amp;nbsp;When being set, the input point will be projected onto the orientation plane.</summary>
  [DispId(84029454)]
  Point TextPosition { [DispId(84029454), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84029454), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the landing position of the dimension. The point is projected onto the orientation plane.</summary>
  [DispId(84029455)]
  Point LandingPosition { [DispId(84029455), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84029455), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Method that gets the tolerance for the specified hole property.</summary>
  /// <param name="HolePropEnum">
  ///                 <summary>Input HolePropertyEnum value the specifies which tolerance to return.
  /// Valid values are: kHoleDiameterHoleProperty, kHoleDepthHoleProperty, kCBoreDepthHoleProperty, kCBoreDiameterHoleProperty, kCSinkAngleHoleProperty, kCSinkDepthHoleProperty, kCSinkDiameterHoleProperty, kThreadDepthHoleProperty or kTapDrillDiameterHoleProperty.</summary>
  ///             </param>
  /// <returns />
  [DispId(84029456)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Tolerance GetHolePropertyTolerance([In] HolePropertyEnum HolePropEnum);

  /// <summary>Method that gets the tolerance precision for the specified hole property.</summary>
  /// <param name="HolePropEnum">
  ///                 <summary>Input HolePropertyEnum value the specifies which tolerance precision to return.
  /// Valid values are: kHoleDiameterHoleProperty, kHoleDepthHoleProperty, kCBoreDepthHoleProperty, kCBoreDiameterHoleProperty, kCSinkAngleHoleProperty, kCSinkDepthHoleProperty, kCSinkDiameterHoleProperty, kThreadDepthHoleProperty or kTapDrillDiameterHoleProperty</summary>
  ///             </param>
  /// <returns />
  [DispId(84029457)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  int GetHolePropertyTolerancePrecision([In] HolePropertyEnum HolePropEnum);

  /// <summary>Method that sets the tolerance precision for the specified hole property.</summary>
  /// <param name="HolePropEnum">
  ///                 <summary>Input HolePropertyEnum value the specifies which tolerance precision to return.
  /// Valid values are: kHoleDiameterHoleProperty, kHoleDepthHoleProperty, kCBoreDepthHoleProperty, kCBoreDiameterHoleProperty, kCSinkAngleHoleProperty, kCSinkDepthHoleProperty, kCSinkDiameterHoleProperty, kThreadDepthHoleProperty or kTapDrillDiameterHoleProperty.</summary>
  ///             </param>
  /// <param name="Value">
  ///     <summary>Input Long value the specifies the tolerance precision. Valid value range is from 0 to 8.</summary>
  /// </param>
  /// <returns />
  [DispId(84029458)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetHolePropertyTolerancePrecision([In] HolePropertyEnum HolePropEnum, [In] int Value);

  /// <summary>Read-write property that gets and sets whether to use the format and tolerance information from parameters for hole note.
  /// This is only valid for notes to hole features and not notes to thread features. This can easily be determined by checking the value of IsHoleNote property. In other cases the value of this property should be ignored and setting it will fail.</summary>
  [DispId(84029460)]
  bool UseParameterTolerance { [DispId(84029460), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84029460), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that returns the wheather a planer object is valid to be used as an annotation plane for this hole or thread note.</summary>
  /// <param name="pPlane">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(84029461)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsValidAnnotationPlane([MarshalAs(UnmanagedType.IDispatch), In] object pPlane);

  /// <summary>Read-write property that gets and sets whether to use the model measurement units for hole note.
  /// 
  /// This is only valid for notes to hole features and not notes to thread features. This can easily be determined by checking the value of IsHoleNote property. In other cases the value of this property should be ignored and setting it will fail.</summary>
  [DispId(84029462)]
  bool UseModelUnits { [DispId(84029462), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84029462), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that returns whether the tolerance for the specified hole property is enabled or not. This returns True if the hole property tolerance is enabled.</summary>
  /// <param name="HolePropEnum">
  ///                 <summary>Input HolePropertyEnum value the specifies the hole property type.
  /// Valid values are: kHoleDiameterHoleProperty, kHoleDepthHoleProperty, kCBoreDepthHoleProperty, kCBoreDiameterHoleProperty, kCSinkAngleHoleProperty, kCSinkDepthHoleProperty, kCSinkDiameterHoleProperty, kThreadDepthHoleProperty or kTapDrillDiameterHoleProperty</summary>
  ///             </param>
  /// <returns />
  [DispId(84029463)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool GetHolePropertyToleranceStatus([In] HolePropertyEnum HolePropEnum);

  /// <summary>Method that enables/disables the tolerance for the specified hole property.</summary>
  /// <param name="HolePropEnum">
  ///                 <summary>Input HolePropertyEnum value the specifies hole property type.
  /// Valid values are: kHoleDiameterHoleProperty, kHoleDepthHoleProperty, kCBoreDepthHoleProperty, kCBoreDiameterHoleProperty, kCSinkAngleHoleProperty, kCSinkDepthHoleProperty, kCSinkDiameterHoleProperty, kThreadDepthHoleProperty or kTapDrillDiameterHoleProperty.</summary>
  ///             </param>
  /// <param name="Value">
  ///     <summary>Input Boolean value the specifies the enabled  status of the hole property tolerance.</summary>
  /// </param>
  /// <returns />
  [DispId(84029464)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetHolePropertyToleranceStatus([In] HolePropertyEnum HolePropEnum, [In] bool Value);
}
