// Decompiled with JetBrains decompiler
// Type: Inventor.RibDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>RibDefinition Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComConversionLoss]
[Guid("5B078EF2-5839-4B6A-97D1-BB8F5D9CFD78")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface RibDefinition
{
  /// <summary>Read-write property that gets and sets the solid body affected by the creation of this rib feature.&amp;nbsp;For parts containing multiple solid bodies, this property defaults to the primary solid body of the part, and can be set to any of the other solid bodies.</summary>
  [DispId(84013313)]
  SurfaceBody AffectedBody { [DispId(84013313), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84013313), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Read-write property that gets and sets whether the direction of the profile projection should be reversed. If the profile is projected normal to the sketch plane, setting this property to True causes the profile to be projected in the reverse direction of the.</summary>
  [DispId(84013314)]
  bool DirectionReversed { [DispId(84013314), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84013314), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that provides access to the taper angle of a rib feature.&amp;nbsp;This property is writable when the RibDefinition object has been created using the RibFeatures.CreateDefinition or RibDefinition.Copy methods.</summary>
  [DispId(84013315)]
  IntPtr DraftAngle { [DispId(84013315), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84013315), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Read-write property that gets and sets the draft profile ends value.</summary>
  [DispId(84013316)]
  bool DraftProfileEnds { [DispId(84013316), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84013316), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets whether the rib profile should be extended/trimmed to intersect faces, if necessary.&amp;nbsp;This property defaults to True for a newly created RibDefinition object.</summary>
  [DispId(84013317)]
  bool ExtendProfile { [DispId(84013317), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84013317), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that returns the parameter that corresponds to the distance value for rib feature defined with a finite extent.&amp;nbsp;This property returns a parameter only if the ExtentType is kFiniteRibExtent, else this property returns Nothing. Also, in the case where this is a newly created RibDefinition object or it has been copied from an existing RibDefinition object, this property returns Nothing since there isn’t a parameter created yet.</summary>
  [DispId(84013318)]
  IntPtr ExtentDistance { [DispId(84013318), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the extent type of the rib feature.&amp;nbsp;The possible return values are kFiniteRibExtent and kToNextRibExtent.&amp;nbsp;When the RibDefinition object is initially created, this defaults to kToNextRibExtent.&amp;nbsp;If this property returns kFiniteRibExtent, the ExtentDistance property returns the correspond parameter.&amp;nbsp;Use the SetFiniteExtent and Set ToNextExtent methods to edit the extent type.</summary>
  [DispId(84013319)]
  RibFeatureExtentEnum ExtentType { [DispId(84013319), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets whether the sketch profile is projected lateral to the sketch plane (rib) or normal to the sketch plane (web) to create the feature.&amp;nbsp;A value of True indicates that the profile is projected lateral to the sketch plane.</summary>
  [DispId(84013320)]
  bool IsRib { [DispId(84013320), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84013320), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that returns the parent RibFeature of this RibDefinition object.&amp;nbsp;In the case where this is a newly created RibDefinition object or it has been copied from an existing RibDefinition object, this property will return Nothing because there is not a logical parent for the object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  RibFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets the collection of sketch entities used as the profile for feature creation.</summary>
  [DispId(84013321)]
  ObjectCollection ProfileCurves { [DispId(84013321), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84013321), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that provides access to the thickness of the feature.&amp;nbsp;This property is writable when the RibDefinition object has been created using the RibFeatures.CreateDefinition or RibDefinition.Copy methods.&amp;nbsp;The value can be set using either a doubl.</summary>
  [DispId(84013322)]
  IntPtr Thickness { [DispId(84013322), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84013322), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Read-write property that gets and sets the side of the profile on which to apply the thickness.&amp;nbsp;This property defaults to kSymmetricExtentDirection for a newly created RibDefinition object.</summary>
  [DispId(84013323)]
  PartFeatureExtentDirectionEnum ThicknessDirection { [DispId(84013323), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84013323), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that creates a copy of this RibDefinition object. The new RibDefinition object is independent of any feature. It can be edited and used as input to edit an existing feature or to create a new Rib feature.
  /// One typical use of this method is when you need to make several changes to an existing Rib feature. If you edit the RibDefinition object associated with the Rib feature, the feature will recompute after each edit. It’s more efficient to make a copy, edit the copy, and then assign the copy to the feature. This will result in a single recompute.
  /// 
  /// The RibFeatures.CreateDefinition method can also be used to create an independent RibDefinition object. The difference is that one created with the Copy method will have the same initial values as the object is was copied from. One that’s created with the CreateDefinition method will be initialized to predefined default values. </summary>
  /// <returns />
  [DispId(84013324)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RibDefinition Copy();

  /// <summary>Method that gets the plane at which the input thickness is held.</summary>
  /// <param name="HoldThicknessAt">
  ///     <summary>Output RibThicknessPlaneEnum that defines the plane at which the thickness should be held.  Valid returns values are kRibThicknessAtSketchPlane, kRibThicknessAtRoot and kRibThicknessAtNeutralGeometry. If kRibThicknessAtNeutralGeometry is returned, the NeutralGeometry argument returns the correposnig geometry.</summary>
  /// </param>
  /// <param name="NeutralGeometry">
  ///     <summary>Output object that specifies the neutral geometry if the HoldThicknessAt argument returns kRibThicknessAtNeutralGeometry.  Else, this argument returns Nothing.</summary>
  /// </param>
  /// <returns />
  [DispId(84013325)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetThicknessPlane(out RibThicknessPlaneEnum HoldThicknessAt, [MarshalAs(UnmanagedType.IDispatch)] out object NeutralGeometry);

  /// <summary>Method that sets the plane at which the input thickness is held.</summary>
  /// <param name="HoldThicknessAt">
  ///     <summary>Input RibThicknessPlaneEnum that defines the plane at which the thickness should be held.  Valid inputs are kRibThicknessAtSketchPlane, kRibThicknessAtRoot and kRibThicknessAtNeutralGeometry. If kRibThicknessAtNeutralGeometry is provided as input, the NeutralGeometry argument must also be provided, else the method will fail.</summary>
  /// </param>
  /// <param name="NeutralGeometry">
  ///     <summary>Optional input object that specifies the neutral geometry if the HoldThicknessAt argument is specified to be kRibThicknessAtNeutralGeometry.</summary>
  /// </param>
  /// <returns />
  [DispId(84013328)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetThicknessPlane([In] RibThicknessPlaneEnum HoldThicknessAt, [MarshalAs(UnmanagedType.Struct), In, Optional] object NeutralGeometry);

  /// <summary>Method that sets the extent type to be a finite distance.</summary>
  /// <param name="Distance">
  ///     <summary>Input Variant that defines the distance associated with the extent of the rib feature. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(84013326)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetFiniteExtent([MarshalAs(UnmanagedType.Struct), In] object Distance);

  /// <summary>Method that sets the extent type to be ‘to next’ (i.e. it terminates on the next face).</summary>
  /// <returns />
  [DispId(84013327)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToNextExtent();

  /// <summary>Read-only property that returns the BossSets collection object containing boss definitions of the rib feature.</summary>
  [DispId(84013329)]
  BossSets BossSets { [DispId(84013329), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
