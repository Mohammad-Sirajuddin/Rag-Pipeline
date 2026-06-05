// Decompiled with JetBrains decompiler
// Type: Inventor.WorkAxisProxy
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>This is an assembly-context proxy object derived from its native definition-context object.</summary>
[Guid("3CBE8AA5-3D92-11D5-8DEE-0010B541CAA8")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface WorkAxisProxy
{
  /// <summary>Specifies whether the work axis is adaptive.</summary>
  [DispId(83891201)]
  bool Adaptive { [DispId(83891201), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83891201), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property returning the parent &lt;link Inventor::ComponentDefinition, ComponentDefinition&gt; object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ComponentDefinition Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Boolean property that returns whether the work axis is a construction work axis or not. A construction work axis is hidden from the user and is not displayed graphically or listed in the browser. Some properties and methods of the WorkAxis object will behave differently for a construction work axis. These are Adaptive, Name, and Visible.</summary>
  [DispId(83891202)]
  bool Construction { [DispId(83891202), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns one of the work axis definition objects. Which definition object returned will depend on how the work axis is defined. The DefinitionType property can be used to determine the type of definition the Definition property will return.</summary>
  [DispId(83891203)]
  object Definition { [DispId(83891203), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the type of definition that is used to define the work axis. This can be kLineWorkAxis, kTwoPlanesWorkAxis, kTwoPointsWorkAxis, kRevolvedFaceWorkAxis, kNormalToSurfaceWorkAxis, kLineAndPlaneWorkAxis, kLineAndPointWorkAxis, kAnalyticEdgeWorkAxis, kFixedWorkAxis, or kAssemblyWorkAxis.</summary>
  [DispId(83891204)]
  WorkAxisDefinitionEnum DefinitionType { [DispId(83891204), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the collection of objects that have a direct dependency on the work axis.</summary>
  [DispId(83891205)]
  ObjectCollection Dependents { [DispId(83891205), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the collection of objects that the work axis is dependent on.</summary>
  [DispId(83891206)]
  ObjectCollection DrivenBy { [DispId(83891206), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets/Sets the Boolean flag that specifies whether this work axis is grounded or not.</summary>
  [DispId(83891219)]
  bool Grounded { [DispId(83891219), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83891219), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the name of the work axis.</summary>
  [DispId(83891207)]
  string Name { [DispId(83891207), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(83891207), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that returns a Line geometry. The Line object returned provides information about the position and direction of the work axis.</summary>
  [DispId(83891208)]
  Line Line { [DispId(83891208), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Specifies the visibility of the work axis.</summary>
  [DispId(83891209)]
  bool Visible { [DispId(83891209), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83891209), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that deletes the work axis. Optionally the dependent objects will be deleted. This method will fail in the case where this object was created as a result of a derived part. The HasReferenceComponent property can be used to determine when this is the case.</summary>
  /// <param name="RetainDependents">
  ///     <summary>Optional input Boolean that specifies whether any dependent objects should also be deleted. If True, no dependent objects will be deleted. This argument is ignored in the case of an assembly work plane.</summary>
  /// </param>
  /// <returns />
  [DispId(83891210)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete([In] bool RetainDependents = false);

  /// <summary>Property that returns an enum indicating the current state of the object.</summary>
  [DispId(83891211)]
  HealthStatusEnum HealthStatus { [DispId(83891211), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that redefines the work axis to be based on the input line. This method is not valid when the work axis exists in an Assembly component definition.</summary>
  /// <param name="Line">
  ///     <summary>Input object that represents a line. This object can be a linear Edge, SketchLine, or SketchLine3D object.</summary>
  /// </param>
  /// <returns />
  [DispId(83891212)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByLine([MarshalAs(UnmanagedType.IDispatch), In] object Line);

  /// <summary>Method that redefines the work axis to be at the intersection of the two input planes.</summary>
  /// <param name="Plane1">
  ///     <summary>Input object that represents a plane. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <param name="Plane2">
  ///     <summary>Input object that represents a plane. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <returns />
  [DispId(83891213)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByTwoPlanes([MarshalAs(UnmanagedType.IDispatch), In] object Plane1, [MarshalAs(UnmanagedType.IDispatch), In] object Plane2);

  /// <summary>Method that redefines the work axis to go between the two input points.</summary>
  /// <param name="Point1">
  ///     <summary>Input object that represents a point. This object can be a WorkPoint, Vertex, SketchPoint, or SketchPoint3D object.</summary>
  /// </param>
  /// <param name="Point2">
  ///     <summary>Input object that represents a point. This object can be a WorkPoint, Vertex, SketchPoint, or SketchPoint3D object.</summary>
  /// </param>
  /// <returns />
  [DispId(83891214)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByTwoPoints([MarshalAs(UnmanagedType.IDispatch), In] object Point1, [MarshalAs(UnmanagedType.IDispatch), In] object Point2);

  /// <summary>Method that redefines the work axis to be at the axis of the input revolved face.</summary>
  /// <param name="Face">
  ///     <summary>Input Face whose geometry is a revolved surface. Valid surface types include cylinders, cones, and toroids.</summary>
  /// </param>
  /// <returns />
  [DispId(83891215)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByRevolvedFace([MarshalAs(UnmanagedType.Interface), In] Face Face);

  /// <summary>Method that redefines the work axis so that it is along a line defined by projecting the input line onto the input plane along the plane normal.</summary>
  /// <param name="Line">
  ///     <summary>Input object that represents a line. This object can be a linear Edge, WorkAxis, SketchLine, or SketchLine3D object.</summary>
  /// </param>
  /// <param name="Plane">
  ///     <summary>Input object that represents a plane. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <returns />
  [DispId(83891217)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByLineAndPlane([MarshalAs(UnmanagedType.IDispatch), In] object Line, [MarshalAs(UnmanagedType.IDispatch), In] object Plane);

  /// <summary>Method that redefines the work axis so it passes through the input point in the direction of the input vector.</summary>
  /// <param name="Point">
  ///     <summary>Input Point object.</summary>
  /// </param>
  /// <param name="Axis">
  ///     <summary>Input UnitVector object.</summary>
  /// </param>
  /// <returns />
  [DispId(83891218)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetFixed([MarshalAs(UnmanagedType.Interface), In] Point Point, [MarshalAs(UnmanagedType.Interface), In] UnitVector Axis);

  /// <summary>Method that redefines the work axis to be based on the input edge.</summary>
  /// <param name="Edge">
  ///     <summary>Input Edge object that can be a circle, arc, or an ellipse.</summary>
  /// </param>
  /// <returns />
  [DispId(83891228)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByAnalyticEdge([MarshalAs(UnmanagedType.Interface), In] Edge Edge);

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

  /// <summary>Property indicating the object this entity is dependent on.</summary>
  [DispId(83891361)]
  WorkAxis ReferencedEntity { [DispId(83891361), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that specifies if the object was created as the result of a derived part.</summary>
  [DispId(83891362)]
  bool HasReferenceComponent { [DispId(83891362), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the ReferenceComponent that resulted in the creation of this feature.</summary>
  [DispId(83891363)]
  ReferenceComponent ReferenceComponent { [DispId(83891363), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that repositions the end-of-part marker relative to the object this method is called from. The argument defines if the end-of-part marker will be positioned just before or just after the object. If the object is contained within another object and is not in the top level of the browser, the positioning of the marker will be relative to the top-level object the calling object is contained within. An example of this case is a sketch that has not been shared and has been consumed by a feature. Another example is a nested work feature.</summary>
  /// <param name="Before">
  ///     <summary>Input Boolean that indicates if the end of part marker should be immediately before or after this work feature. A value of True indicates before and False indicates after.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706472)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetEndOfPart([In] bool Before);

  /// <summary>Property that gets whether the work axis was created by a pattern. If so, edits and delete are not allowed.</summary>
  [DispId(83891220)]
  bool IsPatternElement { [DispId(83891220), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets whether the work axis is shared or not.</summary>
  [DispId(83891221)]
  bool Shared { [DispId(83891221), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83891221), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets whether the WorkAxis is consumed or not.</summary>
  [DispId(83891222)]
  bool Consumed { [DispId(83891222), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets whether the inputs to this feature should be nested under this feature in the browser.</summary>
  [DispId(83891223)]
  bool ConsumeInputs { [DispId(83891223), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83891223), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that redefines the work axis so that it is parallel to a line and passes through the input point.</summary>
  /// <param name="Line">
  ///     <summary>Input object that represents a line. This object can be a linear Edge, WorkAxis, SketchLine, or SketchLine3D object.</summary>
  /// </param>
  /// <param name="Point">
  ///     <summary>Input object that represents a point. This object can be a Vertex, WorkPoint, SketchPoint, or SketchPoint3D object.</summary>
  /// </param>
  /// <returns />
  [DispId(83891226)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByLineAndPoint([MarshalAs(UnmanagedType.IDispatch), In] object Line, [MarshalAs(UnmanagedType.IDispatch), In] object Point);

  /// <summary>Method that redefines the work axis to pass through the input point and be normal to the input surface.</summary>
  /// <param name="Surface">
  ///     <summary>Input object that represents a surface entity. This object can be a Face (planar or non-planar), a WorkPlane or a PlanarSketch object.</summary>
  /// </param>
  /// <param name="Point">
  ///     <summary>Input object that represents a point. This object can be a WorkPoint, Vertex, SketchPoint, or SketchPoint3D object.</summary>
  /// </param>
  /// <returns />
  [DispId(83891227)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByNormalToSurface([MarshalAs(UnmanagedType.IDispatch), In] object Surface, [MarshalAs(UnmanagedType.IDispatch), In] object Point);

  /// <summary>Property that indicates whether the work axis belongs to a 3d sketch.</summary>
  [DispId(83891364)]
  bool IsParentSketch { [DispId(83891364), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent ComponentDefinition object.</summary>
  [DispId(83891365)]
  Sketch3D ParentSketch { [DispId(83891365), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets or sets whether this work axis should be resized automatically based on the component size.</summary>
  [DispId(83891366)]
  bool AutoResize { [DispId(83891366), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83891366), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that gets the current size of the displayed graphics for the work axis. The returned points are in model coordinate space.</summary>
  /// <param name="Point1">
  ///     <summary>Output Point object that defines the first end point of the work axis.</summary>
  /// </param>
  /// <param name="Point2">
  ///     <summary>Output Point object that defines the other end point of the work axis.</summary>
  /// </param>
  /// <returns />
  [DispId(83891367)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetSize([MarshalAs(UnmanagedType.Interface)] out Point Point1, [MarshalAs(UnmanagedType.Interface)] out Point Point2);

  /// <summary>Method that sets the current size of the displayed graphics for the work axis.</summary>
  /// <param name="Point1">
  ///     <summary>Input Point object that defines the first end point of the work axis.</summary>
  /// </param>
  /// <param name="Point2">
  ///     <summary>Input Point object that defines the other end point of the work axis.</summary>
  /// </param>
  /// <returns />
  [DispId(83891368)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetSize([MarshalAs(UnmanagedType.Interface), In] Point Point1, [MarshalAs(UnmanagedType.Interface), In] Point Point2);

  /// <summary>Property that returns whether this object is owned by a feature. If True, the OwnedBy property returns the owning feature.</summary>
  [DispId(83891224)]
  bool IsOwnedByFeature { [DispId(83891224), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the client feature that owns this object.&amp;nbsp;This property returns Nothing if the IsOwnedByFeature property returns False.</summary>
  [DispId(83891225)]
  PartFeature OwnedBy { [DispId(83891225), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns whether the work axis belongs to a coordinate system. If so, edits and delete are not allowed.</summary>
  [DispId(83891369)]
  bool IsCoordinateSystemElement { [DispId(83891369), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets whether the object is exported. Objects must be marked for export in order for them to be derived.</summary>
  [DispId(83891370)]
  bool Exported { [DispId(83891370), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83891370), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the object in the context of the definition instead of the containing assembly.</summary>
  [DispId(67114033)]
  WorkAxis NativeObject { [DispId(67114033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ComponentOccurrence that the native object is being referenced through. The returned occurrence is the containing occurrence.</summary>
  [DispId(67114035)]
  ComponentOccurrence ContainingOccurrence { [DispId(67114035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
