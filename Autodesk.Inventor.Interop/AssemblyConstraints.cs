// Decompiled with JetBrains decompiler
// Type: Inventor.AssemblyConstraints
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

/// <summary>Provides access to the collection in the top level of the assembly.</summary>
[Guid("AA044AA3-D685-11D3-B7A0-0060B0F159EF")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface AssemblyConstraints : IEnumerable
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

  [DispId(0)]
  AssemblyConstraint this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(100664321 /*0x06000401*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AngleConstraint _AddAngleConstraint(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [In] bool DirectionOneReversed,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [In] bool DirectionTwoReversed,
    [MarshalAs(UnmanagedType.Struct), In] object Angle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo);

  [DispId(100664331 /*0x0600040B*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AngleConstraint _AddAngleConstraint2(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [In] bool DirectionOneReversed,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [In] bool DirectionTwoReversed,
    [MarshalAs(UnmanagedType.Struct), In] object Angle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo,
    [In] bool Directed = true);

  /// <summary>Method that creates a new angle assembly constraint.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input object that defines the first object. This object can be a planar face, work plane, linear edge, work axis, or a face that defines an axis.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input object that defines the second object. This object can be a planar face, work plane, linear edge, work axis, or a face that defines an axis.</summary>
  /// </param>
  /// <param name="Angle">
  ///     <summary>Input Variant that defines the angle between the two input entities. This can be either a numeric value or a string. A parameter for this value is created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or will default to the current angle units of the document.</summary>
  /// </param>
  /// <param name="SolutionType">
  ///     <summary>Optional input AngleConstraintSolutionTypeEnum that specifies the solution type. If specified to be kDirectionSolution, the solution always applies the right hand rule. If specified to be kUndirectionSolution, the solution allows either orientation, thus resolving situations where component orientation flips during a constraint drive or drag. If specified to be kReferenceVectorSolution, the ReferenceVectorEntity argument must be provided with a third entity for the solution. The default value is kDirectionSolution.</summary>
  /// </param>
  /// <param name="ReferenceVectorEntity">
  ///     <summary>Optional input object that provides a third entity to solve the angle constraint. This argument is ignored if the SolutionType argument is not kReferenceVectorSolution. This object can be a planar face, work plane, linear edge, work axis, or a face that defines an axis.</summary>
  /// </param>
  /// <param name="BiasPointOne">
  ///     <summary>Optional input object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <param name="BiasPointTwo">
  ///     <summary>Optional input object that is used to help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <returns />
  [DispId(100664332 /*0x0600040C*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AngleConstraint AddAngleConstraint(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [MarshalAs(UnmanagedType.Struct), In] object Angle,
    [In] AngleConstraintSolutionTypeEnum SolutionType = AngleConstraintSolutionTypeEnum.kDirectedSolution,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ReferenceVectorEntity,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo);

  /// <summary>Method that creates a new insert assembly constraint.</summary>
  /// <param name="EntityOne">
  ///     <summary>Object that defines the first object. This object is a circular edge.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Object that defines the second object. This object is a circular edge.</summary>
  /// </param>
  /// <param name="AxesOpposed">
  ///     <summary>Input Boolean that specifies whether the direction of the axes of the input entities are in the same direction or opposed. A value of True indicates they are opposed.</summary>
  /// </param>
  /// <param name="Distance">
  ///     <summary>Input Variant that defines the offset between the two input entities. This can be either a numeric value or a string. A parameter for this value is created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input the units can be specified as part of the string or will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="BiasPointOne">
  ///     <summary>Optional input object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <param name="BiasPointTwo">
  ///     <summary>Optional input object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <returns />
  [DispId(100664322 /*0x06000402*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  InsertConstraint AddInsertConstraint(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [In] bool AxesOpposed,
    [MarshalAs(UnmanagedType.Struct), In] object Distance,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo);

  /// <summary>Method that creates a new tangent assembly constraint.</summary>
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
  ///     <summary>Optional input object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <param name="BiasPointTwo">
  ///     <summary>Optional input object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <returns />
  [DispId(100664323 /*0x06000403*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TangentConstraint AddTangentConstraint(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [In] bool InsideTangency,
    [MarshalAs(UnmanagedType.Struct), In] object Offset,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo);

  /// <summary>Method that creates a new mate assembly constraint. The two input entities can be a combination of planar faces, linear edges, vertices, cylindrical faces, conical faces, spherical faces, revolved faces, work planes, work axes, and work points. When a cylindrical, conical, or revolved face is input, the axis of the surface is used for the constraint. When a sphere is input, the center point of the sphere is used for the constraint. To use the surface of a cylindrical, conical, or spherical face use the EntityOneInferredType or EntityTwoInferredType arguments.</summary>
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
  ///     <summary>Optional input constant that specifies how the geometry of entity one is to be interpreted. Depending on the geometry of the entity one, different options are possible. If entity one is a cylinder this can be either kNoInference or kInferredLine. For kNoInference to be valid for a cylinder, entity two must also be a cylinder and they must be the same radius. If entity one is a sphere this can be either kNoInference or kInferredPoint. For kNoInference to be valid for a sphere, entity two must also be a sphere and they must be the same radius. If entity one is a cone this can be either kNoInference or kInferredLine. For kNoInference to be valid for a cone, entity two must also be a cone and they must have the same taper angle. If entity one is a torus this can be either kInferredLine or kInferredPoint. For a plane, only kNoInference is valid.</summary>
  /// </param>
  /// <param name="EntityTwoInferredType">
  ///     <summary>Input enum that specifies how the geometry of entity two is to be interpreted. Depending on the geometry of the entity two, different options are possible. If entity two is a cylinder this can be either kNoInference or kInferredLine. For kNoInference to be valid for a cylinder, entity one must also be a cylinder and they must be the same radius. If entity two is a sphere this can be either kNoInference or kInferredPoint. For kNoInference to be valid for a sphere, entity one must also be a sphere and they must be the same radius. If entity two is a cone this can be either kNoInference or kInferredLine. For kNoInference to be valid for a cone, entity one must also be a cone and they must have the same taper angle. If entity two is a torus this can be either kInferredLine or kInferredPoint. For a plane, only kNoInference is valid.</summary>
  /// </param>
  /// <param name="BiasPointOne">
  ///     <summary>Optional input object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <param name="BiasPointTwo">
  ///     <summary>Optional input object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <returns />
  [DispId(100664324 /*0x06000404*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MateConstraint AddMateConstraint(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [MarshalAs(UnmanagedType.Struct), In] object Offset,
    [In] InferredTypeEnum EntityOneInferredType = InferredTypeEnum.kNoInference,
    [In] InferredTypeEnum EntityTwoInferredType = InferredTypeEnum.kNoInference,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo);

  /// <summary>Method that creates a new flush assembly constraint.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input object that defines the first object. The input object must be either a planar object or WorkPlane object.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input object that defines the second object. The input object must be either a planar object or WorkPlane object</summary>
  /// </param>
  /// <param name="Offset">
  ///     <summary>Input Variant that defines the offset between the two input entities. This can be either a numeric value or a string. A parameter for this value is created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input the units can be specified as part of the string or will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="BiasPointOne">
  ///     <summary>Optional input object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <param name="BiasPointTwo">
  ///     <summary>Optional input object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <returns />
  [DispId(100664325 /*0x06000405*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FlushConstraint AddFlushConstraint(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [MarshalAs(UnmanagedType.Struct), In] object Offset,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo);

  /// <summary>Method that creates a new transitional constraint.</summary>
  /// <param name="FaceOne">
  ///     <summary>Input that defines the initial face on the first occurrence that is used in repositioning the occurrences. Once the constraint is placed, it can move along any of the faces of the part.</summary>
  /// </param>
  /// <param name="FaceTwo">
  ///     <summary>Input that defines the initial face on the second occurrence that is used in repositioning the occurrences. Once the constraint is placed, it can move along any of the faces of the part.</summary>
  /// </param>
  /// <param name="BiasPointOne">
  ///     <summary>Optional input object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <param name="BiasPointTwo">
  ///     <summary>Optional input object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint.</summary>
  /// </param>
  /// <returns />
  [DispId(100664326 /*0x06000406*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TransitionalConstraint AddTransitionalConstraint(
    [MarshalAs(UnmanagedType.Interface), In] Face FaceOne,
    [MarshalAs(UnmanagedType.Interface), In] Face FaceTwo,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo);

  /// <summary>Method that creates a new rotation motion constraint.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input object that defines the first object and its rotation axis. The input object must be a planar , a revolved Point, a linear Edge, a WorkPlane, or a WorkAxis object. For planar objects the rotation axis is normal to the input face.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input object that defines the second object and its rotation axis. The input object must be a planar , a revolved Face, a linear Edge, a WorkPlane, or a WorkAxis object.</summary>
  /// </param>
  /// <param name="Ratio">
  ///     <summary>Input Variant that defines the rotation ratio between the two input entities. This can be either a numeric value or a string. A parameter for this value is created and the supplied string or value is assigned to the parameter. The input value is unitless.</summary>
  /// </param>
  /// <param name="ForwardDirection">
  ///     <summary>Input Boolean that defines the direction of rotation of the objects with respect to the axis direction. If the input value is True then both objects will rotate the same direction around their axes. If False, then they will rotate in opposite directions.</summary>
  /// </param>
  /// <param name="BiasPointOne">
  ///     <summary>Optional input object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <param name="BiasPointTwo">
  ///     <summary>Optional input object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <returns />
  [DispId(100664327 /*0x06000407*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RotateRotateConstraint AddRotateRotateConstraint(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [MarshalAs(UnmanagedType.Struct), In] object Ratio,
    [In] bool ForwardDirection,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo);

  /// <summary>Method that creates a new rotate-translate motion constraint.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input object that defines the first object and its rotation axis. The input object must be a planar , a revolved Face, a linear Edge, a WorkPlane, or a WorkAxis object. For planar objects the rotation axis is normal to the input face.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input object that defines the second object and its translation axis. The input object must be a planar , a revolved Face, a linear Edge, a WorkPlane, or a WorkAxis object. For planar objects the translation axis is normal to the input face.</summary>
  /// </param>
  /// <param name="Ratio">
  ///     <summary>Input Variant that defines the distance of translation for every revolution of the rotated occurrence. This can be either a numeric value or a string. A parameter for this value is created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input the units can be specified as part of the string or will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ForwardDirection">
  ///     <summary>Input Boolean that defines the direction of translation with respect to the rotation direction relative to the axes directions. If the input value is True then when the rotation object is rotated in a positive direction about its axis, the translation object will move in the positive direction of its vector, If False, it will move in the negative direction.</summary>
  /// </param>
  /// <param name="BiasPointOne">
  ///     <summary>Optional input object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <param name="BiasPointTwo">
  ///     <summary>Optional input object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <returns />
  [DispId(100664328 /*0x06000408*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RotateTranslateConstraint AddRotateTranslateConstraint(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [MarshalAs(UnmanagedType.Struct), In] object Ratio,
    [In] bool ForwardDirection,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo);

  [DispId(100664330 /*0x0600040A*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CustomConstraint AddCustomConstraint([MarshalAs(UnmanagedType.IDispatch), In] object EntityOne, [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo, [MarshalAs(UnmanagedType.BStr), In] string ClientId);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(100664333 /*0x0600040D*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AssemblySymmetryConstraint _AddSymmetryConstraint(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [MarshalAs(UnmanagedType.IDispatch), In] object SymmetryPlane,
    [In] InferredTypeEnum EntityOneInferredType = InferredTypeEnum.kNoInference,
    [In] InferredTypeEnum EntityTwoInferredType = InferredTypeEnum.kNoInference);

  /// <summary>Creates a new Symmetry assembly constraint.</summary>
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
  [DispId(100664334 /*0x0600040E*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AssemblySymmetryConstraint AddSymmetryConstraint(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [MarshalAs(UnmanagedType.IDispatch), In] object SymmetryPlane,
    [In] InferredTypeEnum EntityOneInferredType = InferredTypeEnum.kNoInference,
    [In] InferredTypeEnum EntityTwoInferredType = InferredTypeEnum.kNoInference,
    [In] bool NormalsOpposed = true);

  /// <summary>Creates a new Mate assembly constraint.</summary>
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
  ///     <summary>Optional input constant that specifies how the geometry of entity one is to be interpreted. Depending on the geometry of the entity one, different options are possible. If entity one is a cylinder this can be either kNoInference or kInferredLine. For kNoInference to be valid for a cylinder, entity two must also be a cylinder and they must be the same radius. If entity one is a sphere this can be either kNoInference or kInferredPoint. For kNoInference to be valid for a sphere, entity two must also be a sphere and they must be the same radius. If entity one is a cone this can be either kNoInference or kInferredLine. For kNoInference to be valid for a cone, entity two must also be a cone and they must have the same taper angle. If entity one is a torus this can be either kInferredLine or kInferredPoint. For a plane, only kNoInference is valid.</summary>
  /// </param>
  /// <param name="EntityTwoInferredType">
  ///     <summary>Input enum that specifies how the geometry of entity two is to be interpreted. Depending on the geometry of the entity two, different options are possible. If entity two is a cylinder this can be either kNoInference or kInferredLine. For kNoInference to be valid for a cylinder, entity one must also be a cylinder and they must be the same radius. If entity two is a sphere this can be either kNoInference or kInferredPoint. For kNoInference to be valid for a sphere, entity one must also be a sphere and they must be the same radius. If entity two is a cone this can be either kNoInference or kInferredLine. For kNoInference to be valid for a cone, entity one must also be a cone and they must have the same taper angle. If entity two is a torus this can be either kInferredLine or kInferredPoint. For a plane, only kNoInference is valid.</summary>
  /// </param>
  /// <param name="SolutionType">
  ///     <summary>Optional input MateConstraintSolutionTypeEnum that specifies the solution type for the mate constraint. If not provided this defaults to kOpposedSolutionType.</summary>
  /// </param>
  /// <param name="BiasPointOne">
  ///     <summary>Optional input object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <param name="BiasPointTwo">
  ///     <summary>Optional input object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <returns />
  [DispId(100664335 /*0x0600040F*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MateConstraint AddMateConstraint2(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [MarshalAs(UnmanagedType.Struct), In] object Offset,
    [In] InferredTypeEnum EntityOneInferredType = InferredTypeEnum.kNoInference,
    [In] InferredTypeEnum EntityTwoInferredType = InferredTypeEnum.kNoInference,
    [In] MateConstraintSolutionTypeEnum SolutionType = MateConstraintSolutionTypeEnum.kOpposedSolutionType,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo);

  /// <summary>Creates a new Insert assembly constraint.</summary>
  /// <param name="EntityOne">
  ///     <summary>Object that defines the first object. This object is a circular edge.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Object that defines the second object. This object is a circular edge.</summary>
  /// </param>
  /// <param name="AxesOpposed">
  ///     <summary>Input Boolean that specifies whether the direction of the axes of the input entities are in the same direction or opposed. A value of True indicates they are opposed.</summary>
  /// </param>
  /// <param name="Distance">
  ///     <summary>Input Variant that defines the offset between the two input entities. This can be either a numeric value or a string. A parameter for this value is created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input the units can be specified as part of the string or will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="LockRotation">
  ///     <summary>Optional input Boolean value that specifies whether to lock the rotation or not.</summary>
  /// </param>
  /// <param name="BiasPointOne">
  ///     <summary>Optional input object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <param name="BiasPointTwo">
  ///     <summary>Optional input object that is used help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the two bias points coincident. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <returns />
  [DispId(100664336 /*0x06000410*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  InsertConstraint AddInsertConstraint2(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [In] bool AxesOpposed,
    [MarshalAs(UnmanagedType.Struct), In] object Distance,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object LockRotation,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPointTwo);
}
