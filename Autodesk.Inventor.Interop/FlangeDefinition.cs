// Decompiled with JetBrains decompiler
// Type: Inventor.FlangeDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The FlangeDefinition object represents the information that defines a flange feature, not a flange feature.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("3978BB7A-4A07-475B-BD57-13A05A343EDB")]
[ComImport]
public interface FlangeDefinition
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Defines if auto mitering should be performed.</summary>
  [DispId(151011841)]
  bool ApplyAutoMitering { [DispId(151011841), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(151011841), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the bend options associated with this bend feature.</summary>
  [DispId(151011842)]
  BendOptions BendOptions { [DispId(151011842), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151011842), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets how the position of the bend is calculated.</summary>
  [DispId(151011843)]
  BendPositionEnum BendPosition { [DispId(151011843), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(151011843), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the bend radius of a sheet metal flange feature.</summary>
  [DispId(151011844)]
  object BendRadius { [DispId(151011844), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(151011844), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Gets and sets the CornerOptions object that defines how the corners of the bend are modeled.</summary>
  [DispId(151011845)]
  CornerOptions CornerOptions { [DispId(151011845), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151011845), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the EdgeCollection object that contains the edges that are used to define the flange feature.</summary>
  [DispId(151011846)]
  EdgeCollection Edges { [DispId(151011846), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151011846), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the bend angle of a sheet metal flange feature.</summary>
  [DispId(151011847)]
  object FlangeAngle { [DispId(151011847), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(151011847), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Property that returns the PartFeatureExtent object that defines how the height extent of the flange feature is defined.</summary>
  [DispId(151011848)]
  PartFeatureExtent HeightExtent { [DispId(151011848), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the method used to define the height extent.</summary>
  [DispId(151011849)]
  PartFeatureExtentEnum HeightExtentType { [DispId(151011849), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the miter gap size of the flange feature.</summary>
  [DispId(151011850)]
  object MiterGap { [DispId(151011850), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(151011850), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Property that returns the parent FlangeFeature of this FlangeDefinition object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  FlangeFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the UnfoldMethod object that defines how the bends associated with this flange feature are unfolded.</summary>
  [DispId(151011851)]
  UnfoldMethod UnfoldMethod { [DispId(151011851), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151011851), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that returns the PartFeatureExtent object that defines how the default width extent of the flange feature is defined.</summary>
  [DispId(151011852)]
  PartFeatureExtent DefaultWidthExtent { [DispId(151011852), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the method used to define the default width extent.</summary>
  [DispId(151011853)]
  PartFeatureExtentEnum DefaultWidthExtentType { [DispId(151011853), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that creates a copy of this FlangeDefinition object. The new FlangeDefinition object is independent of any feature. It can edited and used as input to edit an existing feature or to create a new flange feature.</summary>
  /// <returns />
  [DispId(151011854)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FlangeDefinition Copy();

  /// <summary>Method that overrides the width extent of the specified physical flange to define a flange that"s centered along the edge and has a defined width.</summary>
  /// <param name="Edge">
  ///                 <summary>The Edge that identifies which flange to set the width extent for. The creation of a single flange feature can result in many physical flanges being added to the part. Each edge specified for the flange feature wll result in a physical flange. The edge specified as input to this argument must be one of the edges that was specified as input to the flange feature and defines which physical flange to set the width extent for.
  /// If the flange already exists you must roll back the model to the point just before the flange feature was created so that the edge exists in the model and can be used as input to this method.</summary>
  ///             </param>
  /// <param name="Width">
  ///     <summary>Input Variant that defines the distance used for the width extent of the flange. This value is used to define that distance. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(151011855)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetCenteredWidthExtent([MarshalAs(UnmanagedType.Interface), In] Edge Edge, [MarshalAs(UnmanagedType.Struct), In] object Width);

  /// <summary>Method that changes the FlangeDefinition object to define a flange whose height is measured by a distance.</summary>
  /// <param name="Distance">
  ///                 <summary>Input Variant that defines the distance used for the height extent of the flange. When the FlangeDefinition object is created it defaults to a distance height extent. This value is used to define that distance.
  /// This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  ///             </param>
  /// <param name="ExtentDirection">
  ///     <summary>Input value from PartFeatureExtentDirectionEnum that defines the direction of the flange. kPositiveExtentDirection indicates that the direction of the flange is on the side of the selected edge. kNegativeExtentDirection indicates the flange is on the opposite side of the select edge. kSymmetricExtentDirection is not valid for a flange direction.</summary>
  /// </param>
  /// <param name="HeightDatumType">
  ///     <summary>Input value from HeightDatumTypeEnum that defines how the height of the flange is defined. There are five options to define the height. Three of these are measured along the flange and two are measured in an orthogonal direction. These are illustrated in the figures below, along with the corresponding option as shown in the Flange dialog. In the examples below the flange distance is 1.00, the angle is 135.0 and the position of the bend is outside of the base face extents.</summary>
  /// </param>
  /// <returns />
  [DispId(151011856)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetDistanceHeightExtent(
    [MarshalAs(UnmanagedType.Struct), In] object Distance,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [In] HeightDatumTypeEnum HeightDatumType);

  /// <summary>Method that changes the FlangeDefinition object to define a flange whose width is defined by the length of the input edge(s). These are the same edges that were specified to define the location of the flanges.</summary>
  /// <param name="Edge">
  ///     <summary>The Edge that identifies which flange to set the width extent for. The creation of a single flange feature can result in many physical flanges being added to the part. Each edge specified for the flange feature wll result in a physical flange. The edge specified as input to this argument must be one of the edges that was specified as input to the flange feature and defines which physical flange to set the width extent for.</summary>
  /// </param>
  /// <returns />
  [DispId(151011857)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetEdgeWidthExtent([MarshalAs(UnmanagedType.Interface), In] Edge Edge);

  /// <summary>Method that overrides the width extent of the specified physical flange to define a flange whose width is defined as being between two entities.</summary>
  /// <param name="Edge">
  ///     <summary>The Edge that identifies which flange to set the width extent for. The creation of a single flange feature can result in many physical flanges being added to the part. Each edge specified for the flange feature wll result in a physical flange. The edge specified as input to this argument must be one of the edges that was specified as input to the flange feature and defines which physical flange to set the width extent for.</summary>
  /// </param>
  /// <param name="FromEntity">
  ///     <summary>Input Object that defines the 'from' extents. This can be a planar Face, WorkPlane, Vertex, or WorkPoint object that intersects the selected edge.</summary>
  /// </param>
  /// <param name="ToEntity">
  ///     <summary>Input Object that defines the 'to' extents. This can be a planar Face, WorkPlane, Vertex, or WorkPoint object that intersects the selected edge.</summary>
  /// </param>
  /// <returns />
  [DispId(151011858)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetFromToWidthExtent([MarshalAs(UnmanagedType.Interface), In] Edge Edge, [MarshalAs(UnmanagedType.IDispatch), In] object FromEntity, [MarshalAs(UnmanagedType.IDispatch), In] object ToEntity);

  /// <summary>Method that changes the FlangeDefinition object to define a flange whose height is measured by a distance. The way the distance is computed for this type of height extent was used in earlier versions of Inventor and is supported in the current versions to support backward compatibility with older models.</summary>
  /// <param name="Distance">
  ///     <summary>Input Variant that defines the distance used for the height extent of the flange. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ExtentDirection">
  ///     <summary>Input value from PartFeatureExtentDirectionEnum that defines the direction of the flange. kPositiveExtentDirection indicates that the direction of the flange is on the side of the selected edge. kNegativeExtentDirection indicates the flange is on the opposite side of the select edge. kSymmetricExtentDirection is not valid for a flange direction.</summary>
  /// </param>
  /// <param name="HeightDatumType">
  ///     <summary>HeightDatumTypeEnum</summary>
  /// </param>
  /// <returns />
  [DispId(151011859)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetLegacyDistanceHeightExtent(
    [MarshalAs(UnmanagedType.Struct), In] object Distance,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [In] HeightDatumTypeEnum HeightDatumType);

  /// <summary>Method that overrides the width extent of the specified physical flange to define a flange whose width is defined with respect to two entities.</summary>
  /// <param name="Edge">
  ///     <summary>The Edge that identifies which flange to set the width extent for. The creation of a single flange feature can result in many physical flanges being added to the part. Each edge specified for the flange feature wll result in a physical flange. The edge specified as input to this argument must be one of the edges that was specified as input to the flange feature and defines which physical flange to set the width extent for.</summary>
  /// </param>
  /// <param name="OffsetEntityOne">
  ///     <summary>Input Object that defines the first entity the distance is measured relative to. This can be a point (WorkPoint or a Vertex object) or a plane (Face or WorkPlane object that is perpendicular to the selected edge).</summary>
  /// </param>
  /// <param name="OffsetDistanceOne">
  ///     <summary>Input Variant that defines the distance of the flange from offset entity one. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="OffsetEntityTwo">
  ///     <summary>Input Object that defines the second entity the distance is measured relative to. This can be a point (WorkPoint or a Vertex object) or a plane (Face or WorkPlane object that is perpendicular to the selected edge).</summary>
  /// </param>
  /// <param name="OffsetDistanceTwo">
  ///     <summary>Input Variant that defines the distance of the flange from offset entity two. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(151011860)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetOffsetWidthExtent(
    [MarshalAs(UnmanagedType.Interface), In] Edge Edge,
    [MarshalAs(UnmanagedType.IDispatch), In] object OffsetEntityOne,
    [MarshalAs(UnmanagedType.Struct), In] object OffsetDistanceOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object OffsetEntityTwo,
    [MarshalAs(UnmanagedType.Struct), In] object OffsetDistanceTwo);

  /// <summary>Method that changes the FlangeDefinition object to define a flange whose height is defined by extending to the specified entity.</summary>
  /// <param name="ToEntity">
  ///     <summary>Input Object that defines the 'To' point. A WorkPoint or Vertex object is valid for input.</summary>
  /// </param>
  /// <param name="Offset">
  ///     <summary>Optional Input Variant that defines the offset distance from the 'To' point. The default value is zero. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(151011861)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToHeightExtent([MarshalAs(UnmanagedType.IDispatch), In] object ToEntity, [MarshalAs(UnmanagedType.Struct), In, Optional] object Offset);

  /// <summary>Method that overrides the width extent of the specified physical flange to define a flange whose width is defined relative to another entity.</summary>
  /// <param name="Edge">
  ///     <summary>The Edge that identifies which flange to set the width extent for. The creation of a single flange feature can result in many physical flanges being added to the part. Each edge specified for the flange feature wll result in a physical flange. The edge specified as input to this argument must be one of the edges that was specified as input to the flange feature and defines which physical flange to set the width extent for.</summary>
  /// </param>
  /// <param name="Width">
  ///     <summary>Input Variant that defines the distance to use for the width extent of the flange. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="OffsetDistance">
  ///     <summary>Input Variant that defines the distance of the flange from the offset entity. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="OffsetEntity">
  ///     <summary>Input Object that defines the entity the distance is measured relative to. This can be a point (WorkPoint or a Vertex object) or a plane (Face or WorkPlane object that is perpendicular to the selected edge).</summary>
  /// </param>
  /// <param name="PositiveDirection">
  ///     <summary>Input Boolean that specifies the side of the offset entity the flange is on.</summary>
  /// </param>
  /// <returns />
  [DispId(151011862)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetWidthOffsetWidthExtent(
    [MarshalAs(UnmanagedType.Interface), In] Edge Edge,
    [MarshalAs(UnmanagedType.Struct), In] object Width,
    [MarshalAs(UnmanagedType.Struct), In] object OffsetDistance,
    [MarshalAs(UnmanagedType.IDispatch), In] object OffsetEntity,
    [In] bool PositiveDirection);

  /// <summary>Method that sets the default width extent to define a flange that"s centered along the edge and has a defined width.</summary>
  /// <param name="Width">
  ///     <summary>Input Variant that defines the distance used for the width extent of the flange. This value is used to define that distance. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(151011863)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetCenteredDefaultWidthExtent([MarshalAs(UnmanagedType.Struct), In] object Width);

  /// <summary>Method that sets the default width extent to define a flange whose width is defined by the length of the input edge(s). These are the same edges that were specified to define the location of the flanges.</summary>
  /// <returns />
  [DispId(151011864)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetEdgeDefaultWidthExtent();

  /// <summary>Method that sets the default width extent to define a flange whose width is defined as being between two entities.</summary>
  /// <param name="FromEntity">
  ///     <summary>Input Object that defines the "from" extents. This can be a planar Face, WorkPlane, Vertex, or WorkPoint object that intersects the selected edge.</summary>
  /// </param>
  /// <param name="ToEntity">
  ///     <summary>Input Object that defines the "to" extents. This can be a planar Face, WorkPlane, Vertex, or WorkPoint object that intersects the selected edge.</summary>
  /// </param>
  /// <returns />
  [DispId(151011865)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetFromToDefaultWidthExtent([MarshalAs(UnmanagedType.IDispatch), In] object FromEntity, [MarshalAs(UnmanagedType.IDispatch), In] object ToEntity);

  /// <summary>Method that sets the default width extent to define a flange whose width is defined with respect to two entities.</summary>
  /// <param name="OffsetEntityOne">
  ///     <summary>Input Object that defines the first entity the distance is measured relative to. This can be a point (WorkPoint or a Vertex object) or a plane (Face or WorkPlane object that is perpendicular to the selected edge).</summary>
  /// </param>
  /// <param name="OffsetDistanceOne">
  ///     <summary>Input Variant that defines the distance of the flange from offset entity one. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="OffsetEntityTwo">
  ///     <summary>Input Object that defines the second entity the distance is measured relative to. This can be a point (WorkPoint or a Vertex object) or a plane (Face or WorkPlane object that is perpendicular to the selected edge).</summary>
  /// </param>
  /// <param name="OffsetDistanceTwo">
  ///     <summary>Input Variant that defines the distance of the flange from offset entity two. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(151011866)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetOffsetDefaultWidthExtent(
    [MarshalAs(UnmanagedType.IDispatch), In] object OffsetEntityOne,
    [MarshalAs(UnmanagedType.Struct), In] object OffsetDistanceOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object OffsetEntityTwo,
    [MarshalAs(UnmanagedType.Struct), In] object OffsetDistanceTwo);

  /// <summary>Method that sets the default width extent for the flange feature to define a flange whose width is defined relative to another entity.</summary>
  /// <param name="Width">
  ///     <summary>Input Variant that defines the distance to use for the width extent of the flange. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="OffsetDistance">
  ///     <summary>Input Variant that defines the distance of the flange from the offset entity. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="OffsetEntity">
  ///     <summary>Input Object that defines the entity the distance is measured relative to. This can be a point (WorkPoint or a Vertex object) or a plane (Face or WorkPlane object that is perpendicular to the selected edge).</summary>
  /// </param>
  /// <param name="PositiveDirection">
  ///     <summary>Input Boolean that specifies the side of the offset entity the flange is on.</summary>
  /// </param>
  /// <returns />
  [DispId(151011867)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetWidthOffsetDefaultWidthExtent(
    [MarshalAs(UnmanagedType.Struct), In] object Width,
    [MarshalAs(UnmanagedType.Struct), In] object OffsetDistance,
    [MarshalAs(UnmanagedType.IDispatch), In] object OffsetEntity,
    [In] bool PositiveDirection);

  /// <summary>Property that returns the PartFeatureExtent object that defines how the width extent of the flange feature is defined.</summary>
  /// <param name="Edge">
  ///     <summary>The Edge object that identifies the physical flange to return the width extent for. The creation of a single flange feature can result in many physical flanges being added to the part. Each edge specified for the flange feature wll result in a physical flange. The edge specified as input to this argument must be one of the edges that was specified as input to the flange feature and defines which physical flange to return the width extent for.</summary>
  /// </param>
  /// <returns />
  [DispId(151011868)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PartFeatureExtent GetWidthExtent([MarshalAs(UnmanagedType.Interface), In] Edge Edge);

  /// <summary>Property that returns the method used to define the width extent.</summary>
  /// <param name="Edge">
  ///     <summary>The Edge object that identifies the physical flange to return the width extent type for. The creation of a single flange feature can result in many physical flanges being added to the part. Each edge specified for the flange feature wll result in a physical flange. The edge specified as input to this argument must be one of the edges that was specified as input to the flange feature and defines which physical flange to return the width extent type for.</summary>
  /// </param>
  /// <param name="HasOverride">
  ///     <summary>Output value that indicates if the width extent is an override extent or not. A value of True indicates that an override exists. A value of False indicates that the default width extent of the Flange feature is being used for this physical flange.</summary>
  /// </param>
  /// <returns />
  [DispId(151011869)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  PartFeatureExtentEnum GetWidthExtentType([MarshalAs(UnmanagedType.Interface), In] Edge Edge, out bool HasOverride);

  /// <summary>Method that removes the override width extent for the specified physical flange.</summary>
  /// <param name="Edge">
  ///     <summary>The Edge object that identifies the physical flange to remove the override width extent for. The creation of a single flange feature can result in many physical flanges being added to the part. Each edge specified for the flange feature wll result in a physical flange. The edge specified as input to this argument must be one of the edges that was specified as input to the flange feature and defines which physical flange to return the width extent type for.</summary>
  /// </param>
  /// <returns />
  [DispId(151011870)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemoveOverrideWidthExtent([MarshalAs(UnmanagedType.Interface), In] Edge Edge);

  /// <summary>Read-write property that gets and set whether the unfold method has been overridden for this feature. Setting this property to False clears the override.&amp;nbsp;Setting the property to True returns a failure.</summary>
  [DispId(151011871)]
  bool IsUnfoldMethodOverridden { [DispId(151011871), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(151011871), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the reference plane(WorkPlane or Face) object that is used to define the flange angle. When set this property the WorkPlane or Face should be parallel to the flange edge, otherwise an error would occur.</summary>
  [DispId(151011872)]
  object FlangeAngleReferencePlane { [DispId(151011872), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; [DispId(151011872), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
}
