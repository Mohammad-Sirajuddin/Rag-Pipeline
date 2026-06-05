// Decompiled with JetBrains decompiler
// Type: Inventor.RibFeatures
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

/// <summary>The Part RibFeatures collection object. A is a closed, thin-walled support shape.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("436A627D-919B-4B92-B242-268F7266D8A1")]
[ComImport]
public interface RibFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  RibFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new Rib feature.&amp;nbsp;The newly created RibFeature object is returned.</summary>
  /// <param name="Definition">
  ///     <summary>Input RibDefinition object that defines the rib feature you want to create.  A RibDefinition object can be created using the RibFeatures.CreateDefinition method.  It can also be obtained from an existing RibFeature object.</summary>
  /// </param>
  /// <returns />
  [DispId(83915009)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RibFeature Add([MarshalAs(UnmanagedType.Interface), In] RibDefinition Definition);

  /// <summary>Method that creates a new RibDefinition object.&amp;nbsp;The object created does not represent a rib feature but instead is a representation of the information that defines a rib feature.&amp;nbsp;You can use this object as input to the RibFeatures.Add method to create the actual feature.</summary>
  /// <param name="ProfileCurves">
  ///     <summary>Input ObjectCollection containing the sketch entities that will form the profile of the feature.</summary>
  /// </param>
  /// <param name="IsRib">
  ///     <summary>Input Boolean that specifies whether the sketch profile is projected lateral to the sketch plane (rib) or normal to the sketch plane (web) to create the feature.  A value of True indicates that the profile is projected lateral to the sketch plane.</summary>
  /// </param>
  /// <param name="DirectionReversed">
  ///     <summary>Input Boolean that specifies whether the direction of the profile projection should be reversed. If the profile is projected normal to the sketch plane, setting this property to True causes the profile to be projected in the reverse direction of the sketch normal.  If the profile is projected lateral to the sketch plane, setting this property to True causes the profile to be projected in the reverse direction of the natural normal direction of the base sketch entity. The natural normal of a sketch entity is defined as the cross-product of the vector representing the tangent at that point and the vector representing the sketch normal.</summary>
  /// </param>
  /// <param name="Thickness">
  ///     <summary>Input Variant that defines the thickness of the rib feature. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(83915010)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RibDefinition CreateDefinition(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection ProfileCurves,
    [In] bool IsRib,
    [In] bool DirectionReversed,
    [MarshalAs(UnmanagedType.Struct), In] object Thickness);
}
