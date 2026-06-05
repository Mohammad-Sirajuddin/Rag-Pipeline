// Decompiled with JetBrains decompiler
// Type: Inventor.MoveDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The MoveDefinition object is used to define all of the input required for move body features.  It is also used to query and edit existing move body features.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("61899B80-0F4D-49F5-A3FF-E727155139FD")]
[ComImport]
public interface MoveDefinition
{
  /// <summary>Method that creates a free drag operation on the associated move body feature.</summary>
  /// <param name="XOffset">
  ///     <summary>Input Variant that defines the x offset of the move operation.  This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="YOffset">
  ///     <summary>Input Variant that defines the y offset of the move operation.  This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ZOffset">
  ///     <summary>Input Variant that defines the z offset of the move operation.  This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(84014593)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FreeDragMoveOperation AddFreeDrag([MarshalAs(UnmanagedType.Struct), In] object XOffset, [MarshalAs(UnmanagedType.Struct), In] object YOffset, [MarshalAs(UnmanagedType.Struct), In] object ZOffset);

  /// <summary>Method that creates a move along ray operation on the associated move body feature.</summary>
  /// <param name="DirectionEntity">
  ///     <summary>Input entity that specifies the direction of the move.  Valid input includes linear edges, planar faces, work axes, and work planes.</summary>
  /// </param>
  /// <param name="UseNaturalEntityDirection">
  ///     <summary>Input Boolean that specifies if the movement direction of the bodies uses the natural direction of the direction entity. If True it uses the natural direction.  If False the direction is reversed.</summary>
  /// </param>
  /// <param name="Offset">
  ///     <summary>Input Variant that defines the offset value of the move operation.  This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(84014594)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MoveAlongRayMoveOperation AddMoveAlongRay(
    [MarshalAs(UnmanagedType.IDispatch), In] object DirectionEntity,
    [In] bool UseNaturalEntityDirection,
    [MarshalAs(UnmanagedType.Struct), In] object Offset);

  /// <summary>Method that creates a move rotate about azis operation on the associated move body feature.</summary>
  /// <param name="AxisEntity">
  ///     <summary>Input entity that defines the axis of rotation  Valid input includes linear edges, cylindrical faces, torus faces, and work axes.  The rotation of the body(s) about this entity is defined using the right-hand rule, where the thumb is pointed along the entity in its natural direction and the fingers define the direction of rotation.  The UseEntityNaturalDirection property can be used to reverse the rotation direction.</summary>
  /// </param>
  /// <param name="UseNaturalAxisDirection">
  ///                 <summary>Input Boolean that specifies if the rotation direction of the bodies uses the natural direction of the direction entity. If True it uses the natural direction.  If False the direction is reversed.
  /// The rotation of the body(s) about the axis entity is defined using the right-hand rule, where the thumb is pointed along the entity in its natural direction and the fingers define the direction of rotation.  The UseEntityNaturalDirection property can be used to reverse the rotation direction.</summary>
  ///             </param>
  /// <param name="Angle">
  ///     <summary>Input Variant that defines the rotation angle of the rotate operation.  This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are radians.  If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(84014595)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RotateAboutLineMoveOperation AddRotateAboutAxis(
    [MarshalAs(UnmanagedType.IDispatch), In] object AxisEntity,
    [In] bool UseNaturalAxisDirection,
    [MarshalAs(UnmanagedType.Struct), In] object Angle);

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that returns a copy of the MoveDefinition object.&amp;nbsp;The copy is independent of any feature and making edits to it will not change any feature.&amp;nbsp;A common workflow if you need to makes several edits to a feature is to copy the definition, makes the changes and then assign the definition back to the feature so that all of the edits are made as part of a single update.</summary>
  /// <returns />
  [DispId(84014596)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MoveDefinition Copy();

  [DispId(84014597)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MoveOperation get_MoveOperation([In] int Index);

  /// <summary>Property that returns the number of move operations associated with this definition.&amp;nbsp;The MoveOperation property can be used to access a specific operation.</summary>
  [DispId(84014598)]
  int MoveOperationCount { [DispId(84014598), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the parent MoveFeature of the definition.&amp;nbsp;This can return Nothing in the case where this definition is transient and is not associated with any feature.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  MoveFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets the set of bodies that are affected by this feature.</summary>
  [DispId(84014599)]
  ObjectCollection SurfaceBodies { [DispId(84014599), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84014599), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
