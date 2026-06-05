// Decompiled with JetBrains decompiler
// Type: Inventor.Wire
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>A Wire object represents a set of 3D curves.  They are used in several different areas within the Inventor API.  The bend and fold lines on the 3D flattened model of a sheet metal part are returned as a Wire object.  It is also used to define 3D curves that are used as input when using some of the functions to create transient B-Rep bodies.</summary>
[Guid("A267D26D-EA7D-444F-8D54-7316BF10DD96")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[DefaultMember("Type")]
[ComImport]
public interface Wire
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  SurfaceBody Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the EdgeUses collection object associated with this Wire.</summary>
  [DispId(67131394)]
  EdgeUses EdgeUses { [DispId(67131394), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the &lt;link Inventor::Edges, Edges&gt; referenced by this Wire.</summary>
  [DispId(67131393)]
  Edges Edges { [DispId(67131393), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that indicates if this wire is planar or not.</summary>
  [DispId(67131395)]
  bool IsPlanar { [DispId(67131395), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that computes the offset for a planar wire.&amp;nbsp;A SurfaceBody containing the resulting Wire object(s) is returned.&amp;nbsp;It’s possible that the offset result of a single wire can result in multiple wires.</summary>
  /// <param name="Normal">
  ///     <summary>Input UnitVector object that defines the normal of the wire.  This vector must be normal to the plane of the wire and is used to specify the positive side of the plane.  This is used to determine the side to offset the curves to.  A positive offset distance is in the direction of the cross product (wire_tangent x wire_plane_normal). A negative offset is in the opposite direction.</summary>
  /// </param>
  /// <param name="Distance">
  ///     <summary>Input double in centimeters that specifies the offset distance of the new wire.  See the description for the Normal argument to see how a positive or negative value for the distance specifies the direction of the offset.</summary>
  /// </param>
  /// <param name="CornerClosureType">
  ///                 <summary>Input enum value that defines how to close the external corners of the offset. The valid values are listed below:
  /// kCircularCornerClosure - Circular arcs are attached tangentially to the offset edges so that gaps are replaced by rounded corners. In the picture below, the original curves are black, the offset curves are green and the circular rounded corner is red.
  /// 
  /// kLinearCornerClosure - Linear extensions are attached tangentially to offset edges where there is a gap. The gap is closed where the extensions intersect, giving a sharp corner. In the picture below, the original curves are black, the offset curves are green and the linear extended corner is red.
  /// 
  /// kExtendCornerClosure - Offset edges are extended smoothly where there is a gap, with the extension depending on the curve type. The gap is closed where the extensions intersect, giving a sharp corner. This method may fall back to using linear extensions or circular arcs if there is a problem. </summary>
  ///             </param>
  /// <returns />
  [DispId(67131396)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Wires OffsetPlanarWire(
    [MarshalAs(UnmanagedType.Interface), In] UnitVector Normal,
    [In] double Distance,
    [In] OffsetCornerClosureTypeEnum CornerClosureType);
}
