// Decompiled with JetBrains decompiler
// Type: Inventor.MoveFaceDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary />
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("B0A76319-7649-4B77-9159-0975E700253B")]
[ComImport]
public interface MoveFaceDefinition
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent MoveFaceFeature of this MoveFaceDefinition object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  MoveFaceFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that creates a copy of this MoveFaceDefinition object. The new MoveFaceDefinition object is independent of any feature. It can edited and used as input to edit an existing feature or to create a new Move Face feature.</summary>
  /// <returns />
  [DispId(84011777)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MoveFaceDefinition Copy();

  /// <summary>Gets and sets the FaceCollection object that contains the faces that are used to define the Move Face feature.</summary>
  [DispId(84011778)]
  FaceCollection Faces { [DispId(84011778), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84011778), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that returns the method used to define the type of the move face operation. The valid values for this property are kDirectionAndDistanceMoveType, kPlanarMoveType, and kFreeMoveType. This property is initialized to kFreeMoveType when the definition is created. Use the MoveFaceTypeDefinition property to get the corresponding definition object.</summary>
  [DispId(84011779)]
  MoveFaceTypeEnum MoveFaceType { [DispId(84011779), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the definition object that defines the type of move.</summary>
  [DispId(84011780)]
  object MoveFaceTypeDefinition { [DispId(84011780), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that sets the move face type to kDirectionAndDistanceMoveType. The move is defined using a direction and a distance along the direction.</summary>
  /// <param name="Distance">
  ///     <summary>Defines the distance to move along the specified direction. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="Direction">
  ///     <summary>Specifies the entity defining the direction for the move. This can either be a WorkAxis, a linear Edge, or a planar Face object.</summary>
  /// </param>
  /// <param name="DirectionReversed">
  ///     <summary>Specifies whether the direction defined by the entity in the Direction argument should be reversed. Defaults to False indicating that the direction is not reversed.</summary>
  /// </param>
  /// <returns />
  [DispId(84011781)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetDirectionAndDistanceMoveType([MarshalAs(UnmanagedType.Struct), In] object Distance, [MarshalAs(UnmanagedType.IDispatch), In] object Direction, [In] bool DirectionReversed = false);

  /// <summary>Method that sets the move face type to kFreeMoveType. The move is defined using a matrix that defines the transform to be applies to the face(s).</summary>
  /// <param name="Transformation">
  ///     <summary>Matrix that defines the free move transform of the faces.</summary>
  /// </param>
  /// <returns />
  [DispId(84011782)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetFreeMoveType([MarshalAs(UnmanagedType.Interface), In] Matrix Transformation);

  /// <summary>Method that sets the move face type to kPlanarMoveType. The move is defined using two points, and optionally, a plane for the move.</summary>
  /// <param name="PointOne">
  ///     <summary>Specifies the first point for the planar move. This can either be a WorkPoint or a Vertex object.</summary>
  /// </param>
  /// <param name="PointTwo">
  ///     <summary>Specifies the second point for the planar move. This can either be a WorkPoint or a Vertex object.</summary>
  /// </param>
  /// <param name="Plane">
  ///     <summary>Specifies the plane for the planar move. This can either be a WorkPlane or a planar Face object. If not specified, the move is based on the input points.</summary>
  /// </param>
  /// <returns />
  [DispId(84011783)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetPlanarMoveType([MarshalAs(UnmanagedType.IDispatch), In] object PointOne, [MarshalAs(UnmanagedType.IDispatch), In] object PointTwo, [MarshalAs(UnmanagedType.Struct), In, Optional] object Plane);

  /// <summary>Gets and sets whether the move operation should propagate to adjacent tangent faces.</summary>
  [DispId(84011784)]
  bool AutomaticBlending { [DispId(84011784), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84011784), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
