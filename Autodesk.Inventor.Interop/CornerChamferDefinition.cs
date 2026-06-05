// Decompiled with JetBrains decompiler
// Type: Inventor.CornerChamferDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The CornerChamferDefinition object is a utility object used for creating, querying, and editing sheet metal corner chamfer features.</summary>
[DefaultMember("Type")]
[Guid("E16AEA74-FC21-4762-85D9-A4B20B06A095")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface CornerChamferDefinition
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the ChamferDefinition object that defines how the chamfer is defined.</summary>
  [DispId(151011585)]
  ChamferDefinition ChamferDefinition { [DispId(151011585), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns an enum indicating how the chamfer is defined.</summary>
  [DispId(151011586)]
  ChamferDefinitionTypeEnum ChamferDefinitionType { [DispId(151011586), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Function that creates a copy of this CornerChamferDefinition object. The copy is independent of any other object and can be edited without affecting anything else. It can then be used as input to either modify an existing corner round or create a new corner round feature.</summary>
  /// <returns />
  [DispId(151011588)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CornerChamferDefinition Copy();

  /// <summary>Gets the edges used for this corner chamfer.</summary>
  [DispId(151011587)]
  EdgeCollection CornerEdges { [DispId(151011587), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151011587), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that returns the parent CornerChamferFeature object of this CornerChamferDefinition object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  CornerChamferFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that changes the way this corner chamfer is defined so that it is defined using an equal distance from the corner.</summary>
  /// <param name="CornerEdges">
  ///     <summary>Input EdgeCollection object that contains all of the corners to apply a fillet on. These must be corner edges.</summary>
  /// </param>
  /// <param name="Distance">
  ///     <summary>Input Variant that defines the distance from the edge. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(151011589)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetDistance([MarshalAs(UnmanagedType.Interface), In] EdgeCollection CornerEdges, [MarshalAs(UnmanagedType.Struct), In] object Distance);

  /// <summary>Method that changes the CornerChamferDefinition object to define a chamfer that is measured by an offset from the corner along one face and then ang chamfer feature where the chamfer is defined by a distance from an edge and an angle from a face.</summary>
  /// <param name="CornerEdges">
  ///     <summary>Input EdgeCollection object that contains all of the corners to apply a fillet on. These must be corner edges and must also be edges of the face specified through the Face argument.</summary>
  /// </param>
  /// <param name="Face">
  ///     <summary>Input Face object that the chamfer angle is measured from.</summary>
  /// </param>
  /// <param name="Distance">
  ///     <summary>Input Variant that defines the distance for the chamfer. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="Angle">
  ///     <summary>Input Variant that defines the angle for the chamfer. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(151011590)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetDistanceAndAngle([MarshalAs(UnmanagedType.Interface), In] EdgeCollection CornerEdges, [MarshalAs(UnmanagedType.Interface), In] Face Face, [MarshalAs(UnmanagedType.Struct), In] object Distance, [MarshalAs(UnmanagedType.Struct), In] object Angle);

  /// <summary>Method that changes the CornerChamferDefinition object to define a chamfer that is measured by two offset distances.</summary>
  /// <param name="CornerEdge">
  ///     <summary>Input Edge object that defines the corner to place the chamfer on..</summary>
  /// </param>
  /// <param name="Face">
  ///     <summary>Input Face object that specifies which face the first distance applies to. The corner edges specified must lie on this face.</summary>
  /// </param>
  /// <param name="DistanceOne">
  ///     <summary>Input Variant that defines the first distance for the chamfer.. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="DistanceTwo">
  ///     <summary>Input Variant that defines the second distance for the chamfer.. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(151011591)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetTwoDistances([MarshalAs(UnmanagedType.Interface), In] Edge CornerEdge, [MarshalAs(UnmanagedType.Interface), In] Face Face, [MarshalAs(UnmanagedType.Struct), In] object DistanceOne, [MarshalAs(UnmanagedType.Struct), In] object DistanceTwo);
}
