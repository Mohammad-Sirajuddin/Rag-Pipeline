// Decompiled with JetBrains decompiler
// Type: Inventor.ContourFlangeDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The ContourFlangeDefinition object represents all of the information that defines a contour flange feature.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("8D389B94-12D9-4150-BC67-B64B560E743F")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface ContourFlangeDefinition
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Defines if auto mitering should be performed.</summary>
  [DispId(151014145)]
  bool ApplyAutoMitering { [DispId(151014145), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(151014145), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the bend options associated with this contour flange feature.</summary>
  [DispId(151014146)]
  BendOptions BendOptions { [DispId(151014146), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151014146), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the bend radius of a contour flange feature.</summary>
  [DispId(151014148)]
  object BendRadius { [DispId(151014148), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(151014148), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Gets and sets the CornerOptions object that defines how the corners of the contour flange are modeled.</summary>
  [DispId(151014149)]
  CornerOptions CornerOptions { [DispId(151014149), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151014149), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the EdgeCollection object that contains the edges that are used to define the contour flange feature.</summary>
  [DispId(151014147)]
  EdgeCollection Edges { [DispId(151014147), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151014147), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the extent direction which indicates which side of the sketch the projection of the flange is in.</summary>
  [DispId(151014150)]
  PartFeatureExtentDirectionEnum ExtentDirection { [DispId(151014150), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(151014150), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the miter gap size of the Contour flange feature.</summary>
  [DispId(151014151)]
  object MiterGap { [DispId(151014151), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(151014151), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Property that returns the parent ContourFlangeFeature of this ContourFlangeDefinition object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ContourFlangeFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the Path object that defines the shape of the contour flange.</summary>
  [DispId(151014152)]
  Path Path { [DispId(151014152), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151014152), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the UnfoldMethod object that defines how the bends associated with this contour flange feature are unfolded.</summary>
  [DispId(151014153)]
  UnfoldMethod UnfoldMethod { [DispId(151014153), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151014153), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that returns the method used to define the width extent.</summary>
  [DispId(151014154)]
  PartFeatureExtentEnum DefaultWidthExtentType { [DispId(151014154), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the PartFeatureExtent object that defines how the width extent of the contour flange feature is defined.</summary>
  [DispId(151014155)]
  PartFeatureExtent DefaultWidthExtent { [DispId(151014155), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Specifies if the existing faces will be extended to the bend or if a perpendicular section should be created to connect to the bend.</summary>
  [DispId(151014156)]
  bool ExtendFaces { [DispId(151014156), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(151014156), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that creates a copy of this ContourFlangeDefinition object.</summary>
  /// <returns />
  [DispId(151014157)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ContourFlangeDefinition Copy();

  /// <summary>Method that changes the ContourFlangeDefinition object to define a contour flange that's centered along the edge and has a defined width.</summary>
  /// <param name="Edge">
  ///     <summary>The Edge that identifies which physical contour flange to set the width extent for. The creation of a single contour flange feature can result in many physical contour flanges being added to the part. Each edge specified for the contour flange feature wll result in a physical contour flange. The edge specified as input to this argument must be one of the edges that was specified as input to the contour flange feature and defines which physical contour flange to set the width extent for.</summary>
  /// </param>
  /// <param name="Width">
  ///     <summary>Input Variant that defines the distance used for the width extent of the contour flange. This value is used to define that distance. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(151014158)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetCenteredWidthExtent([MarshalAs(UnmanagedType.Interface), In] Edge Edge, [MarshalAs(UnmanagedType.Struct), In] object Width);

  /// <summary>Method that changes the ContourFlangeDefinition object to define a contour flange whose width is defined by a distance from the input Profile.</summary>
  /// <param name="Distance">
  ///     <summary>Defines the length of the extrusion. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ExtentDirection">
  ///     <summary>Constant that indicates which side of the sketch plane to exend the flange to. Valid input is kPositiveExtentDirection, kNegativeExtentDirection, or kSymmetricExtentDirection. kPositiveExtentDirection defines the offset direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <returns />
  [DispId(151014159)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetDistanceExtent([MarshalAs(UnmanagedType.Struct), In] object Distance, [In] PartFeatureExtentDirectionEnum ExtentDirection);

  /// <summary>Method that changes the ContourFlangeDefinition object to define a contour flange whose width is defined by the length of the input edge(s). These are the same edges that were specified to define the location of the contour flanges.</summary>
  /// <param name="Edge">
  ///     <summary>he Edge that identifies which physical contour flange to set the width extent for. The creation of a single contour flange feature can result in many physical contour flanges being added to the part. Each edge specified for the contour flange feature wll result in a physical contour flange. The edge specified as input to this argument must be one of the edges that was specified as input to the contour flange feature and defines which physical contour flange to set the width extent for.</summary>
  /// </param>
  /// <returns />
  [DispId(151014160)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetEdgeWidthExtent([MarshalAs(UnmanagedType.Interface), In] Edge Edge);

  /// <summary>Method that changes the ContourFlangeDefinition object to define a contour flange whose width is defined as being between two entities.</summary>
  /// <param name="Edge">
  ///     <summary>The Edge that identifies which physical contour flange to set the width extent for. The creation of a single contour flange feature can result in many physical contour flanges being added to the part. Each edge specified for the contour flange feature wll result in a physical contour flange. The edge specified as input to this argument must be one of the edges that was specified as input to the contour flange feature and defines which physical contour flange to set the width extent for.</summary>
  /// </param>
  /// <param name="FromEntity">
  ///     <summary>Input Object that defines the 'from' extents. This can be a planar Face, WorkPlane, Vertex, or WorkPoint object that intersects the selected edge.</summary>
  /// </param>
  /// <param name="ToEntity">
  ///     <summary>Input Object that defines the 'to' extents. This can be a planar Face, WorkPlane, Vertex, or WorkPoint object that intersects the selected edge.</summary>
  /// </param>
  /// <returns />
  [DispId(151014161)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetFromToWidthExtent([MarshalAs(UnmanagedType.Interface), In] Edge Edge, [MarshalAs(UnmanagedType.IDispatch), In] object FromEntity, [MarshalAs(UnmanagedType.IDispatch), In] object ToEntity);

  /// <summary>Method that changes the ContourFlangeDefinition object to define a contour flange whose width is defined with respect to two entities.</summary>
  /// <param name="Edge">
  ///     <summary>The Edge that identifies which physical contour flange to set the width extent for. The creation of a single contour flange feature can result in many physical contour flanges being added to the part. Each edge specified for the contour flange feature wll result in a physical contour flange. The edge specified as input to this argument must be one of the edges that was specified as input to the contour flange feature and defines which physical contour flange to set the width extent for.</summary>
  /// </param>
  /// <param name="OffsetEntityOne">
  ///     <summary>Input Object that defines the first entity the distance is measured relative to. This can be a point (WorkPoint or a Vertex object) or a plane (Face or WorkPlane object that is perpendicular to the selected edge).</summary>
  /// </param>
  /// <param name="OffsetDistanceOne">
  ///     <summary>Input Variant that defines the distance of the contour flange from offset entity one. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="OffsetEntityTwo">
  ///     <summary>Input Object that defines the second entity the distance is measured relative to. This can be a point (WorkPoint or a Vertex object) or a plane (Face or WorkPlane object that is perpendicular to the selected edge).</summary>
  /// </param>
  /// <param name="OffsetDistanceTwo">
  ///     <summary>Input Variant that defines the distance of the contour flange from offset entity two. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(151014162)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetOffsetWidthExtent(
    [MarshalAs(UnmanagedType.Interface), In] Edge Edge,
    [MarshalAs(UnmanagedType.IDispatch), In] object OffsetEntityOne,
    [MarshalAs(UnmanagedType.Struct), In] object OffsetDistanceOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object OffsetEntityTwo,
    [MarshalAs(UnmanagedType.Struct), In] object OffsetDistanceTwo);

  /// <summary>Method that changes the ContourFlangeDefinition object to define a contour flange whose width is defined relative to another entity.</summary>
  /// <param name="Edge">
  ///     <summary>The Edge that identifies which physical contour flange to set the width extent for. The creation of a single contour flange feature can result in many physical contour flanges being added to the part. Each edge specified for the contour flange feature wll result in a physical contour flange. The edge specified as input to this argument must be one of the edges that was specified as input to the contour flange feature and defines which physical contour flange to set the width extent for.</summary>
  /// </param>
  /// <param name="Width">
  ///     <summary>Input Variant that defines the distance to use for the width extent of the contour flange. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="OffsetDistance">
  ///     <summary>Input Variant that defines the distance of the contour flange from the offset entity. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="OffsetEntity">
  ///     <summary>Input Object that defines the entity the distance is measured relative to. This can be a point (WorkPoint or a Vertex object) or a plane (Face or WorkPlane object that is perpendicular to the selected edge).</summary>
  /// </param>
  /// <param name="PositiveDirection">
  ///     <summary>Input Boolean that specifies the side of the offset entity the contour flange is on.</summary>
  /// </param>
  /// <returns />
  [DispId(151014163)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetWidthOffsetWidthExtent(
    [MarshalAs(UnmanagedType.Interface), In] Edge Edge,
    [MarshalAs(UnmanagedType.Struct), In] object Width,
    [MarshalAs(UnmanagedType.Struct), In] object OffsetDistance,
    [MarshalAs(UnmanagedType.IDispatch), In] object OffsetEntity,
    [In] bool PositiveDirection);

  /// <summary>Method that sets the default width extent to define a contour flange that"s centered along the edge and has a defined width.</summary>
  /// <param name="Width">
  ///     <summary>Input Variant that defines the distance used for the width extent of the contour flange. This value is used to define that distance. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(151014164)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetCenteredDefaultWidthExtent([MarshalAs(UnmanagedType.Struct), In] object Width);

  /// <summary>Method that sets the default width extent to define a contour flange whose width is defined by the length of the input edge(s). These are the same edges that were specified to define the location of the contour flanges.</summary>
  /// <returns />
  [DispId(151014166)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetEdgeDefaultWidthExtent();

  /// <summary>Method that sets the default width extent to define a contour flange whose width is defined as being between two entities.</summary>
  /// <param name="FromEntity">
  ///     <summary>Input Object that defines the "from" extents. This can be a planar Face, WorkPlane, Vertex, or WorkPoint object that intersects the selected edge.</summary>
  /// </param>
  /// <param name="ToEntity">
  ///     <summary>Input Object that defines the "to" extents. This can be a planar Face, WorkPlane, Vertex, or WorkPoint object that intersects the selected edge.</summary>
  /// </param>
  /// <returns />
  [DispId(151014167)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetFromToDefaultWidthExtent([MarshalAs(UnmanagedType.IDispatch), In] object FromEntity, [MarshalAs(UnmanagedType.IDispatch), In] object ToEntity);

  /// <summary>Method that sets the default width extent to define a contor flange whose width is defined with respect to two entities.</summary>
  /// <param name="OffsetEntityOne">
  ///     <summary>Input Object that defines the first entity the distance is measured relative to. This can be a point (WorkPoint or a Vertex object) or a plane (Face or WorkPlane object that is perpendicular to the selected edge).</summary>
  /// </param>
  /// <param name="OffsetDistanceOne">
  ///     <summary>Input Variant that defines the distance of the contour flange from offset entity one. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="OffsetEntityTwo">
  ///     <summary>Input Object that defines the second entity the distance is measured relative to. This can be a point (WorkPoint or a Vertex object) or a plane (Face or WorkPlane object that is perpendicular to the selected edge).</summary>
  /// </param>
  /// <param name="OffsetDistanceTwo">
  ///     <summary>Input Variant that defines the distance of the contour flange from offset entity two. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(151014168)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetOffsetDefaultWidthExtent(
    [MarshalAs(UnmanagedType.IDispatch), In] object OffsetEntityOne,
    [MarshalAs(UnmanagedType.Struct), In] object OffsetDistanceOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object OffsetEntityTwo,
    [MarshalAs(UnmanagedType.Struct), In] object OffsetDistanceTwo);

  /// <summary>Method that sets the default width extent for the contor flange feature to define a contour flange whose width is defined relative to another entity.</summary>
  /// <param name="Width">
  ///     <summary>Input Variant that defines the distance to use for the width extent of the contour flange. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="OffsetDistance">
  ///     <summary>Input Variant that defines the distance of the contour flange from the offset entity. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="OffsetEntity">
  ///     <summary>Input Object that defines the entity the distance is measured relative to. This can be a point (WorkPoint or a Vertex object) or a plane (Face or WorkPlane object that is perpendicular to the selected edge).</summary>
  /// </param>
  /// <param name="PositiveDirection">
  ///     <summary>Input Boolean that specifies the side of the offset entity the contour flange is on.</summary>
  /// </param>
  /// <returns />
  [DispId(151014169)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetWidthOffsetDefaultWidthExtent(
    [MarshalAs(UnmanagedType.Struct), In] object Width,
    [MarshalAs(UnmanagedType.Struct), In] object OffsetDistance,
    [MarshalAs(UnmanagedType.IDispatch), In] object OffsetEntity,
    [In] bool PositiveDirection);

  /// <summary>Property that returns the PartFeatureExtent object that defines how the width extent of the specified physical contour flange is defined.</summary>
  /// <param name="Edge">
  ///     <summary>The Edge object that identifies the physical contour flange to return the width extent for. The creation of a single contour flange feature can result in many physical contour flanges being added to the part. Each edge specified for the contour flange feature wll result in a physical contour flange. The edge specified as input to this argument must be one of the edges that was specified as input to the contour flange feature and defines which physical contour flange to return the width extent for.</summary>
  /// </param>
  /// <returns />
  [DispId(151014170)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PartFeatureExtent GetWidthExtent([MarshalAs(UnmanagedType.Interface), In] Edge Edge);

  /// <summary>Property that returns the method used to define the width extent. The valid values for this property are kWidthEdgeExtent, kWidthWidthExtent, kWidthOffsetExtent, and kWidthFromToExtent.</summary>
  /// <param name="Edge">
  ///     <summary>The Edge object that identifies the physical contour flange to return the width extent type for. The creation of a single contour flange feature can result in many physical contour flanges being added to the part. Each edge specified for the contour flange feature wll result in a physical contour flange. The edge specified as input to this argument must be one of the edges that was specified as input to the contour flange feature and defines which physical contour flange to return the width extent type for.</summary>
  /// </param>
  /// <param name="HasOverride">
  ///     <summary>Output value that indicates if the width extent is an override extent or not. A value of True indicates that an override exists. A value of False indicates that the default width extent of the Flange feature is being used for this physical flange.</summary>
  /// </param>
  /// <returns />
  [DispId(151014171)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  PartFeatureExtentEnum GetWidthExtentType([MarshalAs(UnmanagedType.Interface), In] Edge Edge, out bool HasOverride);

  /// <summary>Read-write property that gets and set whether the unfold method has been overridden for this feature. Setting this property to False clears the override.&amp;nbsp;Setting the property to True returns a failure.</summary>
  [DispId(151014172)]
  bool IsUnfoldMethodOverridden { [DispId(151014172), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(151014172), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the type of operation used to add the feature to the model.&amp;nbsp;Valid inputs are kNewBodyOperation, kJoinOperation.</summary>
  [DispId(151014173)]
  PartFeatureOperationEnum Operation { [DispId(151014173), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(151014173), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the collection of bodies affected by this feature.&amp;nbsp;If this property is not set for multi-body parts, the default solid body is used as the affected body.</summary>
  [DispId(151014174)]
  ObjectCollection AffectedBodies { [DispId(151014174), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151014174), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets whether to use the document active sheet metal style for the body the feature is in. Set this property is applicable only when the feature is the first feature in a solid body and this can only be set to True from False.</summary>
  [DispId(151014175)]
  bool UseDefaultSheetMetalRule { [DispId(151014175), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(151014175), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the sheet metal style for the body the feature is in. Set this property is applicable only when the feature is the first feature in a solid body. When set this property the default sheet metal rule will be overridden and.</summary>
  [DispId(151014176)]
  SheetMetalStyle SheetMetalRule { [DispId(151014176), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151014176), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-only property that returns the PartFeatureExtent object that defines how the second distance width extent of the contour flange feature is defined.</summary>
  [DispId(151014177)]
  PartFeatureExtent DistanceWidthExtentTwo { [DispId(151014177), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that sets the second direction extent(Distance B) for the distance width extent of the ContourFlangeDefinition.</summary>
  /// <param name="Distance">
  ///     <summary>Input Variant that defines the length of the contour flange in the other direction for an asymmetric extent.  This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(151014178)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetDistanceWidthExtentTwo([MarshalAs(UnmanagedType.Struct), In] object Distance);

  /// <summary>Read-only property that returns whether the distance width extent is asymmetric or not.</summary>
  [DispId(151014179)]
  bool IsDistanceWidthExtentAsymmetric { [DispId(151014179), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
