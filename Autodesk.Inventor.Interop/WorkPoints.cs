// Decompiled with JetBrains decompiler
// Type: Inventor.WorkPoints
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

/// <summary>Provides access to all of the &lt;link Inventor::WorkPoint, WorkPoint&gt; objects in the parent document and provides methods to create new work points.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("28DD48C7-8D70-11D4-8DDE-0010B541CAA8")]
[ComImport]
public interface WorkPoints : IEnumerable
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  WorkPoint this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property returning the parent &lt;link Inventor::ComponentDefinition, ComponentDefinition&gt; object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ComponentDefinition Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new work point at the intersection of the three input planes. If the three input planes don't intersect an error will occur. This method is not currently supported when creating a work point within an assembly.</summary>
  /// <param name="Plane1">
  ///     <summary>Input object that represents a plane. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <param name="Plane2">
  ///     <summary>Input object that represents a plane. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <param name="Plane3">
  ///     <summary>Input object that represents a plane. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <param name="Construction">
  ///                 <summary>Optional Input Boolean that specifies whether to create the work point as a construction point or not. The default is False, which indicates to create a standard work point. A construction work point is hidden from the user and is not displayed graphically or listed in the browser. If work features are created as construction:
  /// Deleting any downstream feature that consumes this construction work feature will have the effect of deleting this work feature as well.
  /// If there are no consumers of the construction work feature, it is the responsibility of the creator to delete them since they will never get cleaned up and are not visible to users. </summary>
  ///             </param>
  /// <returns />
  [DispId(83893249)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPoint AddByThreePlanes([MarshalAs(UnmanagedType.IDispatch), In] object Plane1, [MarshalAs(UnmanagedType.IDispatch), In] object Plane2, [MarshalAs(UnmanagedType.IDispatch), In] object Plane3, [In] bool Construction = false);

  /// <summary>Method that creates a new work point at the intersection of the two input lines. If the lines don't intersect an error will occur. This method is not currently supported when creating a work point within an assembly.</summary>
  /// <param name="Line1">
  ///     <summary>Input object that represents a line. This object can be a linear Edge, WorkAxis, or SketchLine object.</summary>
  /// </param>
  /// <param name="Line2">
  ///     <summary>Input object that represents a line. This object can be a linear Edge, WorkAxis, or SketchLine object.</summary>
  /// </param>
  /// <param name="Construction">
  ///                 <summary>Optional Input Boolean that specifies whether to create the work point as a construction point or not. The default is False, which indicates to create a standard work point. A construction work point is hidden from the user and is not displayed graphically or listed in the browser. If work features are created as construction:
  /// Deleting any downstream feature that consumes this construction work feature will have the effect of deleting this work feature as well.
  /// If there are no consumers of the construction work feature, it is the responsibility of the creator to delete them since they will never get cleaned up and are not visible to users. </summary>
  ///             </param>
  /// <returns />
  [DispId(83893250)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPoint AddByTwoLines([MarshalAs(UnmanagedType.IDispatch), In] object Line1, [MarshalAs(UnmanagedType.IDispatch), In] object Line2, [In] bool Construction = false);

  /// <summary>Method that creates a new work point at the intersection of the input curve and entity. This method is not currently supported when creating a work point within an assembly.</summary>
  /// <param name="Curve">
  ///     <summary>Input object that represents a curve. This object can be an edge or a 2d or 3d sketch entity.</summary>
  /// </param>
  /// <param name="Entity">
  ///     <summary>Input object that will be intersected with the curve. This object can be a face or a work plane. There is a current limitation that this must be a planar face or work plane when anything but a line is input as the curve. Any face can be used when the curve is a line.</summary>
  /// </param>
  /// <param name="ProximityPoint">
  ///     <summary>Input Point object that indicates multiple solutions to use. For example, a circle can intersect a plane twice, or a spline can intersect multiple times. If this argument is supplied, the result closest to the input point will be used. If this argument is not supplied and multiple solutions are possible, one solution will be arbitrarily chosen.</summary>
  /// </param>
  /// <param name="Construction">
  ///                 <summary>Optional Input Boolean that specifies whether to create the work point as a construction point or not. The default is False, which indicates to create a standard work point. A construction work point is hidden from the user and is not displayed graphically or listed in the browser. If work features are created as construction:
  /// Deleting any downstream feature that consumes this construction work feature will have the effect of deleting this work feature as well.
  /// If there are no consumers of the construction work feature, it is the responsibility of the creator to delete them since they will never get cleaned up and are not visible to users. </summary>
  ///             </param>
  /// <returns />
  [DispId(83893255)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPoint AddByCurveAndEntity(
    [MarshalAs(UnmanagedType.IDispatch), In] object Curve,
    [MarshalAs(UnmanagedType.IDispatch), In] object Entity,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ProximityPoint,
    [In] bool Construction = false);

  /// <summary>Method that creates a new work point at the input point. This method is not currently supported when creating a work point within an assembly.</summary>
  /// <param name="Point">
  ///     <summary>Input object that represents a point. This object can be a Vertex or SketchPoint object.</summary>
  /// </param>
  /// <param name="Construction">
  ///                 <summary>Optional Input Boolean that specifies whether to create the work point as a construction point or not. The default is False, which indicates to create a standard work point. A construction work point is hidden from the user and is not displayed graphically or listed in the browser. If work features are created as construction:
  /// Deleting any downstream feature that consumes this construction work feature will have the effect of deleting this work feature as well.
  /// If there are no consumers of the construction work feature, it is the responsibility of the creator to delete them since they will never get cleaned up and are not visible to users. </summary>
  ///             </param>
  /// <returns />
  [DispId(83893252)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPoint AddByPoint([MarshalAs(UnmanagedType.IDispatch), In] object Point, [In] bool Construction = false);

  /// <summary>Method that creates a new work point at the midpoint of the input edge. This method is not currently supported when creating a work point within an assembly.</summary>
  /// <param name="Edge">
  ///     <summary>Input Edge object. Any open edge is valid as input. Inputting a closed edge, (i.e. circle), will cause and error to occur.</summary>
  /// </param>
  /// <param name="Construction">
  ///                 <summary>Optional Input Boolean that specifies whether to create the work point as a construction point or not. The default is False, which indicates to create a standard work point. A construction work point is hidden from the user and is not displayed graphically or listed in the browser. If work features are created as construction:
  /// Deleting any downstream feature that consumes this construction work feature will have the effect of deleting this work feature as well.
  /// If there are no consumers of the construction work feature, it is the responsibility of the creator to delete them since they will never get cleaned up and are not visible to users. </summary>
  ///             </param>
  /// <returns />
  [DispId(83893253)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPoint AddByMidPoint([MarshalAs(UnmanagedType.Interface), In] Edge Edge, [In] bool Construction = false);

  /// <summary>Method that creates a new work point at the position specified by the input point. When used to create a work point within an assembly the resulting work point will return an AssemblyWorkPointDef definition.</summary>
  /// <param name="Point">
  ///     <summary>Input Point object.</summary>
  /// </param>
  /// <param name="Construction">
  ///                 <summary>Optional Input Boolean that specifies whether to create the work point as a construction point or not. The default is False, which indicates to create a standard work point. A construction work point is hidden from the user and is not displayed graphically or listed in the browser. If work features are created as construction:
  /// Deleting any downstream feature that consumes this construction work feature will have the effect of deleting this work feature as well.
  /// If there are no consumers of the construction work feature, it is the responsibility of the creator to delete them since they will never get cleaned up and are not visible to users. </summary>
  ///             </param>
  /// <returns />
  [DispId(83893254)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPoint AddFixed([MarshalAs(UnmanagedType.Interface), In] Point Point, [In] bool Construction = false);

  /// <summary>Method that creates a new work point at the center of the torus specified by the input face. This method is not currently supported when creating a work point within an assembly.</summary>
  /// <param name="Face">
  ///     <summary>Input Face object whose geometry is a torus surface. An error occurs if the geometry of the input face is not a torus surface.</summary>
  /// </param>
  /// <param name="Construction">
  ///     <summary>Optional Input Boolean that specifies whether to create the work point as a construction point or not. The default is False, which indicates to create a standard work point. A construction work point is hidden from the user and is not displayed graphically or listed in the browser.</summary>
  /// </param>
  /// <returns />
  [DispId(83893256)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPoint AddByTorusCenterPoint([MarshalAs(UnmanagedType.Interface), In] Face Face, [In] bool Construction = false);

  /// <summary>Creates a new work point at the center of the sphere specified by the input face. This method is not currently supported when creating a work point within an assembly.</summary>
  /// <param name="Face">
  ///     <summary>Input Face object whose geometry is a spherical surface.  An error occurs if the geometry of the input face is not a spherical surface.</summary>
  /// </param>
  /// <param name="Construction">
  ///     <summary>Optional Input Boolean that specifies whether to create the work point as a construction point or not.  The default is False, which indicates to create a standard work point.  A construction work point is hidden from the user and is not displayed graphically or listed in the browser.</summary>
  /// </param>
  /// <returns />
  [DispId(83893258)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPoint AddBySphereCenterPoint([MarshalAs(UnmanagedType.Interface), In] Face Face, [In] bool Construction = false);

  /// <summary>Method that creates a new work point at the centroid of the input entities. This method is not currently supported when creating a work point within an assembly.</summary>
  /// <param name="Entities">
  ///     <summary>Input object that specifies the entities. This can be an Edge, an EdgeLoop object or an EdgeCollection containing one or more edges. If an EdgeCollection is input, the collection must contain connected edges. If isolated edges appear in the collection, the method will fail.</summary>
  /// </param>
  /// <param name="Construction">
  ///     <summary>Optional Input Boolean that specifies whether to create the work point as a construction point or not. The default is False, which indicates to create a standard work point. A construction work point is hidden from the user and is not displayed graphically or listed in the browser.</summary>
  /// </param>
  /// <returns />
  [DispId(83893257)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkPoint AddAtCentroid([MarshalAs(UnmanagedType.IDispatch), In] object Entities, [In] bool Construction = false);
}
