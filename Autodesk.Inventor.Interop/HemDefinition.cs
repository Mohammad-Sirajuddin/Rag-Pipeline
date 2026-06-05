// Decompiled with JetBrains decompiler
// Type: Inventor.HemDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The HemDefinition object represents all of the information that defines a hem feature.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("532E5229-0B80-4B9B-968F-69BC150C59CC")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface HemDefinition
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the bend options associated with this contour flange feature.</summary>
  [DispId(151014401)]
  BendOptions BendOptions { [DispId(151014401), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151014401), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the EdgeCollection object that contains the edges that are used to define the hem feature.</summary>
  [DispId(151014402)]
  EdgeCollection Edges { [DispId(151014402), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151014402), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that returns the method used to define the type of hem.</summary>
  [DispId(151014403)]
  HemTypeEnum HemType { [DispId(151014403), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the HemTypeDefinition object that defines the type of hem.</summary>
  [DispId(151014404)]
  object HemTypeDefinition { [DispId(151014404), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent HemFeature of this HemDefinition object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  HemFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the UnfoldMethod object that defines how the bends associated with this contour flange feature are unfolded.</summary>
  [DispId(151014405)]
  UnfoldMethod UnfoldMethod { [DispId(151014405), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151014405), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that returns the method used to define the width extent.</summary>
  [DispId(151014406)]
  PartFeatureExtentEnum WidthExtentType { [DispId(151014406), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the PartFeatureExtent object that defines how the width extent of the hem feature is defined.</summary>
  [DispId(151014407)]
  PartFeatureExtent WidthExtent { [DispId(151014407), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the side of the part that the hem is on.</summary>
  [DispId(151014408)]
  bool IsOnEdgeSide { [DispId(151014408), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(151014408), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that creates a copy of this HemDefinition object.</summary>
  /// <returns />
  [DispId(151014409)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HemDefinition Copy();

  /// <summary>Method that changes the HemDefinition object to define a hem whose shape has a double bend.</summary>
  /// <param name="Gap">
  ///     <summary />
  /// </param>
  /// <param name="Length">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(151014412)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetDoubleHemType([MarshalAs(UnmanagedType.Struct), In] object Gap, [MarshalAs(UnmanagedType.Struct), In] object Length);

  /// <summary>Method that changes the HemDefinition object to define a hem whose shape has a rolled bend.</summary>
  /// <param name="Radius">
  ///     <summary>Input Variant that defines the radius of the hem. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="Angle">
  ///     <summary>Input Variant that defines the angle of the hem. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(151014411)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetRolledHemType([MarshalAs(UnmanagedType.Struct), In] object Radius, [MarshalAs(UnmanagedType.Struct), In] object Angle);

  /// <summary>Method that changes the HemDefinition object to define a hem whose shape has a single bend.</summary>
  /// <param name="Gap">
  ///     <summary>Input Variant that defines the gap of the hem. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="Length">
  ///     <summary>Input Variant that defines the length of the hem. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(151014410)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetSingleHemType([MarshalAs(UnmanagedType.Struct), In] object Gap, [MarshalAs(UnmanagedType.Struct), In] object Length);

  /// <summary>Method that changes the HemDefinition object to define a hem whose shape has a teardrop bend.</summary>
  /// <param name="Radius">
  ///     <summary>Input Variant that defines the radius of the hem. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="Angle">
  ///     <summary>Input Variant that defines the angle of the hem. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(151014413)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetTeardropHemType([MarshalAs(UnmanagedType.Struct), In] object Radius, [MarshalAs(UnmanagedType.Struct), In] object Angle);

  /// <summary>Method that changes the HemDefinition object to define a hem that's centered along the edge and has a defined width.</summary>
  /// <param name="Width">
  ///     <summary>Input Variant that defines the distance used for the width extent of the hem. This value is used to define that distance. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(151014414)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetCenteredWidthExtent([MarshalAs(UnmanagedType.Struct), In] object Width);

  /// <summary>Method that changes the ContourFlangeDefinition object to define a hem whose width is defined by the length of the input edge(s). These are the same edges that were specified to define the location of the hems.</summary>
  /// <returns />
  [DispId(151014415)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetEdgeWidthExtent();

  /// <summary>Method that changes the FlangeDefinition object to define a hem whose width is defined as being between two entities.</summary>
  /// <param name="FromEntity">
  ///     <summary>Input Object that defines the 'from' extents. This can be a planar Face, WorkPlane, Vertex, or WorkPoint object that intersects the selected edge.</summary>
  /// </param>
  /// <param name="ToEntity">
  ///     <summary>Input Object that defines the 'to' extents. This can be a planar Face, WorkPlane, Vertex, or WorkPoint object that intersects the selected edge.</summary>
  /// </param>
  /// <returns />
  [DispId(151014416)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetFromToWidthExtent([MarshalAs(UnmanagedType.IDispatch), In] object FromEntity, [MarshalAs(UnmanagedType.IDispatch), In] object ToEntity);

  /// <summary>Method that changes the HemDefinition object to define a hem whose width is defined with respect to two entities.</summary>
  /// <param name="OffsetEntityOne">
  ///     <summary>Input Object that defines the first entity the distance is measured relative to. This can be a point (WorkPoint or a Vertex object) or a plane (Face or WorkPlane object that is perpendicular to the selected edge).</summary>
  /// </param>
  /// <param name="OffsetDistanceOne">
  ///     <summary>Input Variant that defines the distance of the hem from offset entity one. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="OffsetEntityTwo">
  ///     <summary>Input Object that defines the second entity the distance is measured relative to. This can be a point (WorkPoint or a Vertex object) or a plane (Face or WorkPlane object that is perpendicular to the selected edge).</summary>
  /// </param>
  /// <param name="OffsetDistanceTwo">
  ///     <summary>Input Variant that defines the distance of the hem from offset entity two. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(151014417)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetOffsetWidthExtent(
    [MarshalAs(UnmanagedType.IDispatch), In] object OffsetEntityOne,
    [MarshalAs(UnmanagedType.Struct), In] object OffsetDistanceOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object OffsetEntityTwo,
    [MarshalAs(UnmanagedType.Struct), In] object OffsetDistanceTwo);

  /// <summary>Method that changes the ContourFlangeDefinition object to define a hem whose width is defined relative to another entity.</summary>
  /// <param name="Width">
  ///     <summary>Input Variant that defines the distance to use for the width extent of the hem. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="OffsetDistance">
  ///     <summary>Input Variant that defines the distance of the hem from the offset entity. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="OffsetEntity">
  ///     <summary>Input Object that defines the entity the distance is measured relative to. This can be a point (WorkPoint or a Vertex object) or a plane (Face or WorkPlane object that is perpendicular to the selected edge).</summary>
  /// </param>
  /// <param name="PositiveDirection">
  ///     <summary>Input Boolean that specifies the side of the offset entity the hem is on.</summary>
  /// </param>
  /// <returns />
  [DispId(151014418)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetWidthOffsetWidthExtent(
    [MarshalAs(UnmanagedType.Struct), In] object Width,
    [MarshalAs(UnmanagedType.Struct), In] object OffsetDistance,
    [MarshalAs(UnmanagedType.IDispatch), In] object OffsetEntity,
    [In] bool PositiveDirection);

  /// <summary>Read-write property that gets and set whether the unfold method has been overridden for this feature. Setting this property to False clears the override.&amp;nbsp;Setting the property to True returns a failure.</summary>
  [DispId(151014419)]
  bool IsUnfoldMethodOverridden { [DispId(151014419), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(151014419), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
