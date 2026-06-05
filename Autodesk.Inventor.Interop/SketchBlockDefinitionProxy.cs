// Decompiled with JetBrains decompiler
// Type: Inventor.SketchBlockDefinitionProxy
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>This is an assembly-context proxy object derived from its native definition-context object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("83C558ED-EC43-41A6-8FCB-36461DF6319B")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[DefaultMember("Type")]
[ComImport]
public interface SketchBlockDefinitionProxy
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the object through which this sketch's data content can be persisted.</summary>
  [DispId(83890689)]
  DataIO DataIO { [DispId(83890689), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets name of the sketch.</summary>
  [DispId(83890694)]
  string Name { [DispId(83890694), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(83890694), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets and sets the visibility of the sketch.</summary>
  [DispId(83890695)]
  bool Visible { [DispId(83890695), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83890695), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the collection of all geometric constraints on the sketch.</summary>
  [DispId(83890696)]
  GeometricConstraints GeometricConstraints { [DispId(83890696), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the collection of all dimension constraints on the sketch.</summary>
  [DispId(83890697)]
  DimensionConstraints DimensionConstraints { [DispId(83890697), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the collection of all entities on the sketch, regardless of their type.</summary>
  [DispId(83890698)]
  SketchEntitiesEnumerator SketchEntities { [DispId(83890698), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the SketchArcs collection object.</summary>
  [DispId(83890699)]
  SketchArcs SketchArcs { [DispId(83890699), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the SketchLines collection object. This collection provides access to the existing lines in the sketch and provides functionality to create new lines.</summary>
  [DispId(83890690)]
  SketchLines SketchLines { [DispId(83890690), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the SketchPoints collection object.</summary>
  [DispId(83890691)]
  SketchPoints SketchPoints { [DispId(83890691), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the SketchSplines collection object.</summary>
  [DispId(83890700)]
  SketchSplines SketchSplines { [DispId(83890700), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the collection object. This collection provides access to the existing offset splines in the sketch.</summary>
  [DispId(83890704)]
  SketchOffsetSplines SketchOffsetSplines { [DispId(83890704), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the SketchEllipses collection object.</summary>
  [DispId(83890701)]
  SketchEllipses SketchEllipses { [DispId(83890701), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the SketchEllipticalArcs collection object.</summary>
  [DispId(83890702)]
  SketchEllipticalArcs SketchEllipticalArcs { [DispId(83890702), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the SketchArcs collection object.</summary>
  [DispId(83890703)]
  SketchCircles SketchCircles { [DispId(83890703), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the TextBoxes collection associated with this Sketch.</summary>
  [DispId(83890716)]
  TextBoxes TextBoxes { [DispId(83890716), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that causes the Sketch environment to be invoked with this sketch available for interactive edit.</summary>
  /// <returns />
  [DispId(83890709)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Edit();

  /// <summary>Causes the Sketch environment to be closed and the user interface to return to the previous environment. This is equivalent to the Return command. This method is only valid in the case where this sketch is open for edit within the user interface.</summary>
  /// <returns />
  [DispId(83890711)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExitEdit();

  /// <summary>Method that deletes the sketch. This method is only valid for sketches that are not used by a feature.</summary>
  /// <returns />
  [DispId(83890710)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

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

  /// <summary>Property that gets the collection object.</summary>
  [DispId(83890712)]
  SketchFixedSplines SketchFixedSplines { [DispId(83890712), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the action types valid for this sketch.</summary>
  [DispId(83890713)]
  ActionTypeEnum DisabledActionTypes { [DispId(83890713), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83890713), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that moves a collection of sketch objects by a specified vector. If the Copy argument is set to True, the newly created objects are returned.</summary>
  /// <param name="SketchObjects">
  ///     <summary>Input ObjectCollection that contains the sketch elements to move. The collection must contain at least one object and can be any SketchEntity, a TextBox or an Image.</summary>
  /// </param>
  /// <param name="Vector">
  ///     <summary>Input Vector2d object that defines the delta distance to move the sketch elements.</summary>
  /// </param>
  /// <param name="Copy">
  ///     <summary>Optional input Boolean that specifies whether to copy the sketch elements to the new location or to move them. If not specified, a default value of False is used indicating that the elements will be moved.</summary>
  /// </param>
  /// <param name="RemoveConstraints">
  ///     <summary>Optional input Boolean that specifies whether to remove or retain some of the constraints that constrain the input sketch entities to other geometry. If not specified, a default value of False is used indicating that the constraints will be retained.</summary>
  /// </param>
  /// <returns />
  [DispId(83890714)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectsEnumerator MoveSketchObjects(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection SketchObjects,
    [MarshalAs(UnmanagedType.Interface), In] Vector2d Vector,
    [In] bool Copy = false,
    [In] bool RemoveConstraints = false);

  /// <summary>Method that rotates a collection of sketch objects by a specified angle. If the Copy argument is set to True, the newly created objects are returned.</summary>
  /// <param name="SketchObjects">
  ///     <summary>Input ObjectCollection that contains the sketch elements to rotate. The collection must contain at least one object and can be any SketchEntity, a TextBox or an Image.</summary>
  /// </param>
  /// <param name="CenterPoint">
  ///     <summary>Input Point2d object that defines the center point to rotate the elements about.</summary>
  /// </param>
  /// <param name="Angle">
  ///     <summary>Input Double that defines the angle to rotate the elements by in radians.</summary>
  /// </param>
  /// <param name="Copy">
  ///     <summary>Optional input Boolean that specifies whether to copy the sketch elements to the new location or to rotate them. If not specified, a default value of False is used indicating that the elements will be rotated.</summary>
  /// </param>
  /// <param name="RemoveConstraints">
  ///     <summary>Optional input Boolean that specifies whether to remove or retain some of the constraints that constrain the input sketch entities to other geometry. If not specified, a default value of False is used indicating that the constraints will be retained.</summary>
  /// </param>
  /// <returns />
  [DispId(83890715)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectsEnumerator RotateSketchObjects(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection SketchObjects,
    [MarshalAs(UnmanagedType.Interface), In] Point2d CenterPoint,
    [In] double Angle,
    [In] bool Copy = false,
    [In] bool RemoveConstraints = false);

  /// <summary>Property that returns an enum indicating the constraint status of the sketch entity, signifying whether it is fully constrained, over constrained, or under constrained.</summary>
  [DispId(83890717)]
  ConstraintStatusEnum ConstraintStatus { [DispId(83890717), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and Sets whether to defer the solving of the sketch or not.</summary>
  [DispId(83890718)]
  bool DeferUpdates { [DispId(83890718), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83890718), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that causes the sketch to solve.</summary>
  /// <returns />
  [DispId(83890719)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Solve();

  /// <summary>Property that returns a collection of all images on the sketch.</summary>
  [DispId(83890720)]
  SketchImages SketchImages { [DispId(83890720), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that offsets a sketch entity or a group of connected sketch entities. In both cases, the base sketch entity is first offset by the specified distance and along the specified direction. The base sketch entity is determined as follows: 	*	If only one sketch entity needs to be offset, it will be treated as the base sketch entity. 	*	If a group of end-to-end connected entities need to be offset, the first entity in the group will be treated as the base sketch entity. If this method successfully offsets the specified input sketch entities, the newly created sketch entities are returned.</summary>
  /// <param name="SketchEntities">
  ///     <summary>ObjectCollection that specifies either a single sketch entity or a set of sketch entities that need to be offset. The collection can contain any SketchEntity object except SketchPoint because sketch points cannot be offset. The first entity in the collection is always treated as the base sketch entity. The offset distance (OffsetDistance argument) and the offset direction (NaturalOffsetDirection argument) apply to this base sketch entity. If only one sketch entity needs to be offset, then it should be specified as the only item in the collection and the IncludeConnectedEntities argument should be specified as False. Since the entity specified in the collection is the first and only item in the collection, it will be treated as the base sketch entity. If a group of end-to-end connected sketch entities need to be offset, then they can be specified using one of the following options: 	*	Specifying an exact set of sketch entities to offset. The collection can be used to specify an exact set of sketch entities that need to be offset. The objects in the collection must represent entities that are end-to-end connected and the collection must contain the objects in the order that they are connected. The first entity specified in the collection will be treated as the base sketch entity. 	*	Specifying only the base sketch entity and automatically including connected entities. The base sketch entity should be specified as the only item in the collection. The IncludeConnectedEntities boolean argument should be specified as True to indicate that all entities that form a loop (open or closed) which contains the base sketch entity should be automatically included to be offset. Since only one of the above options to specify a group of connected entities can be used at the same time and not both, if the collection contains multiple entities, it implies that the collection is being used to explicitly specify an exact set of sketch entities to offset, in which case the IncludeConnectedEntities argument should be False. If True is specified, the method will fail and the sketch entities will not be offset.</summary>
  /// </param>
  /// <param name="OffsetDistance">
  ///     <summary>Specifies the offset distance for the base sketch entity (the sketch entity specified by the first item in the SketchEntities collection). Since a group of connected entities that need to be offset will all be offset by the same distance, it implies that the distance value specified by this argument will be used not only for the base sketch entity but also for all the remaining connected sketch entities. Since the offset of the base sketch entity can lie on either side of the base entity, the offset distance in itself does not provide sufficient information regarding the final position for the offset of the base sketch entity. The NaturalOffsetDirection boolean argument can be used to specify one out of the two possible offset directions for the base sketch entity. Thus, the offset distance specified by this argument and the offset direction specified by the NaturalOffsetDirection boolean argument together determine the final position for the offset of the base sketch entity. Once the offset position for the base sketch entity is determined, the offset positions for any other additional connected sketch entities can be inferred.</summary>
  /// </param>
  /// <param name="NaturalOffsetDirection">
  ///     <summary>Value that can be used to specify one out of the two possible offset directions. This argument applies to the base sketch entity (the sketch entity specified by the first item in the SketchEntities collection). The natural offset direction is along the natural normal direction at any point on the base sketch entity which in-turn is defined as the cross-product of the vector representing the tangent at that point and the vector representing the sketch normal. If True is specified, then the points on the offset of the base sketch entity will be positioned in the direction specified by the natural normal at the corresponding points on the original base sketch entity. If False is specified, then the offset of the base sketch entity will be positioned in the direction opposite to that of the natural normal. Thus, this argument determines on which side of the base sketch entity the offset of the base sketch entity will be placed. Since this argument specifies only the offset direction, the OffsetDistance argument has to be used to specify the offset distance along the offset direction specified by this argument. Thus, the offset direction specified by this argument and the offset distance specified by the OffsetDistance argument together determine the final position for the offset of the base sketch entity. Once the offset position for the base sketch entity is determined, the offset positions for any other additional connected sketch entities can be inferred.</summary>
  /// </param>
  /// <param name="IncludeConnectedEntities">
  ///     <summary>Value that specifies whether all entities that form a loop containing the base sketch entity should also be offset. If True is specified, then all loop entities will be offset. But, if the sketch has multiple loops that contain the base sketch entity in which case it will not be possible to uniquely determine a single loop that needs to be offset, only the base sketch entity will be offset. If False is specified, then only the entities specified in the SketchEntities collection will be offset. If True is specified, the SketchEntities collection should contain only one item that corresponds to the base sketch entity, otherwise, if the SketchEntities collection contains multiple entities, then this method will fail and the sketch entities will not be offset. If False is specified, the SketchEntities collection can contain either a single item that corresponds to the base sketch entity or multiple items that correspond to a group of end-to-end connected entities. If the collection contains a single item that corresponds to the base sketch entity, then only this base sketch entity will be offset. On the other hand, if the collection contains multiple items, it implies that the collection is being used to specify an exact set of sketch entities to offset, hence, only those exact set of sketch entities will be offset. If no value is specified for this argument, then a default value of False will be assumed.</summary>
  /// </param>
  /// <param name="CreateOffsetConstraints">
  ///     <summary>Value that specifies whether offset constraints between the original and offset entities should be automatically created. If True is specified, then offset constraints will be automatically created. If False is specified, then offset constraints will not be created. If no value is specified, then a default value of True will be assumed to indicate that the offset constraints will be automatically created.</summary>
  /// </param>
  /// <returns />
  [DispId(83890721)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchEntitiesEnumerator OffsetSketchEntitiesUsingDistance(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection SketchEntities,
    [In] double OffsetDistance,
    [In] bool NaturalOffsetDirection,
    [In] bool IncludeConnectedEntities = false,
    [In] bool CreateOffsetConstraints = true);

  /// <summary>Method that offsets a sketch entity or a group of end-to-end connected sketch entities. In both cases, the offset is first applied to the base sketch entity such that the offset of the base sketch entity passes through the specified offset point on the sketch. The shortest distance of this offset point from the original base sketch entity determines the offset distance.</summary>
  /// <param name="SketchEntities">
  ///                 <summary>ObjectCollection that specifies either a single sketch entity or a set of sketch entities that need to be offset. The collection can contain any SketchEntity object except SketchPoint because sketch points cannot be offset. The first entity in the collection is always treated as the base sketch entity. The offset distance (OffsetDistance argument) and the offset direction (NaturalOffsetDirection argument) apply to this base sketch entity. If only one sketch entity needs to be offset, then it should be specified as the only item in the collection and the IncludeConnectedEntities argument should be specified as False. Since the entity specified in the collection is the first and only item in the collection, it will be treated as the base sketch entity. If a group of end\-to\-end connected sketch entities need to be offset, then they can be specified using one of the following options\: * Specifying an exact set of sketch entities to offset. The collection can be used to specify an exact set of sketch entities that need to be offset. The objects in the collection must represent entities that are end-to-end connected and the collection must contain the objects in the order that they are connected. The first entity specified in the collection will be treated as the base sketch entity. * Specifying only the base sketch entity and automatically including connected entities. The base sketch entity should be specified as the only item in the collection. The IncludeConnectedEntities boolean argument should be specified as True to indicate that all entities that form a loop (open or closed) which contains the base sketch entity should be automatically included to be offset.
  /// Since only one of the above options to specify a group of connected entities can be used at the same time and not both, if the collection contains multiple entities, it implies that the collection is being used to explicitly specify an exact set of sketch entities to offset, in which case the IncludeConnectedEntities argument should be False. If True is specified, the method will fail and the sketch entities will not be offset.</summary>
  ///             </param>
  /// <param name="OffsetPoint">
  ///     <summary>Defines a point on the sketch through which the offset of the base sketch entity (the sketch entity specified by the first item in the SketchEntities collection) should pass. The shortest distance of this point from the base sketch entity is used to determine the offset distance. This offset distance will also be used to offset any other additional connected sketch entities. The location of the point with respect to the base sketch entity determines the position of the offset base sketch entity (i.e. the location of the point determines on which side of the base sketch entity the offset of the base sketch entity will be positioned). Once the offset distance and position for the offset of the base sketch entity are determined, this information is used to determine the position for all other connected sketch entities that need to be offset. Thus, the offset point provides sufficient information to calculate the offset distance as well as the offset direction for all the sketch entities that need to be offset.</summary>
  /// </param>
  /// <param name="IncludeConnectedEntities">
  ///     <summary>Value that specifies whether all entities that form a loop containing the base sketch entity should also be offset. If True is specified, then all loop entities will be offset. But, if the sketch has multiple loops that contain the base sketch entity in which case it will not be possible to uniquely determine a single loop that needs to be offset, only the base sketch entity will be offset. If False is specified, then only the entities specified in the SketchEntities collection will be offset. If True is specified, the SketchEntities collection should contain only one item that corresponds to the base sketch entity, otherwise, if the SketchEntities collection contains multiple entities, then this method will fail and the sketch entities will not be offset. If False is specified, the SketchEntities collection can contain either a single item that corresponds to the base sketch entity or multiple items that correspond to a group of end\-to\-end connected entities. If the collection contains a single item that corresponds to the base sketch entity, then only this base sketch entity will be offset. On the other hand, if the collection contains multiple items, it implies that the collection is being used to specify an exact set of sketch entities to offset, hence, only those exact set of sketch entities will be offset. If no value is specified for this argument, then a default value of False will be assumed.</summary>
  /// </param>
  /// <param name="CreateOffsetConstraints">
  ///     <summary>Value that specifies whether offset constraints between the original and offset entities should be automatically created. If True is specified, then offset constraints will be automatically created. If False is specified, then offset constraints will not be created. If no value is specified, then a default value of True will be assumed to indicate that the offset constraints will be automatically created.</summary>
  /// </param>
  /// <returns />
  [DispId(83890722)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchEntitiesEnumerator OffsetSketchEntitiesUsingPoint(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection SketchEntities,
    [MarshalAs(UnmanagedType.Interface), In] Point2d OffsetPoint,
    [In] bool IncludeConnectedEntities = false,
    [In] bool CreateOffsetConstraints = true);

  /// <summary>Method that creates a new sketch entity by projecting other entities onto the sketch plane. This method performs the same function as the Project Geometry or Project DWG Geometry command according to the Entity you specified.</summary>
  /// <param name="Entity">
  ///     <summary>Input object to project onto the sketch plane. In a part context, valid input includes the various 2d sketch objects, the various 3d sketch objects, Edge, Vertex, WorkAxis, WorkPoints and DWGEntities. WorkPlanes that are perpendicular to the sketch are also valid. In an assembly context (where this method is called on a PlanarSketchProxy object) this method that projects an entity from one part into a sketch in another part. The valid input in this case includes the various 2d sketch proxy objects, the various 3d sketch proxy objects, EdgeProxy, VertexProxy, WorkAxisProxy, and WorkPointProxy objects. WorkPlaneProxy objects that are perpendicular to the sketch are also valid.</summary>
  /// </param>
  /// <returns />
  [DispId(83890723)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchEntity AddByProjectingEntity([MarshalAs(UnmanagedType.IDispatch), In] object Entity);

  /// <summary>Gets and Sets the color for the sketch.</summary>
  [DispId(83890724)]
  Color Color { [DispId(83890724), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83890724), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and Sets the line type override for the sketch.</summary>
  [DispId(83890725)]
  LineTypeEnum LineType { [DispId(83890725), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83890725), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and Sets the line weight override for the sketch.</summary>
  [DispId(83890726)]
  double LineWeight { [DispId(83890726), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83890726), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that returns information regarding the custom line type in use. The method returns a failure if the return value of the LineType property is not kCustomLineType.</summary>
  /// <param name="LineTypeName">
  ///     <summary>Output string that returns the name of the line type.</summary>
  /// </param>
  /// <param name="LineTypeDescription">
  ///     <summary>Output string that returns the \description of the line type.</summary>
  /// </param>
  /// <returns />
  [DispId(83890727)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetCustomLineType([MarshalAs(UnmanagedType.BStr)] out string LineTypeName, [MarshalAs(UnmanagedType.BStr)] out string LineTypeDescription);

  /// <summary>Method that sets a custom line type to the curve from the specified .lin file. The method automatically changes the value of LineType property to kCustomLineType.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input string that specifies the full file name of the *.lin file containing the custom line types.</summary>
  /// </param>
  /// <param name="LineTypeName">
  ///     <summary>Input string that specifies the name of the line type.</summary>
  /// </param>
  /// <param name="ReplaceExisting">
  ///     <summary>Input Boolean that specifies whether to replace the existing line type if a line type of the same name exists. If set to False, and a line type of the same name exists, this method returns an error.</summary>
  /// </param>
  /// <returns />
  [DispId(83890728)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetCustomLineType([MarshalAs(UnmanagedType.BStr), In] string FullFileName, [MarshalAs(UnmanagedType.BStr), In] string LineTypeName, [In] bool ReplaceExisting);

  /// <summary>Method that copies all the contents of the sketch to the \input target sketch.</summary>
  /// <param name="TargetSketch">
  ///     <summary>Sketch object that specifies the target sketch into which the contents of the sketch should be copied.</summary>
  /// </param>
  /// <returns />
  [DispId(83890729)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CopyContentsTo([MarshalAs(UnmanagedType.Interface), In] Sketch TargetSketch);

  /// <summary>Method that creates a straight slot. The sketch entities represent the sketch slot are returned.</summary>
  /// <param name="StartPoint">
  ///     <summary>Input Point2d or SketchPoint object that defines the starting center point of the straight slot.</summary>
  /// </param>
  /// <param name="EndPoint">
  ///     <summary>Input Point2d or SketchPoint object that defines the ending center point of the straight slot.</summary>
  /// </param>
  /// <param name="Width">
  ///     <summary>Input Double that specifies the width of the straight slot in centimeters.</summary>
  /// </param>
  /// <returns />
  [DispId(83890732)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchEntitiesEnumerator AddStraightSlotByCenterToCenter(
    [MarshalAs(UnmanagedType.IDispatch), In] object StartPoint,
    [MarshalAs(UnmanagedType.IDispatch), In] object EndPoint,
    [In] double Width);

  /// <summary>Method that creates a straight slot. The sketch entities represent the sketch slot are returned.</summary>
  /// <param name="StartPoint">
  ///     <summary>Input Point2d or SketchPoint object that defines the overall start point. The overall start point is a midpoint of the first arc of the straight slot.</summary>
  /// </param>
  /// <param name="EndPoint">
  ///     <summary>Input Point2d or SketchPoint object that defines the overall end point. The overall end point is a midpoint of the second arc of the straight slot.</summary>
  /// </param>
  /// <param name="Width">
  ///     <summary>Input Double that specifies the width of the straight slot in centimeters.</summary>
  /// </param>
  /// <returns />
  [DispId(83890733)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchEntitiesEnumerator AddStraightSlotByOverall(
    [MarshalAs(UnmanagedType.IDispatch), In] object StartPoint,
    [MarshalAs(UnmanagedType.IDispatch), In] object EndPoint,
    [In] double Width);

  /// <summary>Method that creates a straight slot. The sketch entities represent the sketch slot are returned.</summary>
  /// <param name="CenterPoint">
  ///     <summary />
  /// </param>
  /// <param name="EndPoint">
  ///     <summary />
  /// </param>
  /// <param name="Width">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(83890734)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchEntitiesEnumerator AddStraightSlotBySlotCenter(
    [MarshalAs(UnmanagedType.IDispatch), In] object CenterPoint,
    [MarshalAs(UnmanagedType.IDispatch), In] object EndPoint,
    [In] double Width);

  /// <summary>Method that creates an arc slot. The sketch entities represent the sketch slot are returned.</summary>
  /// <param name="StartPoint">
  ///     <summary>Input Point2d or SketchPoint object that defines the starting point of the slot’s center-line.</summary>
  /// </param>
  /// <param name="MidPoint">
  ///     <summary>Input Point2d or SketchPoint object that defines a point along the slot’s center-line.</summary>
  /// </param>
  /// <param name="EndPoint">
  ///     <summary>Input Point2d or SketchPoint object that defines the end point of the slot’s center-line.</summary>
  /// </param>
  /// <param name="Width">
  ///     <summary>Input a Double that specifies the width of the arc slot in centimeters.</summary>
  /// </param>
  /// <returns />
  [DispId(83890735)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchEntitiesEnumerator AddArcSlotByThreePointArc(
    [MarshalAs(UnmanagedType.IDispatch), In] object StartPoint,
    [MarshalAs(UnmanagedType.IDispatch), In] object MidPoint,
    [MarshalAs(UnmanagedType.IDispatch), In] object EndPoint,
    [In] double Width);

  /// <summary>Method that creates an arc slot. The sketch entities represent the sketch slot are returned.</summary>
  /// <param name="CenterPoint">
  ///     <summary>Input Point2d or SketchPoint object that defines the center of the slot’s center-line.</summary>
  /// </param>
  /// <param name="StartPoint">
  ///     <summary>Input Point2d or SketchPoint object that defines the start point of the  slot’s center-line.</summary>
  /// </param>
  /// <param name="SweepAngle">
  ///     <summary>Input Double defines the sweep angle of the slot’s center-line in radians. The sweep angle is in a counter-clockwise direction from the start point.</summary>
  /// </param>
  /// <param name="Width">
  ///     <summary>Input Double that specifies the width of the slot in centimeters.</summary>
  /// </param>
  /// <returns />
  [DispId(83890736)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchEntitiesEnumerator AddArcSlotByCenterPointArc(
    [MarshalAs(UnmanagedType.IDispatch), In] object CenterPoint,
    [MarshalAs(UnmanagedType.IDispatch), In] object StartPoint,
    [In] double SweepAngle,
    [In] double Width);

  /// <summary>Read-only property that returns the SketchControlPointSplines collection object.&amp;nbsp;This collection provides access to the existing control point splines in the sketch and provides functionality to create new control point splines.</summary>
  [DispId(83890730)]
  SketchControlPointSplines SketchControlPointSplines { [DispId(83890730), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the SketchEquationCurves collection object.&amp;nbsp;This collection provides access to the existing equation curves in the sketch and provides functionality to create new equation curves.</summary>
  [DispId(83890731)]
  SketchEquationCurves SketchEquationCurves { [DispId(83890731), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that copies sketch entities of the sketch to the input target sketch.</summary>
  /// <param name="SketchEntities">
  ///     <summary>Input ObjectCollection object that specifies the sketch entities being copied.</summary>
  /// </param>
  /// <param name="TargetSketch">
  ///     <summary>Input Sketch object that specifies the target sketch into which the contents of the sketch should be copied.</summary>
  /// </param>
  /// <param name="Position">
  ///     <summary>Optional input Point2d that specifies the position on target sketch to place the copied sketch entities. If not specified the position of the sketch entities in source sketch will be used.</summary>
  /// </param>
  /// <returns />
  [DispId(83890737)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CopyEntitiesTo([MarshalAs(UnmanagedType.Interface), In] ObjectCollection SketchEntities, [MarshalAs(UnmanagedType.Interface), In] Sketch TargetSketch, [MarshalAs(UnmanagedType.Struct), In, Optional] object Position);

  /// <summary>Gets and sets whether the sketch is adaptive or not.</summary>
  [DispId(83924737)]
  bool Adaptive { [DispId(83924737), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83924737), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether the profile is shared or not.</summary>
  [DispId(83924738)]
  bool Shared { [DispId(83924738), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83924738), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that creates new reference sketch geometry as the silhouette on the input face near the input proximity point.</summary>
  /// <param name="Face">
  ///     <summary>Input Face that defines a silhouette edge that can be projected onto the sketch plane.</summary>
  /// </param>
  /// <param name="ProximityPoint">
  ///     <summary>Input that identifies which one of possible multiple results to use. For example, if the input face is a cylinder there are two possible silhouette edges.</summary>
  /// </param>
  /// <returns />
  [DispId(83924740)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchEntity AddBySilhouette([MarshalAs(UnmanagedType.Interface), In] Face Face, [MarshalAs(UnmanagedType.Interface), In] Point ProximityPoint);

  /// <summary>Gets and sets the planar object that defines the planar object the sketch is to be built on.</summary>
  [DispId(83924747)]
  object PlanarEntity { [DispId(83924747), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(83924747), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  /// <summary>Property that returns the geometry that describes the plane the sketch is based on.</summary>
  [DispId(83924748)]
  Plane PlanarEntityGeometry { [DispId(83924748), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the object that defines the X or Y axis of the sketch plane.&amp;nbsp;The AxisIsX property defines whether it is the X or Y axis, and the NaturalAxisDirection property defines the direction of the axis.</summary>
  [DispId(83924741)]
  object AxisEntity { [DispId(83924741), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(83924741), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  /// <summary>Property that gets the geometry that describes the axis entity.</summary>
  [DispId(83924742)]
  Line AxisEntityGeometry { [DispId(83924742), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets if the sketch plane X or Y axis is in the same direction as that defined by axis entity.&amp;nbsp;True indicates the axis direction is in the same direction as the axis.</summary>
  [DispId(83924744)]
  bool NaturalAxisDirection { [DispId(83924744), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83924744), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets if the axis entity defines the X or Y axis.&amp;nbsp;True indicates the axis defines the X-axis.</summary>
  [DispId(83924743)]
  bool AxisIsX { [DispId(83924743), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83924743), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets origin of the sketch. When set this property, the valid object can be a WorkPoint, Vertex or SketchPoint.</summary>
  [DispId(83924745)]
  object OriginPoint { [DispId(83924745), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(83924745), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  /// <summary>Property that gets the geometry that describes the origin point.</summary>
  [DispId(83924746)]
  Point OriginPointGeometry { [DispId(83924746), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that takes a 3D coordinate in model space, projects it onto the sketch plane along the normal of the plane and returns a Point2d object containing the resulting coordinate point in sketch space.</summary>
  /// <param name="ModelCoordinate">
  ///     <summary>Input Point that specifies the point in model space to be transformed into sketch space.</summary>
  /// </param>
  /// <returns />
  [DispId(83924749)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point2d ModelToSketchSpace([MarshalAs(UnmanagedType.Interface), In] Point ModelCoordinate);

  /// <summary>Method that takes a 2D coordinate in sketch space, and returns a Point3d containing the coordinates of the point in model space.</summary>
  /// <param name="SketchCoordinate">
  ///     <summary>Input Point2d that specifies the 2d coordinate in sketch space.</summary>
  /// </param>
  /// <returns />
  [DispId(83924750)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point SketchToModelSpace([MarshalAs(UnmanagedType.Interface), In] Point2d SketchCoordinate);

  /// <summary>Property that returns the transformation from model space to the 2d sketch coordinate space.</summary>
  [DispId(83924757)]
  Matrix ModelToSketchTransform { [DispId(83924757), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the transformation from the 2D sketch coordinate space to model space.</summary>
  [DispId(83924758)]
  Matrix SketchToModelTransform { [DispId(83924758), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the dependent objects of the sketch.</summary>
  [DispId(83924751)]
  ObjectsEnumerator Dependents { [DispId(83924751), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the Profiles collection object.</summary>
  [DispId(83924752)]
  Profiles Profiles { [DispId(83924752), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the referenced sketch in the cases where this sketch was created as a result of a "derive" operation or copied over to the sheet metal flat pattern from the folded model.</summary>
  [DispId(83924754)]
  PlanarSketch ReferencedEntity { [DispId(83924754), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that specifies if the object was created as the result of a derived part.</summary>
  [DispId(83924755)]
  bool HasReferenceComponent { [DispId(83924755), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the ReferenceComponent that resulted in the creation of this feature.</summary>
  [DispId(83924756)]
  ReferenceComponent ReferenceComponent { [DispId(83924756), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that repositions the end-of-part marker relative to the object this method is called from. The argument defines if the end-of-part marker will be positioned just before or just after the object. If the object is contained within another object and is not in the top level of the browser, the positioning of the marker will be relative to the top-level object the calling object is contained within. An example of this case is a sketch that has not been shared and has been consumed by a feature. Another example is a nested work feature.</summary>
  /// <param name="Before">
  ///     <summary>Input Boolean that indicates if the end of part marker should be immediately before or after this work feature. A value of True indicates before and False indicates after.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706472)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetEndOfPart([In] bool Before);

  /// <summary>Gets whether the sketch is consumed or not.</summary>
  [DispId(83924759)]
  bool Consumed { [DispId(83924759), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that updates all the profiles within the sketch.</summary>
  /// <returns />
  [DispId(83924760)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void UpdateProfiles();

  /// <summary>Gets and sets whether the dimensions on the sketch are visible.</summary>
  [DispId(83924761)]
  bool DimensionsVisible { [DispId(83924761), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83924761), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns an enum indicating the current state of the object.</summary>
  [DispId(83924762)]
  HealthStatusEnum HealthStatus { [DispId(83924762), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(83924763)]
  bool VisibleBelowEndOfPart { [DispId(83924763), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83924763), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns whether this object is owned by a feature. This property should return True for sketches that are created as a result of an unfold or refold feature.</summary>
  [DispId(83924764)]
  bool IsOwnedByFeature { [DispId(83924764), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the PartFeature object. This property should return the UnfoldFeature or RefoldFeature object that created the sketch.</summary>
  [DispId(83924765)]
  PartFeature OwnedBy { [DispId(83924765), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ProjectedCuts collection object. This collection provides access to the existing projected cut edges in the sketch and provides functionality to create new projected cut edges.</summary>
  [DispId(83924766)]
  ProjectedCuts ProjectedCuts { [DispId(83924766), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the SketchBlocks collection object. Only the first level sketch blocks in the sketch are returned. Use SketchBlock.ChildBlocks property recursively to get sketch blocks at all levels.</summary>
  [DispId(83924767)]
  SketchBlocks SketchBlocks { [DispId(83924767), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets whether the object is exported. Objects must be marked for export in order for them to be derived.</summary>
  [DispId(83924768)]
  bool Exported { [DispId(83924768), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83924768), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether a sheet metal folded model sketch should be copied over (transposed) to the flat pattern.</summary>
  [DispId(83924769)]
  bool CopyToFlatPattern { [DispId(83924769), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83924769), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets sketch checksum value.</summary>
  [DispId(83924770)]
  int CheckSumValue { [DispId(83924770), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that breaks the link to the source sketch.</summary>
  /// <returns />
  [DispId(84006402)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void BreakLink();

  /// <summary>Method that returns the specified sketch object scoped into this sketch block definition, trimming any portion of the context from any sketch block in which this definition has been instanced. In other words, for the given object, this method returns the corresponding object in the context of this sketch block definition, by trimming the sketch block path.</summary>
  /// <param name="SketchObject">
  ///     <summary>Input object that specifies the object to trim the context of. This can be a SketchEntity, SketchBlock, SketchImage or a TextBox.</summary>
  /// </param>
  /// <returns />
  [DispId(84006401)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.IDispatch)]
  object AdjustContext([MarshalAs(UnmanagedType.IDispatch), In] object SketchObject);

  [DispId(84006403)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchBlockDefinition CopyTo([MarshalAs(UnmanagedType.Interface), In] _Document TargetDocument, [In] bool Reserved = false);

  /// <summary>Property that returns the insertion point of the sketch block definition.</summary>
  [DispId(84006405)]
  SketchPoint InsertionPoint { [DispId(84006405), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets whether the insertion point is visible.</summary>
  [DispId(84006404)]
  bool IsInsertionPointVisible { [DispId(84006404), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84006404), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns whether this sketch block definition is currently referenced within the document.</summary>
  [DispId(84006406)]
  bool IsReferenced { [DispId(84006406), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the description for the sketch block definition.</summary>
  [DispId(84006407)]
  string Description { [DispId(84006407), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(84006407), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets the object in the context of the definition instead of the containing assembly.</summary>
  [DispId(67114033)]
  SketchBlockDefinition NativeObject { [DispId(67114033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ComponentOccurrence that the native object is being referenced through. The returned occurrence is the containing occurrence.</summary>
  [DispId(67114035)]
  ComponentOccurrence ContainingOccurrence { [DispId(67114035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
