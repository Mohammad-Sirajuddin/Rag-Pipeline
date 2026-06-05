// Decompiled with JetBrains decompiler
// Type: Inventor.WorkAxes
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

/// <summary>The WorkAxes collection object provides access to all of the &lt;link Inventor::WorkAxis, WorkAxis&gt; objects in the parent document and provides methods to create new work axes.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("28DD48B5-8D70-11D4-8DDE-0010B541CAA8")]
[ComImport]
public interface WorkAxes : IEnumerable
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  WorkAxis this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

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

  /// <summary>Method that creates a new work axis based on the input line. This method is not currently supported when creating a work axis within an assembly.</summary>
  /// <param name="Line">
  ///     <summary>Input object that represents a line. This object can be a linear Edge, SketchLine, or SketchLine3D object.</summary>
  /// </param>
  /// <param name="Construction">
  ///     <summary>Optional Input Boolean that specifies whether to create the work axis as a construction axis or not. The default is False, which indicates to create a standard work axis. A construction work axis is hidden from the user and is not displayed graphically or listed in the browser. If work features are created as construction: * Deleting any downstream feature that consumes this construction work feature will have the effect of deleting this work feature as well. * If there are no consumers of the construction work feature, it is the responsibility of the creator to delete them since they will never get cleaned up and are not visible to users.</summary>
  /// </param>
  /// <returns />
  [DispId(83890945)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkAxis AddByLine([MarshalAs(UnmanagedType.IDispatch), In] object Line, [In] bool Construction = false);

  /// <summary>Method that creates a new work axis at the intersection of the two input planes. This method is not currently supported when creating a work axis within an assembly.</summary>
  /// <param name="Plane1">
  ///     <summary>First input plane object for which to find the intersection at which to create the work axis. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <param name="Plane2">
  ///     <summary>Second input plane object for which to find the intersection at which to create the work axis. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <param name="Construction">
  ///     <summary>Optional Input Boolean that specifies whether to create the work axis as a construction axis or not. The default is False, which indicates to create a standard work axis, not a construction work axis. A construction work axis is hidden from the user and is not displayed graphically or listed in the browser. If work features are created as construction: * Deleting any downstream feature that consumes this construction work feature will have the effect of deleting this work feature as well. * If there are no consumers of the construction work feature, it is the responsibility of the creator to delete them since they will never get cleaned up and are not visible to users.</summary>
  /// </param>
  /// <returns />
  [DispId(83890946)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkAxis AddByTwoPlanes([MarshalAs(UnmanagedType.IDispatch), In] object Plane1, [MarshalAs(UnmanagedType.IDispatch), In] object Plane2, [In] bool Construction = false);

  /// <summary>Method that creates a new work axis through the two input points. This method is not currently supported when creating a work axis within an assembly.</summary>
  /// <param name="Point1">
  ///     <summary>Input object that represents a point. This object can be a WorkPoint, Vertex, or SketchPoint object.</summary>
  /// </param>
  /// <param name="Point2">
  ///     <summary>Input object that represents a point. This object can be a WorkPoint, Vertex, or SketchPoint object.</summary>
  /// </param>
  /// <param name="Construction">
  ///     <summary>Optional Input Boolean that specifies whether to create the work axis as a construction axis or not. The default is False, which indicates to create a standard work axis, not a construction work axis. A construction work axis is hidden from the user and is not displayed graphically or listed in the browser. If work features are created as construction: * Deleting any downstream feature that consumes this construction work feature will have the effect of deleting this work feature as well. * If there are no consumers of the construction work feature, it is the responsibility of the creator to delete them since they will never get cleaned up and are not visible to users.</summary>
  /// </param>
  /// <returns />
  [DispId(83890947)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkAxis AddByTwoPoints([MarshalAs(UnmanagedType.IDispatch), In] object Point1, [MarshalAs(UnmanagedType.IDispatch), In] object Point2, [In] bool Construction = false);

  /// <summary>Method that creates a new work axis through the axis of a revolved face. This method is not currently supported when creating a work axis within an assembly.</summary>
  /// <param name="Face">
  ///     <summary>Input Face object whose geometry is a revolved surface. Valid surface types include cylinders, cones, and toroids.</summary>
  /// </param>
  /// <param name="Construction">
  ///     <summary>Optional Input Boolean that specifies whether to create the work axis as a construction axis or not. The default is False, which indicates to create a standard work axis. A construction work axis is hidden from the user and is not displayed graphically or listed in the browser.</summary>
  /// </param>
  /// <returns />
  [DispId(83890948)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkAxis AddByRevolvedFace([MarshalAs(UnmanagedType.Interface), In] Face Face, [In] bool Construction = false);

  [DispId(83890949)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkAxis AddByPointAndPlane([MarshalAs(UnmanagedType.IDispatch), In] object Point, [MarshalAs(UnmanagedType.IDispatch), In] object Plane, [In] bool Construction = false);

  /// <summary>Method that creates a new work axis that is along a line defined by projecting the input line onto the input plane along the plane normal. This method is not currently supported when creating a work axis within an assembly.</summary>
  /// <param name="Line">
  ///     <summary>Input line object to project along the plane. This object can be a linear Edge, WorkAxis, or SketchLine object.</summary>
  /// </param>
  /// <param name="Plane">
  ///     <summary>Input plane object along which to project the line. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <param name="Construction">
  ///     <summary>Optional Input Boolean that specifies whether to create the work axis as a construction axis or not. The default is False, which indicates to create a standard work axis, not a construction work axis. A construction work axis is hidden from the user and is not displayed graphically or listed in the browser. If work features are created as construction: * Deleting any downstream feature that consumes this construction work feature will have the effect of deleting this work feature as well. * If there are no consumers of the construction work feature, it is the responsibility of the creator to delete them since they will never get cleaned up and are not visible to users.</summary>
  /// </param>
  /// <returns />
  [DispId(83890950)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkAxis AddByLineAndPlane([MarshalAs(UnmanagedType.IDispatch), In] object Line, [MarshalAs(UnmanagedType.IDispatch), In] object Plane, [In] bool Construction = false);

  /// <summary>Method that creates a new work axis that passes through the input point in the direction of the input vector. When used to create a work axis within an assembly the resulting work axis will return an AssemblyWorkAxisDef definition.</summary>
  /// <param name="Point">
  ///     <summary>Input &lt;link Inventor::Point, Point&gt; object.</summary>
  /// </param>
  /// <param name="Axis">
  ///     <summary>Input UnitVector object. that defines the X-axis vector of the work plane.</summary>
  /// </param>
  /// <param name="Construction">
  ///     <summary>Optional Input Boolean that specifies whether to create the work axis as a construction axis or not. The default is False, which indicates to create a standard work axis. A construction work axis is hidden from the user and is not displayed graphically or listed in the browser.</summary>
  /// </param>
  /// <returns />
  [DispId(83890951)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkAxis AddFixed([MarshalAs(UnmanagedType.Interface), In] Point Point, [MarshalAs(UnmanagedType.Interface), In] UnitVector Axis, [In] bool Construction = false);

  /// <summary>Method that creates a new work axis based on the input analytic edge. This method is not currently supported when creating a work axis within an assembly.</summary>
  /// <param name="Edge">
  ///     <summary>Input Edge object that can be a circle, arc, or an ellipse.</summary>
  /// </param>
  /// <param name="Construction">
  ///     <summary>Optional Input Boolean that specifies whether to create the work axis as a construction axis or not. The default is False, which indicates to create a standard work axis. A construction work axis is hidden from the user and is not displayed graphically or listed in the browser.</summary>
  /// </param>
  /// <returns />
  [DispId(83890952)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkAxis AddByAnalyticEdge([MarshalAs(UnmanagedType.Interface), In] Edge Edge, [In] bool Construction = false);

  /// <summary>Method that creates a new work axis that is parallel to a line and passes through the input point. This method is not currently supported when creating a work axis within an assembly.</summary>
  /// <param name="Line">
  ///     <summary>Input object that represents a line. This object can be a linear Edge, WorkAxis, SketchLine, or SketchLine3D object.</summary>
  /// </param>
  /// <param name="Point">
  ///     <summary>Input object that represents a point. This object can be a Vertex, WorkPoint, SketchPoint, or SketchPoint3D object.</summary>
  /// </param>
  /// <param name="Construction">
  ///     <summary>Optional Input Boolean that specifies whether to create the work axis as a construction axis or not. The default is False, which indicates to create a standard work axis. A construction work axis is hidden from the user and is not displayed graphically or listed in the browser.</summary>
  /// </param>
  /// <returns />
  [DispId(83890953)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkAxis AddByLineAndPoint([MarshalAs(UnmanagedType.IDispatch), In] object Line, [MarshalAs(UnmanagedType.IDispatch), In] object Point, [In] bool Construction = false);

  /// <summary>Method that creates a new work axis that passes through the point and is normal to the input surface. This method is not currently supported when creating a work axis within an assembly.</summary>
  /// <param name="Surface">
  ///     <summary>Input object that represents a surface entity. This object can be a Face (planar or non-planar), a WorkPlane or a PlanarSketch object.</summary>
  /// </param>
  /// <param name="Point">
  ///     <summary>Input object that represents a point. This object can be a WorkPoint, Vertex, SketchPoint, or SketchPoint3D object.</summary>
  /// </param>
  /// <param name="Construction">
  ///     <summary>Optional Input Boolean that specifies whether to create the work axis as a construction axis or not. The default is False which indicates to create a standard work axis, not a construction work axis. A construction work axis is hidden from the user and is not displayed graphically or listed in the browser.</summary>
  /// </param>
  /// <returns />
  [DispId(83890954)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WorkAxis AddByNormalToSurface([MarshalAs(UnmanagedType.IDispatch), In] object Surface, [MarshalAs(UnmanagedType.IDispatch), In] object Point, [In] bool Construction = false);
}
