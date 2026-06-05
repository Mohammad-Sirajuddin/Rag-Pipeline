// Decompiled with JetBrains decompiler
// Type: Inventor.iMateDefinitions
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

/// <summary>The iMateDefinitions collection provides access to all of the objects in a part or assembly.</summary>
[Guid("AE309209-288A-4083-BEAB-7DFB7EC9947D")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface iMateDefinitions : IEnumerable
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  iMateDefinition this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new angle iMate definition. The newly created AngleiMateDefinition object is returned.</summary>
  /// <param name="Entity">
  ///     <summary>Object that defines the entity. This object can be a planar face, work plane, linear edge, work axis, or a face that defines an axis.</summary>
  /// </param>
  /// <param name="DirectionReversed">
  ///     <summary>Boolean that specifies whether to reverse the direction of the entity.</summary>
  /// </param>
  /// <param name="Angle">
  ///     <summary>Defines the angle value. This can be either a numeric value or a string. A parameter for this value is created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input the units can be specified as part of the string or will default to the current angle units of the document.</summary>
  /// </param>
  /// <param name="BiasPoint">
  ///     <summary>Point object that is used to help determine the initial position when this iMate definition is used. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <param name="Name">
  ///     <summary>String that specifies the name of the iMate definition. If not specified, a name is automatically generated.</summary>
  /// </param>
  /// <param name="MatchList">
  ///     <summary>Array of Strings that specifies the priority order of the iMate definitions to match.</summary>
  /// </param>
  /// <returns />
  [DispId(83946497)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AngleiMateDefinition AddAngleiMateDefinition(
    [MarshalAs(UnmanagedType.IDispatch), In] object Entity,
    [In] bool DirectionReversed,
    [MarshalAs(UnmanagedType.Struct), In] object Angle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPoint,
    [MarshalAs(UnmanagedType.BStr), In] string Name = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object MatchList);

  /// <summary>Method that creates a new composite iMate definition. The newly created CompositeiMateDefinition object is returned. When iMate definition objects are used as input for a composite iMate, the iMateDefinition objects are no longer directly accessible through the iMateDefinitions collection. They are only accessible through the CompositeiMateDefinition object.</summary>
  /// <param name="iMates">
  ///     <summary>Contains the iMates that are used as input for the composite iMate. The collection must contain only iMateDefinition objects. It will fail if any other object types are input or if any of the objects are a CompositeiMateDefinition object.</summary>
  /// </param>
  /// <param name="Name">
  ///     <summary>Specifies the name of the iMate definition. If not specified, a name is automatically generated.</summary>
  /// </param>
  /// <param name="MatchList">
  ///     <summary>Array of Strings that specifies the priority order of the iMate definitions to match.</summary>
  /// </param>
  /// <returns />
  [DispId(83946498)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CompositeiMateDefinition AddCompositeiMateDefinition(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection iMates,
    [MarshalAs(UnmanagedType.BStr), In] string Name = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object MatchList);

  /// <summary>Method that creates a new flush iMate definition. The newly created FlushiMateDefinition object is returned.</summary>
  /// <param name="Entity">
  ///     <summary>Object that defines the entity. The input object must be either a planar Face object or WorkPlane object.</summary>
  /// </param>
  /// <param name="Offset">
  ///     <summary>Defines the offset value. This can be either a numeric value or a string. A parameter for this value is created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input the units can be specified as part of the string or will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="BiasPoint">
  ///     <summary>Point object that is used to help determine the initial position when this iMate definition is used. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <param name="Name">
  ///     <summary>String that specifies the name of the iMate definition. If not specified, a name is automatically generated.</summary>
  /// </param>
  /// <param name="MatchList">
  ///     <summary>Array of Strings that specifies the priority order of the iMate definitions to match.</summary>
  /// </param>
  /// <returns />
  [DispId(83946499)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FlushiMateDefinition AddFlushiMateDefinition(
    [MarshalAs(UnmanagedType.IDispatch), In] object Entity,
    [MarshalAs(UnmanagedType.Struct), In] object Offset,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPoint,
    [MarshalAs(UnmanagedType.BStr), In] string Name = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object MatchList);

  /// <summary>Method that creates a new mate iMate definition.</summary>
  /// <param name="Entity">
  ///     <summary>Defines the entity to mate.</summary>
  /// </param>
  /// <param name="Offset">
  ///     <summary>Defines the offset value. This can be either a numeric value or a string. A parameter for this value is created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input the units can be specified as part of the string or will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="EntityInferredType">
  ///     <summary>Enum that specifies how the geometry of the entity is to be interpreted. Depending on the geometry of the entity, different options are possible. If the entity is a cylinder this can be either kNoInferrence or kInferredLine. For kNoInferrence to be valid for a cylinder, the matching iMate must also be on a cylinder and they must be the same radius. If the entity is a sphere this can be either kNoInferrence or kInferredPoint. For kNoInferrence to be valid for a sphere, the matching iMate must also be on a sphere and they must be the same radius. If the entity is a cone this can be either kNoInferrence or kInferredLine. For kNoInferrence to be valid for a cone, the matching iMate must also be on a cone and they must have the same taper angle. If the entity is a torus this can be either kInferredLine or kInferredPoint. For a plane, only kNoInferrence is valid.</summary>
  /// </param>
  /// <param name="BiasPoint">
  ///     <summary>Point object that is used to help determine the initial position when this iMate definition is used. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <param name="Name">
  ///     <summary>Specifies the name of the iMate definition. If not specified, a name is automatically generated.</summary>
  /// </param>
  /// <param name="MatchList">
  ///     <summary>Array of Strings that specifies the priority order of the iMate definitions to match.</summary>
  /// </param>
  /// <returns />
  [DispId(83946501)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MateiMateDefinition AddMateiMateDefinition(
    [MarshalAs(UnmanagedType.IDispatch), In] object Entity,
    [MarshalAs(UnmanagedType.Struct), In] object Offset,
    [In] InferredTypeEnum EntityInferredType = InferredTypeEnum.kNoInference,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPoint,
    [MarshalAs(UnmanagedType.BStr), In] string Name = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object MatchList);

  /// <summary>Method that creates a new insert iMate definition. The newly created InsertiMateDefinition object is returned.</summary>
  /// <param name="Entity">
  ///     <summary>Object that defines the entity. This object must be a circular edge.</summary>
  /// </param>
  /// <param name="AxesOpposed">
  ///     <summary>Specifies whether the direction of the axis of the input entities are in the same direction or opposed. A value of True indicates they are opposed.</summary>
  /// </param>
  /// <param name="Distance">
  ///     <summary>Defines the offset value. This can be either a numeric value or a string. A parameter for this value is created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input the units can be specified as part of the string or will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="BiasPoint">
  ///     <summary>Used to help determine the initial position when this iMate definition is used. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <param name="Name">
  ///     <summary>Specifies the name of the iMate definition. If not specified, a name is automatically generated.</summary>
  /// </param>
  /// <param name="MatchList">
  ///     <summary>Array of Strings that specifies the priority order of the iMate definitions to match.</summary>
  /// </param>
  /// <returns />
  [DispId(83946500)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  InsertiMateDefinition AddInsertiMateDefinition(
    [MarshalAs(UnmanagedType.IDispatch), In] object Entity,
    [In] bool AxesOpposed,
    [MarshalAs(UnmanagedType.Struct), In] object Distance,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPoint,
    [MarshalAs(UnmanagedType.BStr), In] string Name = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object MatchList);

  /// <summary>Method that creates a new rotation motion iMate definition.</summary>
  /// <param name="Entity">
  ///     <summary>Defines the entity and it rotation axis. The input object must be a planar Face, a revolved Face, a linear Edge, a WorkPlane, or a WorkAxis object. For planar objects the rotation axis is normal to the input face.</summary>
  /// </param>
  /// <param name="Ratio">
  ///     <summary>Defines the rotation ratio value. This can be either a numeric value or a string. A parameter for this value is created and the supplied string or value is assigned to the parameter. The input value is unitless.</summary>
  /// </param>
  /// <param name="ForwardDirection">
  ///     <summary>Defines the direction of rotation of the objects with respect to the axis direction. If the input value is True then both objects will rotate the same direction around their axes. If False, then they will rotate in opposite directions.</summary>
  /// </param>
  /// <param name="BiasPoint">
  ///     <summary>Point object that is used to help determine the initial position when this iMate definition is used. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <param name="Name">
  ///     <summary>Specifies the name of the iMate definition. If not specified, a name is automatically generated.</summary>
  /// </param>
  /// <param name="MatchList">
  ///     <summary>Array of Strings that specifies the priority order of the iMate definitions to match.</summary>
  /// </param>
  /// <returns />
  [DispId(83946503)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RotateRotateiMateDefinition AddRotateRotateiMateDefinition(
    [MarshalAs(UnmanagedType.IDispatch), In] object Entity,
    [MarshalAs(UnmanagedType.Struct), In] object Ratio,
    [In] bool ForwardDirection,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPoint,
    [MarshalAs(UnmanagedType.BStr), In] string Name = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object MatchList);

  /// <summary>Method that creates a new rotate-translate motion iMate definition.</summary>
  /// <param name="Entity">
  ///     <summary>Defines the entity and its rotation axis. The input object must be a planar Face, a revolved Face, a linear Edge, a WorkPlane, or a WorkAxis object. For planar objects the rotation axis is normal to the input face.</summary>
  /// </param>
  /// <param name="Ratio">
  ///     <summary>Input Variant that defines the distance of translation for every revolution of the rotated occurrence. This can be either a numeric value or a string. A parameter for this value is created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input the units can be specified as part of the string or will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ForwardDirection">
  ///     <summary>Defines the direction of translation with respect to the rotation direction relative to the axes directions. If the input value is True then when the rotation object is rotated in a positive direction about its axis, the translation object will move in the positive direction of its vector, If False, it will move in the negative direction.</summary>
  /// </param>
  /// <param name="BiasPoint">
  ///     <summary>Point object that is used to help determine the initial position when this iMate definition is used. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <param name="Name">
  ///     <summary>Specifies the name of the iMate definition. If not specified, a name is automatically generated.</summary>
  /// </param>
  /// <param name="MatchList">
  ///     <summary>Array of Strings that specifies the priority order of the iMate definitions to match.</summary>
  /// </param>
  /// <returns />
  [DispId(83946504)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RotateTranslateiMateDefinition AddRotateTranslateiMateDefinition(
    [MarshalAs(UnmanagedType.IDispatch), In] object Entity,
    [MarshalAs(UnmanagedType.Struct), In] object Ratio,
    [In] bool ForwardDirection,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPoint,
    [MarshalAs(UnmanagedType.BStr), In] string Name = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object MatchList);

  /// <summary>Method that creates a new tangent iMate definition.</summary>
  /// <param name="Entity">
  ///     <summary>Defines the entity to use for the tangency.</summary>
  /// </param>
  /// <param name="InsideTangency">
  ///     <summary>Specifies the orientation of the surfaces at the tangent contact point of the surfaces.</summary>
  /// </param>
  /// <param name="Offset">
  ///     <summary>Defines the offset value. This can be either a numeric value or a string. A parameter for this value is created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input the units can be specified as part of the string or will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="BiasPoint">
  ///     <summary>Point object that is used to help determine the initial position when this iMate definition is used. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias points you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <param name="Name">
  ///     <summary>Specifies the name of the iMate definition. If not specified, a name is automatically generated.</summary>
  /// </param>
  /// <param name="MatchList">
  ///     <summary>Array of Strings that specifies the priority order of the iMate definitions to match.</summary>
  /// </param>
  /// <returns />
  [DispId(83946502)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TangentiMateDefinition AddTangentiMateDefinition(
    [MarshalAs(UnmanagedType.IDispatch), In] object Entity,
    [In] bool InsideTangency,
    [MarshalAs(UnmanagedType.Struct), In] object Offset,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BiasPoint,
    [MarshalAs(UnmanagedType.BStr), In] string Name = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object MatchList);
}
