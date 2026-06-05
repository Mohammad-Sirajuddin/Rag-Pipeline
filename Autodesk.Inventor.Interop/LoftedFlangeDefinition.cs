// Decompiled with JetBrains decompiler
// Type: Inventor.LoftedFlangeDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The LoftedFlangeDefinition object represents all of the information that defines a lofted flange feature. The LoftedFlangeDefinition object is used in two ways. First it is used as input when creating a lofted flange feature. Second it is used to query and edit existing lofted flange features.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("C16DE191-DEEC-449E-BEF1-1F1220233FB3")]
[ComImport]
public interface LoftedFlangeDefinition
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that provides access to the bend radius of a lofted flange feature.</summary>
  [DispId(151023361)]
  object BendRadius { [DispId(151023361), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(151023361), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Read-write property that defines whether the corner of the lofted flange should converge.</summary>
  [DispId(151023362)]
  bool Converge { [DispId(151023362), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(151023362), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that creates a copy of this LoftedFlangeDefinition object. The new LoftedFlangeDefinition object is independent of any feature. It can edited and used as input to edit an existing feature or to create a new lofted flange feature.</summary>
  /// <returns />
  [DispId(151023363)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  LoftedFlangeDefinition Copy();

  /// <summary>Gets and sets the which side of the sketch entities is the direction for the material to be added.</summary>
  [DispId(151023364)]
  PartFeatureExtentDirectionEnum ExtentDirection { [DispId(151023364), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(151023364), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the parameter controlling the tolerance used to calculate the lofted flange. This will return Nothing in the case where the OutputType property returns kDieFormedLoftedFlange and where the LoftedFlangeDefinition object is not associated with an existing lofted flange.</summary>
  [DispId(151023365)]
  Parameter FacetTolerance { [DispId(151023365), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the technique being used to calculate the shape of the lofted flange. To set the output type use the SetOutputType method.</summary>
  [DispId(151023366)]
  LoftedFlangeOutputTypeEnum OutputType { [DispId(151023366), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent LoftedFlangeFeature object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  LoftedFlangeFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the first of two profiles defining the lofted flange.</summary>
  [DispId(151023367)]
  Path ProfileOne { [DispId(151023367), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151023367), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the second of two profiles defining the lofted flange.</summary>
  [DispId(151023368)]
  Path ProfileTwo { [DispId(151023368), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151023368), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Method that sets the technique that will be used to calculate the lofted flange.</summary>
  /// <param name="OutputType">
  ///     <summary>Constant that defines the how the lofted flange will be calculated. Valid values are kDieFormedLoftedFlange, kPressBrakeChordToleranceLoftedFlange, kPressBrakeFacetAngleLoftedFlange, and kPressBrakeFacetDistanceLoftedFlange.</summary>
  /// </param>
  /// <param name="FacetTolerance">
  ///                 <summary>Optional Variant that defines the tolerance value used when calculating the lofted flange. This only applies to the press brake methods and is ignored if the OutputType argument is kDieFormedLoftedFlange.
  /// This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input and the output type is kPressBrakeChordToleranceLoftedFlange or kPressBrakeFacetDistanceLoftedFlange, the units are centimeters. If the output type is kPressBrakeFacetAngleLoftedFlange, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current length or angle units of the document.</summary>
  ///             </param>
  /// <returns />
  [DispId(151023369)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetOutputType([In] LoftedFlangeOutputTypeEnum OutputType, [MarshalAs(UnmanagedType.Struct), In, Optional] object FacetTolerance);

  /// <summary>Gets and set the UnfoldMethod object that defines how the bends associated with this lofted flange feature are unfolded.</summary>
  [DispId(151023370)]
  UnfoldMethod UnfoldMethod { [DispId(151023370), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151023370), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and set whether the unfold method has been overridden for this feature. Setting this property to False clears the override.&amp;nbsp;Setting the property to True returns a failure.</summary>
  [DispId(151023371)]
  bool IsUnfoldMethodOverridden { [DispId(151023371), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(151023371), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the type of operation used to add the feature to the model.&amp;nbsp;Valid inputs are kNewBodyOperation, kJoinOperation.</summary>
  [DispId(151006724)]
  PartFeatureOperationEnum Operation { [DispId(151006724), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(151006724), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the collection of bodies affected by this feature.&amp;nbsp;If this property is not set for multi-body parts, the default solid body is used as the affected body.</summary>
  [DispId(151006725)]
  ObjectCollection AffectedBodies { [DispId(151006725), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151006725), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets whether to use the document active sheet metal style for the body the feature is in. Set this property is applicable only when the feature is the first feature in a solid body and this can only be set to True from False.</summary>
  [DispId(151014175)]
  bool UseDefaultSheetMetalRule { [DispId(151014175), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(151014175), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the sheet metal style for the body the feature is in. Set this property is applicable only when the feature is the first feature in a solid body. When set this property the default sheet metal rule will be overridden and.</summary>
  [DispId(151014176)]
  SheetMetalStyle SheetMetalRule { [DispId(151014176), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151014176), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }
}
