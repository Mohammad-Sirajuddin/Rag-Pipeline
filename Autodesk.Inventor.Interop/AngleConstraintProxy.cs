// Decompiled with JetBrains decompiler
// Type: Inventor.AngleConstraintProxy
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>This is an assembly-context proxy object derived from its native definition-context object</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("076FFE46-6694-42EE-9F7F-E61F71434845")]
[ComImport]
public interface AngleConstraintProxy
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent of the object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  AssemblyComponentDefinition Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets/Sets the Boolean flag indicating whether this constraint is suppressed.</summary>
  [DispId(100664065 /*0x06000301*/)]
  bool Suppressed { [DispId(100664065 /*0x06000301*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100664065 /*0x06000301*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that deletes the constraint.</summary>
  /// <returns />
  [DispId(100664066 /*0x06000302*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Property that returns an enum indicating the current state of the object.</summary>
  [DispId(100664067 /*0x06000303*/)]
  HealthStatusEnum HealthStatus { [DispId(100664067 /*0x06000303*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets/Sets the displayable name of this constraint.</summary>
  [DispId(100664068 /*0x06000304*/)]
  string Name { [DispId(100664068 /*0x06000304*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(100664068 /*0x06000304*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that indicates the first of the geometric entities (Face, Axis, Edge, etc.) being constrained.</summary>
  [DispId(100664070 /*0x06000306*/)]
  object EntityOne { [DispId(100664070 /*0x06000306*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that indicates the second of the geometric entities (Face, Axis, Edge, etc.) being constrained.</summary>
  [DispId(100664071 /*0x06000307*/)]
  object EntityTwo { [DispId(100664071 /*0x06000307*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the first of the two objects this constraint is between.</summary>
  [DispId(100664072 /*0x06000308*/)]
  ComponentOccurrence OccurrenceOne { [DispId(100664072 /*0x06000308*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the second of the two objects this constraint is between.</summary>
  [DispId(100664073 /*0x06000309*/)]
  ComponentOccurrence OccurrenceTwo { [DispId(100664073 /*0x06000309*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the first of the two objects affected by this constraint. This is the same as the owning occurrence obtained from the OccurrenceOne property in the case where the owning assembly is not adaptive. Else, this is the first non-adaptive occurrence in the path leading from the owning occurrence to the occurrence that contains the first of the two geometries that this constraint is between.</summary>
  [DispId(100664078 /*0x0600030E*/)]
  ComponentOccurrence AffectedOccurrenceOne { [DispId(100664078 /*0x0600030E*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the second of the two objects affected by this constraint. This is the same as the owning occurrence obtained from the OccurrenceTwo property in the case where the owning assembly is not adaptive. Else, this is the first non-adaptive occurrence in the path leading from the owning occurrence to the occurrence that contains the second of the two geometries that this constraint is between.</summary>
  [DispId(100664079 /*0x0600030F*/)]
  ComponentOccurrence AffectedOccurrenceTwo { [DispId(100664079 /*0x0600030F*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the geometry of the first of the two entities that this constraint is between. The geometry returned is in the space of the assembly and for face or work plane geometries it accounts for the orientation of the face or work plane.</summary>
  [DispId(100664074 /*0x0600030A*/)]
  object GeometryOne { [DispId(100664074 /*0x0600030A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the geometry of the second of the two entities that this constraint is between. The geometry returned is in the space of the assembly and for face or work plane geometries it accounts for the orientation of the face or work plane.</summary>
  [DispId(100664075 /*0x0600030B*/)]
  object GeometryTwo { [DispId(100664075 /*0x0600030B*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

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

  /// <summary>Property that indicates if this iMateResult represents a composite iMate.</summary>
  [DispId(100664076 /*0x0600030C*/)]
  bool ResultOfiMate { [DispId(100664076 /*0x0600030C*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the iMateResult object that resulted in the creation of this constraint.</summary>
  [DispId(100664077 /*0x0600030D*/)]
  iMateResult iMateResult { [DispId(100664077 /*0x0600030D*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that indicates if this constraint is a member of a layout constraint. If True then it is a member of a layout constraint. The layout constraint can be obtained by using the LayoutConstraint property.</summary>
  [DispId(100664080 /*0x06000310*/)]
  bool ResultOfLayoutConstraint { [DispId(100664080 /*0x06000310*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the layout constraint this constraint is a member of. Returns Nothing in the case where this constraint is not a member of a layout constraint. You can also determine if a constraint is a member of a layout constraint by using the ResultOfLayoutConstraint property.</summary>
  [DispId(100664081)]
  LayoutConstraint LayoutConstraint { [DispId(100664081), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that converts the constraint to an angle constraint, and returns the AngleConstraint object. This method can also be used to edit the geometries associated with an angle constraint without changing its type, in which case the same object is returned by the method.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input object that defines the first object. This object can be a planar face, work plane, linear edge, work axis, or a face that defines an axis.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input object that defines the second object. This object can be a planar face, work plane, linear edge, work axis, or a face that defines an axis.</summary>
  /// </param>
  /// <param name="Angle">
  ///     <summary>Input Variant that defines the angle between the two input entities. This can be either a numeric value or a string. A parameter for this value is created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input the units can be specified as part of the string or will default to the current angle units of the document.</summary>
  /// </param>
  /// <param name="SolutionType">
  ///     <summary>Optional input AngleConstraintSolutionTypeEnum that specifies the solution type. If specified to be kDirectedSolution, the solution always applies the right hand rule. If specified to be kUndirectedSolution, the solution allows either orientation, thus resolving situations where component orientation flips during a constraint drive or drag. If specified to be kReferenceVectorSolution, the ReferenceVectorEntity argument must be provided with a third entity for the solution. The default value is kDirectedSolution.</summary>
  /// </param>
  /// <param name="ReferenceVectorEntity">
  ///     <summary>Optional input object that provides a third entity to solve the angle constraint. This argument is ignored if the SolutionType argument is not kReferenceVectorSolution. This object can be a planar face, work plane, linear edge, work axis, or a face that defines an axis.</summary>
  /// </param>
  /// <param name="BiasPointOne">
  ///     <summary>Optional input Point object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <param name="BiasPointTwo">
  ///     <summary>Optional input Point object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <returns />
  [DispId(6292242)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AngleConstraint ConvertToAngleConstraint(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [MarshalAs(UnmanagedType.Struct), In] object Angle,
    [In] AngleConstraintSolutionTypeEnum SolutionType = AngleConstraintSolutionTypeEnum.kDirectedSolution,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ReferenceVectorEntity,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo);

  /// <summary>Method that converts the constraint to a custom constraint, and returns the CustomConstraint object. This method can also be used to edit the geometries associated with a custom constraint without changing its type, in which case the same object is returned by the method.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input object that defines the first object.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input object that defines the second object.</summary>
  /// </param>
  /// <param name="ClientId">
  ///     <summary>Input String that specifies the ClientId, typically the ClassId of the Add-in creating the constraint.</summary>
  /// </param>
  /// <returns />
  [DispId(6292243)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CustomConstraint ConvertToCustomConstraint([MarshalAs(UnmanagedType.IDispatch), In] object EntityOne, [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo, [MarshalAs(UnmanagedType.BStr), In] string ClientId);

  /// <summary>Method that converts the constraint to a flush constraint, and returns the FlushConstraint object. This method can also be used to edit the geometries associated with a flush constraint without changing its type, in which case the same object is returned by the method.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input object that defines the first object. The input object must be either a planar Face object or WorkPlane object.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input object that defines the second object. The input object must be either a planar Face object or WorkPlane object</summary>
  /// </param>
  /// <param name="Offset">
  ///     <summary>Input Variant that defines the offset between the two input entities. This can be either a numeric value or a string. A parameter for this value is created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input the units can be specified as part of the string or will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="BiasPointOne">
  ///                 <summary>Optional input Point object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint.
  /// An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other.
  /// If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  ///             </param>
  /// <param name="BiasPointTwo">
  ///                 <summary>Optional input Point object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint.
  /// An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other.
  /// If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  ///             </param>
  /// <returns />
  [DispId(6292244)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FlushConstraint ConvertToFlushConstraint(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [MarshalAs(UnmanagedType.Struct), In] object Offset,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo);

  /// <summary>Method that converts the constraint to an insert constraint, and returns the InsertConstraint object. This method can also be used to edit the geometries associated with an insert constraint without changing its type, in which case the same object is returned by the method.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input object that defines the first object. This object is a circular edge.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input object that defines the second object. This object is a circular edge.</summary>
  /// </param>
  /// <param name="AxesOpposed">
  ///     <summary>Input Boolean that specifies whether the direction of the axies of the input entities are in the same direction or opposed. A value of True indicates they are opposed.</summary>
  /// </param>
  /// <param name="Distance">
  ///     <summary>Input Variant that defines the offset between the two input entities. This can be either a numeric value or a string. A parameter for this value is created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input the units can be specified as part of the string or will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="BiasPointOne">
  ///                 <summary>Optional input Point object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint.
  /// An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other.
  /// If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  ///             </param>
  /// <param name="BiasPointTwo">
  ///                 <summary>Optional input Point object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint.
  /// An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other.
  /// If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  ///             </param>
  /// <returns />
  [DispId(6292245)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  InsertConstraint ConvertToInsertConstraint(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [In] bool AxesOpposed,
    [MarshalAs(UnmanagedType.Struct), In] object Distance,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo);

  /// <summary>Method that converts the constraint to a mate constraint, and returns the MateConstraint object. This method can also be used to edit the geometries associated with a mate constraint without changing its type, in which case the same object is returned by the method.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input object that defines the first object.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input object that defines the second object.</summary>
  /// </param>
  /// <param name="Offset">
  ///     <summary>Input Variant that defines the offset between the two input entities. This can be either a numeric value or a string. A parameter for this value is created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input the units can be specified as part of the string or will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="EntityOneInferredType">
  ///                 <summary>Optional input enum that specifies how the geometry of entity one is to be interpreted. Depending on the geometry of the entity one, different options are possible.
  /// If entity one is a cylinder this can be either kNoInferrence or kInferredLine. For kNoInferrence to be valid for a cylinder, entity two must also be a cylinder and they must be the same radius.
  /// If entity one is a sphere this can be either kNoInferrence or kInferredPoint. For kNoInferrence to be valid for a sphere, entity two must also be a sphere and they must be the same radius.
  /// If entity one is a cone this can be either kNoInferrence or kInferredLine. For kNoInferrence to be valid for a cone, entity two must also be a cone and they must have the same taper angle.
  /// If entity one is a torus this can be either kInferredLine or kInferredPoint.
  /// For a plane, only kNoInferrence is valid.</summary>
  ///             </param>
  /// <param name="EntityTwoInferredType">
  ///                 <summary>Input enum that specifies how the geometry of entity two is to be interpreted. Depending on the geometry of the entity two, different options are possible.
  /// If entity two is a cylinder this can be either kNoInferrence or kInferredLine. For kNoInferrence to be valid for a cylinder, entity one must also be a cylinder and they must be the same radius.
  /// If entity two is a sphere this can be either kNoInferrence or kInferredPoint. For kNoInferrence to be valid for a sphere, entity one must also be a sphere and they must be the same radius.
  /// If entity two is a cone this can be either kNoInferrence or kInferredLine. For kNoInferrence to be valid for a cone, entity one must also be a cone and they must have the same taper angle.
  /// If entity two is a torus this can be either kInferredLine or kInferredPoint.
  /// For a plane, only kNoInferrence is valid.</summary>
  ///             </param>
  /// <param name="BiasPointOne">
  ///                 <summary>Optional input Point object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint.
  /// An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other.
  /// If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  ///             </param>
  /// <param name="BiasPointTwo">
  ///                 <summary>Optional input Point object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint.
  /// An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other.
  /// If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  ///             </param>
  /// <returns />
  [DispId(6292246)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MateConstraint ConvertToMateConstraint(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [MarshalAs(UnmanagedType.Struct), In] object Offset,
    [In] InferredTypeEnum EntityOneInferredType = InferredTypeEnum.kNoInference,
    [In] InferredTypeEnum EntityTwoInferredType = InferredTypeEnum.kNoInference,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo);

  /// <summary>Method that converts the constraint to a rotate-rotate constraint, and returns the RotateRotateConstraint object. This method can also be used to edit the geometries associated with a rotate-rotate constraint without changing its type, in which case the same object is returned by the method.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input object that defines the first object and its rotation axis. The input object must be a planar Face, a revolved Face, a linear Edge, a WorkPlane, or a WorkAxis object. For planar objects the rotation axis is normal to the input face.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input object that defines the second object and its rotation axis. The input object must be a planar Face, a revolved Face, a linear Edge, a WorkPlane, or a WorkAxis object.</summary>
  /// </param>
  /// <param name="Ratio">
  ///     <summary>Input Variant that defines the rotation ratio between the two input entities. This can be either a numeric value or a string. A parameter for this value is created and the supplied string or value is assigned to the parameter. The input value is unitless.</summary>
  /// </param>
  /// <param name="ForwardDirection">
  ///     <summary>Input Boolean that defines the direction of rotation of the objects with respect to the axis direction. If the input value is True then both objects will rotate the same direction around their axes. If False, then they will rotate in opposite directions.</summary>
  /// </param>
  /// <param name="BiasPointOne">
  ///                 <summary>Optional input Point object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint.
  /// An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other.
  /// If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  ///             </param>
  /// <param name="BiasPointTwo">
  ///                 <summary>Optional input Point object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint.
  /// An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other.
  /// If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  ///             </param>
  /// <returns />
  [DispId(6292247)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RotateRotateConstraint ConvertToRotateRotateConstraint(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [MarshalAs(UnmanagedType.Struct), In] object Ratio,
    [In] bool ForwardDirection,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo);

  /// <summary>Method that converts the constraint to a rotate-translate constraint, and returns the RotateTranslateConstraint object. This method can also be used to edit the geometries associated with a rotate-translate constraint without changing its type, in which case the same object is returned by the method.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input object that defines the first object and its rotation axis. The input object must be a planar Face, a revolved Face, a linear Edge, a WorkPlane, or a WorkAxis object. For planar objects the rotation axis is normal to the input face.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input object that defines the second object and its translation axis. The input object must be a planar Face, a revolved Face, a linear Edge, a WorkPlane, or a WorkAxis object. For planar objects the translation axis is normal to the input face.</summary>
  /// </param>
  /// <param name="Ratio">
  ///     <summary>Input Variant that defines the distance of translation for every revolution of the rotated occurrence. This can be either a numeric value or a string. A parameter for this value is created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input the units can be specified as part of the string or will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ForwardDirection">
  ///     <summary>Input Boolean that defines the direction of translation with respect to the rotation direction relative to the axes directions. If the input value is True then when the rotation object is rotated in a positive direction about its axis, the translation object will move in the positive direction of its vector, If False, it will move in the negative direction.</summary>
  /// </param>
  /// <param name="BiasPointOne">
  ///                 <summary>Optional input Point object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint.
  /// An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other.
  /// If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  ///             </param>
  /// <param name="BiasPointTwo">
  ///                 <summary>Optional input Point object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint.
  /// An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other.
  /// If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  ///             </param>
  /// <returns />
  [DispId(6292248)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RotateTranslateConstraint ConvertToRotateTranslateConstraint(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [MarshalAs(UnmanagedType.Struct), In] object Ratio,
    [In] bool ForwardDirection,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo);

  /// <summary>Method that converts the constraint to a tangent constraint, and returns the TangentConstraint object. This method can also be used to edit the geometries associated with a tangent constraint without changing its type, in which case the same object is returned by the method.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input object that defines the first object.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input object that defines the second object. This object is a circular edge.</summary>
  /// </param>
  /// <param name="InsideTangency">
  ///     <summary>Input Boolean that specifies the orientation of the surfaces at the tangent contact point of the surfaces.</summary>
  /// </param>
  /// <param name="Offset">
  ///     <summary>Input Variant that defines the offset between the two input entities. This can be either a numeric value or a string. A parameter for this value is created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input the units can be specified as part of the string or will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="BiasPointOne">
  ///                 <summary>Optional input Point object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint.
  /// An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other.
  /// If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  ///             </param>
  /// <param name="BiasPointTwo">
  ///                 <summary>Optional input Point object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint.
  /// An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other.
  /// If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  ///             </param>
  /// <returns />
  [DispId(6292249)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TangentConstraint ConvertToTangentConstraint(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [In] bool InsideTangency,
    [MarshalAs(UnmanagedType.Struct), In] object Offset,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo);

  /// <summary>Method that converts the constraint to a transitional constraint, and returns the TransitionalConstraint object. This method can also be used to edit the geometries associated with a transitional constraint without changing its type, in which case the same object is returned by the method.</summary>
  /// <param name="FaceOne">
  ///     <summary>First input face that defines the initial face that is used in repositioning the parts. Once the constraint is placed it can move along any of the faces of the part.</summary>
  /// </param>
  /// <param name="FaceTwo">
  ///     <summary>Second input face that defines the initial face that is used in repositioning the parts. Once the constraint is placed it can move along any of the faces of the part.</summary>
  /// </param>
  /// <param name="BiasPointOne">
  ///                 <summary>Optional input Point object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint.
  /// An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other.
  /// If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  ///             </param>
  /// <param name="BiasPointTwo">
  ///                 <summary>Optional input Point object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint.
  /// An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other.
  /// If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  ///             </param>
  /// <returns />
  [DispId(6292250)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TransitionalConstraint ConvertToTransitionalConstraint(
    [MarshalAs(UnmanagedType.Interface), In] Face FaceOne,
    [MarshalAs(UnmanagedType.Interface), In] Face FaceTwo,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo);

  [DispId(100664091)]
  DriveConstraintSettings DriveConstraintSettings { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(100664091), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the DriveSettings object for the constraint.</summary>
  [DispId(100664093)]
  DriveSettings DriveSettings { [DispId(100664093), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Indicates if the name of this constraint is the original default name or if the user has changed the name.&amp;nbsp;A value of True indicates the name is the original default name.</summary>
  [DispId(100664092)]
  bool IsDefaultName { [DispId(100664092), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets/Sets the Visible indicating whether this constraint is visible.</summary>
  [DispId(100664094)]
  bool Visible { [DispId(100664094), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100664094), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(100664095)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AssemblySymmetryConstraint _ConvertToSymmetryConstraint(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [MarshalAs(UnmanagedType.IDispatch), In] object SymmetryPlane,
    [In] InferredTypeEnum EntityOneInferredType = InferredTypeEnum.kNoInference,
    [In] InferredTypeEnum EntityTwoInferredType = InferredTypeEnum.kNoInference);

  /// <summary>Converts the constraint to a symmetry constraint, and returns the AssemblySymmetryConstraint object.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input entity that is to be symmetric.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input entity that is to be symmetric.</summary>
  /// </param>
  /// <param name="SymmetryPlane">
  ///     <summary>Input planar entity that defines the symmetry plane. This can either be a planar face or a work plane.</summary>
  /// </param>
  /// <param name="EntityOneInferredType">
  ///                 <summary>Optional input constant that specifies how the geometry of entity one is to be interpreted. Depending on the geometry of the entity one, different options are possible.
  /// If entity one is a linear entity this can be either kNoInference or kInferredPoint, for kInferredPoint the mid-point of the linear entity is used for the constraint. If entity one is a circular/elliptical sketch entity, this can be either kInferredPiont or kInferredLine. If entity one is a cylindrical, elliptic-cylindrical, conical face this can be kNoInference or kInferredLine. If entity one is a toroidal face this can be either kInferredLine or kInferredPoint. If entity one is a spherical face this can be kInferredPoint. For a plane, only kNoInference is valid.</summary>
  ///             </param>
  /// <param name="EntityTwoInferredType">
  ///     <summary>Optional input enum that specifies how the geometry of entity two is to be interpreted. Depending on the geometry of the entity two, different options are possible. If entity two is a linear entity this can be either kNoInference or kInferredPoint, for kInferredPoint the mid-point of the linear entity is used for the constraint. If entity two is a circular/elliptical sketch entity, this can be either kInferredPiont or kInferredLine. If entity two is a cylindrical, elliptic-cylindrical, conical face this can be kNoInference or kInferredLine. If entity two is a toroidal face this can be either kInferredLine or kInferredPoint. If entity two is a spherical face this can be kInferredPoint. For a plane, only kNoInference is valid.</summary>
  /// </param>
  /// <param name="NormalsOpposed">
  ///     <summary>This argument only applies when the two entities are planar (planar face or work plane) and defines if the normal of the planar entities are oriented so they are opposed or aligned.  If the input entities are not planar, this argument is ignored.  If they are planar and this argument is not specified they will defined to be opposed.</summary>
  /// </param>
  /// <returns />
  [DispId(100664096 /*0x06000320*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AssemblySymmetryConstraint ConvertToSymmetryConstraint(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [MarshalAs(UnmanagedType.IDispatch), In] object SymmetryPlane,
    [In] InferredTypeEnum EntityOneInferredType = InferredTypeEnum.kNoInference,
    [In] InferredTypeEnum EntityTwoInferredType = InferredTypeEnum.kNoInference,
    [In] bool NormalsOpposed = true);

  /// <summary>Converts the constraint to a mate constraint, and returns the MateConstraint object.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input object that defines the first geometry.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input object that defines the second geometry</summary>
  /// </param>
  /// <param name="Offset">
  ///     <summary>Input Variant that defines the offset between the two input entities.  This can be either a numeric value or a string.  A parameter for this value is created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input the units can be specified as part of the string or will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="EntityOneInferredType">
  ///                 <summary>Optional input enum that specifies how the geometry of entity one is to be interpreted.  Depending on the geometry of the entity one, different options are possible.
  /// If entity one is a cylinder this can be either kNoInferrence or kInferredLine.  For kNoInferrence to be valid for a cylinder, entity two must also be a cylinder and they must be the same radius.
  /// If entity one is a sphere this can be either kNoInferrence or kInferredPoint.  For kNoInferrence to be valid for a sphere, entity two must also be a sphere and they must be the same radius.
  /// If entity one is a cone this can be either kNoInferrence or kInferredLine.  For kNoInferrence to be valid for a cone, entity two must also be a cone and they must have the same taper angle.
  /// If entity one is a torus this can be either kInferredLine or kInferredPoint.
  /// For a plane, only kNoInferrence is valid.</summary>
  ///             </param>
  /// <param name="EntityTwoInferredType">
  ///                 <summary>Optional input enum that specifies how the geometry of entity two is to be interpreted.  Depending on the geometry of the entity two, different options are possible.
  /// If entity two is a cylinder this can be either kNoInferrence or kInferredLine.  For kNoInferrence to be valid for a cylinder, entity one must also be a cylinder and they must be the same radius.
  /// If entity two is a sphere this can be either kNoInferrence or kInferredPoint.  For kNoInferrence to be valid for a sphere, entity one must also be a sphere and they must be the same radius.
  /// If entity two is a cone this can be either kNoInferrence or kInferredLine.  For kNoInferrence to be valid for a cone, entity one must also be a cone and they must have the same taper angle.
  /// If entity two is a torus this can be either kInferredLine or kInferredPoint.
  /// For a plane, only kNoInferrence is valid.</summary>
  ///             </param>
  /// <param name="SolutionType">
  ///     <summary>Optional input MateConstraintSolutionTypeEnum that specifies the solution type for the mate constraint. If not provided this defaults to kOpposedSolutionType.</summary>
  /// </param>
  /// <param name="BiasPointOne">
  ///                 <summary>Optional input Point object that is used help in determining the initial position of the occurrence.  The occurrences are repositioned in an attempt to make the two bias points coincident.  This provides some general control over the position of the occurrence when it isn’t being controlled by another constraint.
  /// An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint.  In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact.  Using the bias points you can define the position of the two occurrences, relative to each other.
  /// If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  ///             </param>
  /// <param name="BiasPointTwo">
  ///                 <summary>Optional input Point object that is used help in determining the initial position of the occurrence.  The occurrences are repositioned in an attempt to make the two bias points coincident.  This provides some general control over the position of the occurrence when it isn’t being controlled by another constraint.
  /// An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint.  In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact.  Using the bias points you can define the position of the two occurrences, relative to each other.
  /// If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  ///             </param>
  /// <returns />
  [DispId(6292257)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MateConstraint ConvertToMateConstraint2(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [MarshalAs(UnmanagedType.Struct), In] object Offset,
    [In] InferredTypeEnum EntityOneInferredType = InferredTypeEnum.kNoInference,
    [In] InferredTypeEnum EntityTwoInferredType = InferredTypeEnum.kNoInference,
    [In] MateConstraintSolutionTypeEnum SolutionType = MateConstraintSolutionTypeEnum.kOpposedSolutionType,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo);

  /// <summary>Converts the constraint to an insert constraint, and returns the InsertConstraint object.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input object that defines the first object. This object is a circular edge.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input object that defines the second object. This object is a circular edge.</summary>
  /// </param>
  /// <param name="AxesOpposed">
  ///     <summary>Input Boolean that specifies whether the direction of the axies of the input entities are in the same direction or opposed. A value of True indicates they are opposed.</summary>
  /// </param>
  /// <param name="Distance">
  ///     <summary>Input Variant that defines the offset between the two input entities. This can be either a numeric value or a string. A parameter for this value is created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input the units can be specified as part of the string or will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="LockRotation">
  ///     <summary>Optional input Boolean that specifies whether to lock the rotation freedom or not.</summary>
  /// </param>
  /// <param name="BiasPointOne">
  ///                 <summary>Optional input Point object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint.
  /// 
  /// 
  /// An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other.
  /// 
  /// 
  /// If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  ///             </param>
  /// <param name="BiasPointTwo">
  ///                 <summary>Optional input Point object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint.
  /// 
  /// 
  /// An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other.
  /// 
  /// 
  /// If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  ///             </param>
  /// <returns />
  [DispId(6292258)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  InsertConstraint ConvertToInsertConstraint2(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [In] bool AxesOpposed,
    [MarshalAs(UnmanagedType.Struct), In] object Distance,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object LockRotation,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo);

  /// <summary>Property that returns the object that controls the angle of the constraint.</summary>
  [DispId(100665089 /*0x06000701*/)]
  Parameter Angle { [DispId(100665089 /*0x06000701*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100665090 /*0x06000702*/)]
  bool DirectionOneReversed { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(100665090 /*0x06000702*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(100665091 /*0x06000703*/)]
  bool DirectionTwoReversed { [DispId(100665091 /*0x06000703*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(100665092 /*0x06000704*/)]
  bool Directed { [DispId(100665092 /*0x06000704*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the third (reference vector) entity the constraint it tied to.</summary>
  [DispId(100665093 /*0x06000705*/)]
  object ReferenceVectorEntity { [DispId(100665093 /*0x06000705*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the solution type.</summary>
  [DispId(100665094 /*0x06000706*/)]
  AngleConstraintSolutionTypeEnum SolutionType { [DispId(100665094 /*0x06000706*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the ConstraintLimits object that provides access to various limits related settings for the constraint.</summary>
  [DispId(100665095 /*0x06000707*/)]
  ConstraintLimits ConstraintLimits { [DispId(100665095 /*0x06000707*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the object in the context of the definition instead of the containing assembly.</summary>
  [DispId(67114033)]
  AngleConstraint NativeObject { [DispId(67114033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ComponentOccurrence that the native object is being referenced through. The returned occurrence is the containing occurrence.</summary>
  [DispId(67114035)]
  ComponentOccurrence ContainingOccurrence { [DispId(67114035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
