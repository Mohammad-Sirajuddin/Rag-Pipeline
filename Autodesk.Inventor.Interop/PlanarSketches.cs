// Decompiled with JetBrains decompiler
// Type: Inventor.PlanarSketches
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

/// <summary>The PlanarSketches collection object provides access to all of the objects and provides methods to create additional PlanarSketch objects. See the article in the overviews section.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("A03B2CAF-A5F8-4522-BF79-CF4D497DCF4E")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface PlanarSketches : IEnumerable
{
  [DispId(0)]
  PlanarSketch this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new sketch based on the input planar entity.</summary>
  /// <param name="PlanarEntity">
  ///     <summary>Input object that defines the planar object the sketch is to be built on. Valid input for this argument includes planar faces and work planes.</summary>
  /// </param>
  /// <param name="UseFaceEdges">
  ///     <summary>Optional input Boolean that specifies if sketch geometry should automatically be created for all of the edges of the input face. This is the behavior when creating a sketch interactively in Autodesk Inventor. This argument is ignored in the case when PlanarEntity is a work plane. The default value of False specifies that no sketch geometry should automatically be created from the face edges.</summary>
  /// </param>
  /// <returns />
  [DispId(83895297)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PlanarSketch Add([MarshalAs(UnmanagedType.IDispatch), In] object PlanarEntity, [In] bool UseFaceEdges = false);

  /// <summary>Method that creates a new sketch based on the input planar entity and orientation information.</summary>
  /// <param name="PlanarEntity">
  ///     <summary>Input object that defines the planar object the sketch is to be built on. Valid input for this argument includes planar faces and work planes.</summary>
  /// </param>
  /// <param name="AxisEntity">
  ///     <summary>Input object that defines the X or Y axis of the sketch plane (the AxisIsX argument defines which). Valid input includes linear edges, sketch lines from another sketch, and work axes.</summary>
  /// </param>
  /// <param name="NaturalAxisDirection">
  ///     <summary>Input Boolean that defines if the sketch plane X or Y axis is in the same direction as that defined by the input axis entity. True indicates the axis direction is in the same direction as that of the input entity.</summary>
  /// </param>
  /// <param name="AxisIsX">
  ///     <summary>Input Boolean that specifies if the axis entity defines the X or Y axis. True indicates the axis defines the X-axis.</summary>
  /// </param>
  /// <param name="Origin">
  ///     <summary>Input object that defines the origin of the sketch plane. Valid input is a vertex, work point, or a sketch point from another sketch.</summary>
  /// </param>
  /// <param name="UseFaceEdges">
  ///     <summary>Optional input Boolean that specifies if sketch geometry should automatically be created for all of the edges of the input face. This is the behavior when creating a sketch interactively in Autodesk Inventor. This argument is ignored in the case when PlanarEntity is a work plane. The default value of False specifies that no sketch geometry should automatically be created from the face edges.</summary>
  /// </param>
  /// <returns />
  [DispId(83895298)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PlanarSketch AddWithOrientation(
    [MarshalAs(UnmanagedType.IDispatch), In] object PlanarEntity,
    [MarshalAs(UnmanagedType.IDispatch), In] object AxisEntity,
    [In] bool NaturalAxisDirection,
    [In] bool AxisIsX,
    [MarshalAs(UnmanagedType.IDispatch), In] object Origin,
    [In] bool UseFaceEdges = false);
}
