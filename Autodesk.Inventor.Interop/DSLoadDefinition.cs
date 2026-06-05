// Decompiled with JetBrains decompiler
// Type: Inventor.DSLoadDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>DSLoadDefinition Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("7771DA55-AFDF-4E9A-9055-1CAA9B9CFFE5")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface DSLoadDefinition
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the parent DSLoad object this definition object is associated with.&amp;nbsp;If this definition is not associated with a load then this property returns Nothing.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  DSLoad Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Creates a copy of this DSLoadDefinition object. The new DSLoadDefinition object is independent of any load. It can edited and used as input to edit an existing load or to create a new load.&amp;nbsp;Creating a copy of a definition, editing it, and then assigning it back to the load can be a more efficient way of editing multiple inputs because it results in a single recompute.</summary>
  /// <returns />
  [DispId(100702465)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DSLoadDefinition Copy();

  /// <summary>Gets and sets Entity that defines the direction of the load.&amp;nbsp;Valid geometry includes planar and cylindrical faces, and linear edges.</summary>
  [DispId(100702466)]
  object DirectionEntity { [DispId(100702466), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(100702466), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  /// <summary>Gets and sets the color of the force or torque glyph as seen during the playback of the simulation.&amp;nbsp;The IsDisplayed property controls whether the glyph is displayed or not.</summary>
  [DispId(100702467)]
  Color GlyphColor { [DispId(100702467), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(100702467), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the scale of the load glyph. This property is writable when the DSLoadDefinition object has been created using the DSLoads.CreateLoadDefinition or DSLoadDefinition.Copy methods.</summary>
  [DispId(100702468)]
  double GlyphScale { [DispId(100702468), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100702468), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the how the direction of the force or torque is defined.&amp;nbsp;If True, the direction of the force or torque is defined relative to the coordinate system of the component containing the force or torque.&amp;nbsp;If False, the direction of the force or torque.</summary>
  [DispId(100702469)]
  bool IsAssociativeLoadDirection { [DispId(100702469), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100702469), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets if the magnitude and direction of this load is defined by vector components or a specified magnitude and direction entity.</summary>
  [DispId(100702470)]
  bool IsDefinedByVectorComponents { [DispId(100702470), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100702470), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether the direction of the load, when defined by an entity, is in the natural direction defined by the entity or reversed.</summary>
  [DispId(100702471)]
  bool IsDirectionEntityNaturalDirection { [DispId(100702471), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100702471), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets if the arrow for the force or torque is displayed during the playback of the simulation.</summary>
  [DispId(100702472)]
  bool IsDisplayed { [DispId(100702472), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100702472), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the location of the load. The location is defined by specifying geometry and the location coordinate is inferred from the selected geometry.&amp;nbsp;This provides that inferred coordinate regardless of the entity that was used to specify the location.</summary>
  [DispId(100702473)]
  Point Location { [DispId(100702473), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets Entity that defines the location of the load.</summary>
  [DispId(100702474)]
  object LocationEntity { [DispId(100702474), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(100702474), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  /// <summary>Gets the DSValue object that defines the magnitude of the load. The value of the magnitude can be accessed through the returned DSValue object.
  /// This property returns Nothing in the case where the IsDefinedByVectorComponents is True. To change the definition of the load to be defined by a magnitude and direction use the SetByMagnitudeAndDirection method.
  /// Setting the magnitude using the SetValueUsingArray method of the DSValue object is currently limited to motion, magnitude, and x,y,z coordinates.</summary>
  [DispId(100702475)]
  DSValue Magnitude { [DispId(100702475), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Specifies the direction and magnitude of this load to be defined by a magnitude value and a direction defined by an entity.</summary>
  /// <param name="Magnitude">
  ///     <summary>Input Variant value that specifies the magnitude of the load.  This can be either a Double indicating the load in database units, a String containing a valid expression that results in either force or torque units, or a DSGraph object.</summary>
  /// </param>
  /// <param name="DirectionEntity">
  ///     <summary>Input entity that defines the direction of the load.  Valid geometry includes planar and cylindrical faces, and linear edges.</summary>
  /// </param>
  /// <param name="NaturalEntityDirection">
  ///     <summary>Input Boolean value that specifies if the direction is the same as the natural direction of the direction entity or reversed.</summary>
  /// </param>
  /// <returns />
  [DispId(100702476)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByMagnitudeAndDirection(
    [MarshalAs(UnmanagedType.Struct), In] object Magnitude,
    [MarshalAs(UnmanagedType.IDispatch), In] object DirectionEntity,
    [In] bool NaturalEntityDirection);

  /// <summary>Specifies the direction and magnitude of this load to be defined by the x, y, z components of a vector.</summary>
  /// <param name="XComponent">
  ///     <summary>Input Variant value that specifies the X component value of the vector.  This can be either a Double indicating the load in database units, a String containing a valid expression that results in either force or torque units, or a DSValueGraph object.</summary>
  /// </param>
  /// <param name="YComponent">
  ///     <summary>Input Variant value that specifies the Y component value of the vector.  This can be either a Double indicating the load in database units, a String containing a valid expression that results in either force or torque units, or a DSValueGraph object.</summary>
  /// </param>
  /// <param name="ZComponent">
  ///     <summary>Input Variant value that specifies the Z component value of the vector.  This can be either a Double indicating the load in database units, a String containing a valid expression that results in either force or torque units, or a DSValueGraph object.</summary>
  /// </param>
  /// <returns />
  [DispId(100702477)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetByVector([MarshalAs(UnmanagedType.Struct), In] object XComponent, [MarshalAs(UnmanagedType.Struct), In] object YComponent, [MarshalAs(UnmanagedType.Struct), In] object ZComponent);

  /// <summary>Gets a Vector indicating the vector of the load.&amp;nbsp;This can be used to get the load vector regardless of whether it has been defined using geometry or the x, y, z, components.</summary>
  [DispId(100702478)]
  Vector Vector { [DispId(100702478), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the DSValue object that defines the X component of the vector. This property returns Nothing in the case where the IsDefinedByVectorComponents is False.&amp;nbsp;To change the definition of the load to be defined by a vector use the SetByVector method.</summary>
  [DispId(100702479)]
  DSValue VectorXComponent { [DispId(100702479), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the DSValue object that defines the Y component of the vector. This property returns Nothing in the case where the IsDefinedByVectorComponents is False.&amp;nbsp;To change the definition of the load to be defined by a vector use the SetByVector method.</summary>
  [DispId(100702480)]
  DSValue VectorYComponent { [DispId(100702480), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the DSValue object that defines the Z component of the vector. This property returns Nothing in the case where the IsDefinedByVectorComponents is False.&amp;nbsp;To change the definition of the load to be defined by a vector use the SetByVector method.</summary>
  [DispId(100702481)]
  DSValue VectorZComponent { [DispId(100702481), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets whether the load is suppressed.</summary>
  [DispId(100702482)]
  bool IsSuppressed { [DispId(100702482), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100702482), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
