// Decompiled with JetBrains decompiler
// Type: Inventor.WorkPointProxy
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>This is an assembly-context proxy object derived from its native definition-context object.</summary>
[Guid("3CBE8AA7-3D92-11D5-8DEE-0010B541CAA8")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface WorkPointProxy
{
  /// <summary>Specifies whether the work point is adaptive.</summary>
  [DispId(83893505)]
  bool Adaptive { [DispId(83893505), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83893505), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property returning the parent &lt;link Inventor::ComponentDefinition, ComponentDefinition&gt; object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ComponentDefinition Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Boolean property that returns whether the work point is a construction work point or not. A construction work point is hidden from the user and is not displayed graphically or listed in the browser. Some properties and methods of the WorkPoint object will behave differently for a construction work point. These are Adaptive, Name, and Visible.</summary>
  [DispId(83893506)]
  bool Construction { [DispId(83893506), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns one of the work point definition objects. Which definition object returned will depend on how the work point is defined. The DefinitionType property can be used to determine the type of definition the Definition property will return.</summary>
  [DispId(83893507)]
  object Definition { [DispId(83893507), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the type of definition that is used to define the work axis. This can be kThreePlanesWorkPoint, kTwoLinesWorkPoint, kCurveAndEntityWorkPoint, kPointWorkPoint, kMidPointWorkPoint, kNonLinearEdgeWorkPoint, kCentroidWorkPoint, kFixedWorkPoint, kTorusCenterPointWorkPoint and kAssemblyWorkPoint.</summary>
  [DispId(83893508)]
  WorkPointDefinitionEnum DefinitionType { [DispId(83893508), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the collection of objects that have a direct dependency on the work point.</summary>
  [DispId(83893509)]
  ObjectCollection Dependents { [DispId(83893509), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the collection of objects that the work point is dependent on.</summary>
  [DispId(83893510)]
  ObjectCollection DrivenBy { [DispId(83893510), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets/Sets the Boolean flag that specifies whether this work point is grounded or not.</summary>
  [DispId(83893522)]
  bool Grounded { [DispId(83893522), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83893522), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the name of the work point.</summary>
  [DispId(83893511)]
  string Name { [DispId(83893511), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(83893511), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that returns a Point geometry object. The Point object returned provides information about the position of the work point.</summary>
  [DispId(83893512)]
  Point Point { [DispId(83893512), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Specifies the visibility of the work point.</summary>
  [DispId(83893513)]
  bool Visible { [DispId(83893513), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83893513), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that deletes the work point. Optionally the dependent objects will be deleted. This method will fail in the case where this object was created as a result of a derived part. The HasReferenceComponent property can be used to determine when this is the case.</summary>
  /// <param name="RetainDependents">
  ///     <summary>Optional input Boolean that specifies whether any dependent objects should also be deleted. If True, no dependent objects will be deleted.</summary>
  /// </param>
  /// <returns />
  [DispId(83893514)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete([In] bool RetainDependents = false);

  /// <summary>Property that returns an enum indicating the current state of the object.</summary>
  [DispId(83893515)]
  HealthStatusEnum HealthStatus { [DispId(83893515), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that redefines the work point to be at the intersection of the three input planes.</summary>
  /// <param name="Plane1">
  ///     <summary>Input object that represents a plane. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <param name="Plane2">
  ///     <summary>Input object that represents a plane. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <param name="Plane3">
  ///     <summary>Input object that represents a plane. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <returns />
  [DispId(83893516)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByThreePlanes([MarshalAs(UnmanagedType.IDispatch), In] object Plane1, [MarshalAs(UnmanagedType.IDispatch), In] object Plane2, [MarshalAs(UnmanagedType.IDispatch), In] object Plane3);

  /// <summary>Method that redefines the work point to be at the intersection of the two input lines.</summary>
  /// <param name="Line1">
  ///     <summary>Input object that represents a line. This object can be a linear Edge, WorkAxis, SketchLine, or SketchLine3D object.</summary>
  /// </param>
  /// <param name="Line2">
  ///     <summary>Input object that represents a line. This object can be a linear Edge, WorkAxis, SketchLine, or SketchLine3D object.</summary>
  /// </param>
  /// <returns />
  [DispId(83893517)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByTwoLines([MarshalAs(UnmanagedType.IDispatch), In] object Line1, [MarshalAs(UnmanagedType.IDispatch), In] object Line2);

  /// <summary>Method that redefines a work point to be at the intersection of the input curve and an entity.</summary>
  /// <param name="Curve">
  ///     <summary>Input object that represents a curve. This object can be an edge or a 2d or 3d sketch entity.</summary>
  /// </param>
  /// <param name="Entity">
  ///     <summary>Input object that will be intersected with the curve. This object can be a face or a work plane. There is a current limitation that this must be a planar face or work plane when anything but a line is input as the curve. Any face can be used when the curve is a line.</summary>
  /// </param>
  /// <param name="ProximityPoint">
  ///     <summary>Optional input Point object that indicates multiple solutions to use. For example, a circle can intersect a plane twice, or a spline can intersect multiple times. If this argument is supplied, the result closest to the input point will be used. If this argument is not supplied and multiple solutions are possible, one solution will be arbitrarily chosen.</summary>
  /// </param>
  /// <returns />
  [DispId(83893668)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByCurveAndEntity([MarshalAs(UnmanagedType.IDispatch), In] object Curve, [MarshalAs(UnmanagedType.IDispatch), In] object Entity, [MarshalAs(UnmanagedType.Struct), In, Optional] object ProximityPoint);

  /// <summary>Method that redefines the work point to be at the input point.</summary>
  /// <param name="Point">
  ///     <summary>Input object that represents a point. This object can be a Vertex, SketchPoint, or SketchPoint3D object.</summary>
  /// </param>
  /// <returns />
  [DispId(83893519)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByPoint([MarshalAs(UnmanagedType.IDispatch), In] object Point);

  /// <summary>Method that redefines the work point to be at the midpoint of the input edge.</summary>
  /// <param name="Edge">
  ///     <summary>Input Edge object. Any open edge is valid as input. Inputting a closed edge, (i.e. circle), will cause and error to occur.</summary>
  /// </param>
  /// <returns />
  [DispId(83893520)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByMidPoint([MarshalAs(UnmanagedType.Interface), In] Edge Edge);

  /// <summary>Method that redefines the work point to be at the position specified by the input point.</summary>
  /// <param name="Point">
  ///     <summary>Input Point object.</summary>
  /// </param>
  /// <returns />
  [DispId(83893521)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetFixed([MarshalAs(UnmanagedType.Interface), In] Point Point);

  /// <summary>Method that redefines the work point to be at the center of the torus specified by the input face.</summary>
  /// <param name="Face">
  ///     <summary>Input Face object whose geometry is a torus surface. An error occurs if the geometry of the input face is not a torus surface.</summary>
  /// </param>
  /// <returns />
  [DispId(83893527)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByTorusCenterPoint([MarshalAs(UnmanagedType.Interface), In] Face Face);

  /// <summary>Redefines the work point to be at the center of the Sphere specified by the input face.</summary>
  /// <param name="Face">
  ///     <summary>Input Face object whose geometry is a spherical surface.  An error occurs if the geometry of the input face is not a spherical surface</summary>
  /// </param>
  /// <returns />
  [DispId(83893531)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetBySphereCenterPoint([MarshalAs(UnmanagedType.Interface), In] Face Face);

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

  /// <summary>Property that returns the referenced WorkPoint in the case where this work point was created using a referenced component. An example of this is when a work point is selected as part of a derived part. The HasReferenceComponent property indicates if this work point is based on a referenced component or not. This property returns Nothing in the case where it is not based on a referenced component.</summary>
  [DispId(83893665)]
  WorkPoint ReferencedEntity { [DispId(83893665), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that specifies if the object was created as the result of a derived part.</summary>
  [DispId(83893666)]
  bool HasReferenceComponent { [DispId(83893666), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the ReferenceComponent that resulted in the creation of this feature.</summary>
  [DispId(83893667)]
  ReferenceComponent ReferenceComponent { [DispId(83893667), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that repositions the end-of-part marker relative to the object this method is called from. The argument defines if the end-of-part marker will be positioned just before or just after the object. If the object is contained within another object and is not in the top level of the browser, the positioning of the marker will be relative to the top-level object the calling object is contained within. An example of this case is a sketch that has not been shared and has been consumed by a feature. Another example is a nested work feature.</summary>
  /// <param name="Before">
  ///     <summary>Input Boolean that indicates if the end of part marker should be immediately before or after this work feature. A value of True indicates before and False indicates after.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706472)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetEndOfPart([In] bool Before);

  /// <summary>Property that gets whether the work point was created by a pattern. If so, edits and delete are not allowed.</summary>
  [DispId(83893523)]
  bool IsPatternElement { [DispId(83893523), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets whether the work point is shared or not.</summary>
  [DispId(83893524)]
  bool Shared { [DispId(83893524), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83893524), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets whether the WorkPoint is consumed or not.</summary>
  [DispId(83893525)]
  bool Consumed { [DispId(83893525), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets whether the inputs to this feature should be nested under this feature in the browser.</summary>
  [DispId(83893526)]
  bool ConsumeInputs { [DispId(83893526), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83893526), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns whether this object is owned by a feature. If True, the OwnedBy property returns the owning feature.</summary>
  [DispId(83893529)]
  bool IsOwnedByFeature { [DispId(83893529), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the client feature that owns this object.&amp;nbsp;This property returns Nothing if the IsOwnedByFeature property returns False.</summary>
  [DispId(83893530)]
  PartFeature OwnedBy { [DispId(83893530), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that indicates whether the work point belongs to a 3d sketch.</summary>
  [DispId(83893669)]
  bool IsParentSketch { [DispId(83893669), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent ComponentDefinition object.</summary>
  [DispId(83893670)]
  Sketch3D ParentSketch { [DispId(83893670), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that redefines a work point to be located at the centroid of the input entities.</summary>
  /// <param name="Entities">
  ///     <summary>Input object that specifies the entities. This can be an Edge, an EdgeLoop object or an EdgeCollection containing one or more edges. If an EdgeCollection is input, the collection must contain connected edges. If isolated edges appear in the collection, the method will fail.</summary>
  /// </param>
  /// <returns />
  [DispId(83893528)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetAtCentroid([MarshalAs(UnmanagedType.IDispatch), In] object Entities);

  /// <summary>Property that returns whether the work point belongs to a coordinate system. If so, edits and delete are not allowed.</summary>
  [DispId(83893671)]
  bool IsCoordinateSystemElement { [DispId(83893671), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets whether the object is exported. Objects must be marked for export in order for them to be derived.</summary>
  [DispId(83893672)]
  bool Exported { [DispId(83893672), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83893672), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the object in the context of the definition instead of the containing assembly.</summary>
  [DispId(67114033)]
  WorkPoint NativeObject { [DispId(67114033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ComponentOccurrence that the native object is being referenced through. The returned occurrence is the containing occurrence.</summary>
  [DispId(67114035)]
  ComponentOccurrence ContainingOccurrence { [DispId(67114035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
