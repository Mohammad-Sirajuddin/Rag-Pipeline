// Decompiled with JetBrains decompiler
// Type: Inventor.ChamferFeatures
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

/// <summary>The ChamferFeatures collection object provides access to all of the objects in a component definition and provides methods to create additional ChamferFeature objects.</summary>
[Guid("2D38284B-DEAD-48C3-905D-02D1B7432699")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface ChamferFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  ChamferFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new ChamferFeature defined by a specified distance. The new ChamferFeature is returned.</summary>
  /// <param name="Edges">
  ///     <summary>Input object that contains the edges to be chamfered.</summary>
  /// </param>
  /// <param name="Distance">
  ///     <summary>Input Variant that defines the distance for the chamfer. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current distance units of the document.</summary>
  /// </param>
  /// <param name="AutomaticEdgeChain">
  ///     <summary>Optional input Boolean that defines if automatic edge chaining along tangentially connected edges should be performed. The default is True.</summary>
  /// </param>
  /// <param name="CornerSetback">
  ///     <summary>Optional Boolean that defines how any corners will be treated. If True, the corner is joined by a flat intersection. If False, the corner is defined by the intersection of the chamfers. The default is True.</summary>
  /// </param>
  /// <param name="PreserveAllFeatures">
  ///     <summary>Optional Boolean that defines the behavior when the chamfer intersects the body other than at adjacent faces. The default is False.</summary>
  /// </param>
  /// <returns />
  [DispId(83909377)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ChamferFeature AddUsingDistance(
    [MarshalAs(UnmanagedType.Interface), In] EdgeCollection Edges,
    [MarshalAs(UnmanagedType.Struct), In] object Distance,
    [In] bool AutomaticEdgeChain = true,
    [In] bool CornerSetback = true,
    [In] bool PreserveAllFeatures = false);

  /// <summary>Method that creates a new ChamferFeature that is defined by a distance and at a specified angle to an input face. The new ChamferFeature is returned.</summary>
  /// <param name="Edges">
  ///     <summary>Input object that contains the edges to be chamfered.</summary>
  /// </param>
  /// <param name="Face">
  ///     <summary>Input object that is chamfer angle is measured from.</summary>
  /// </param>
  /// <param name="Distance">
  ///     <summary>Input Variant that defines the distance for the chamfer. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current distance units of the document.</summary>
  /// </param>
  /// <param name="Angle">
  ///     <summary>Input Variant that defines the angle for the chamfer. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <param name="AutomaticEdgeChain">
  ///     <summary>Optional input Boolean that defines if automatic edge chaining along tangentially connected edges should be performed. The default is True.</summary>
  /// </param>
  /// <param name="PreserveAllFeatures">
  ///     <summary>Optional Boolean that defines the behavior when the chamfer intersects the body other than at adjacent faces. The default is False.</summary>
  /// </param>
  /// <returns />
  [DispId(83909378)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ChamferFeature AddUsingDistanceAndAngle(
    [MarshalAs(UnmanagedType.Interface), In] EdgeCollection Edges,
    [MarshalAs(UnmanagedType.Interface), In] Face Face,
    [MarshalAs(UnmanagedType.Struct), In] object Distance,
    [MarshalAs(UnmanagedType.Struct), In] object Angle,
    [In] bool AutomaticEdgeChain = true,
    [In] bool PreserveAllFeatures = false);

  /// <summary>Method that creates a new ChamferFeature that is defined by two distances. The new ChamferFeature is returned.</summary>
  /// <param name="Edges">
  ///     <summary>Input edges that define the chamfer. This must be either a single edge or a set of tangent continuous edges.</summary>
  /// </param>
  /// <param name="Face">
  ///     <summary>Input object that specifies which face distance one applies to. The first edge in the list of edges must lie on this face.</summary>
  /// </param>
  /// <param name="DistanceOne">
  ///     <summary>Input Variant that defines the first distance for the chamfer. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current distance units of the document.</summary>
  /// </param>
  /// <param name="DistanceTwo">
  ///     <summary>Input Variant that defines the second distance for the chamfer. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current distance units of the document.</summary>
  /// </param>
  /// <param name="AutomaticEdgeChain">
  ///     <summary>Optional input Boolean that defines if automatic edge chaining along tangentially connected edges should be performed. The default is True.</summary>
  /// </param>
  /// <param name="PreserveAllFeatures">
  ///     <summary>Optional Boolean that defines the behavior when the chamfer intersects the body other than at adjacent faces. The default is False.</summary>
  /// </param>
  /// <returns />
  [DispId(83909379)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ChamferFeature AddUsingTwoDistances(
    [MarshalAs(UnmanagedType.Interface), In] EdgeCollection Edges,
    [MarshalAs(UnmanagedType.Interface), In] Face Face,
    [MarshalAs(UnmanagedType.Struct), In] object DistanceOne,
    [MarshalAs(UnmanagedType.Struct), In] object DistanceTwo,
    [In] bool AutomaticEdgeChain = true,
    [In] bool PreserveAllFeatures = false);
}
