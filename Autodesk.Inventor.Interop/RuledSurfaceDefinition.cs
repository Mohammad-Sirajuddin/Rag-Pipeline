// Decompiled with JetBrains decompiler
// Type: Inventor.RuledSurfaceDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The RuledSurfaceDefinition Object represents the definition for a RuledSurfaceFeature Object.</summary>
[DefaultMember("Type")]
[Guid("148406BE-AC67-4E05-B5E9-A427269D3A28")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface RuledSurfaceDefinition
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that creates a copy of this RuledSurfaceDefinition Object.&amp;nbsp;The new RuledSurfaceDefinition Object is independent of any RuledSurfaceFeature Object.</summary>
  /// <returns />
  [DispId(84050177)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RuledSurfaceDefinition Copy();

  /// <summary>Read-only property that returns the ruled surface type.</summary>
  [DispId(84050178)]
  RuledSurfaceTypeEnum RuledSurfaceType { [DispId(84050178), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets the the extend distance of the ruled surface.</summary>
  [DispId(84050179)]
  object Distance { [DispId(84050179), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(84050179), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Read-write property that gets and sets the draft angle of the ruled surface.</summary>
  [DispId(84050188)]
  object DraftAngle { [DispId(84050188), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(84050188), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Read-write property that gets and sets the generatrix curves base on which to create the ruled surface.</summary>
  [DispId(84050189)]
  object GeneratrixCurves { [DispId(84050189), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(84050189), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  /// <summary>Read-write property that gets and sets whether to flip the extend direction of the ruled surface.</summary>
  [DispId(84050181)]
  bool FlipExtendDirection { [DispId(84050181), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84050181), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that sets ruled surface to normal to face type.</summary>
  /// <param name="GeneratrixCurves">
  ///     <summary>Input RuledSurfaceEdgeFacePairs object containing the edges base on which to create the ruled surface. The edges should be connected end-to-end with each other.</summary>
  /// </param>
  /// <param name="Distance">
  ///     <summary>Input Variant that defines the length of the ruled surface.  This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="FlipExtendDirection">
  ///     <summary>Optional input Boolean that specifies whether flip the extend direction or not.</summary>
  /// </param>
  /// <returns />
  [DispId(84050184)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToNormal(
    [MarshalAs(UnmanagedType.Interface), In] RuledSurfaceEdgeFacePairs GeneratrixCurves,
    [MarshalAs(UnmanagedType.Struct), In] object Distance,
    [In] bool FlipExtendDirection = false);

  /// <summary>Method that sets ruled surface to tangent to face type.</summary>
  /// <param name="GeneratrixCurves">
  ///     <summary>Input RuledSurfaceEdgeFacePairs object containing the edges base on which to create the ruled surface. The edges should be connected end-to-end with each other.</summary>
  /// </param>
  /// <param name="Distance">
  ///     <summary>Input Variant that defines the length of the ruled surface.  This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="FlipExtendDirection">
  ///     <summary>Optional input Boolean that specifies whether flip the extend direction or not.</summary>
  /// </param>
  /// <returns />
  [DispId(84050185)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToTangent(
    [MarshalAs(UnmanagedType.Interface), In] RuledSurfaceEdgeFacePairs GeneratrixCurves,
    [MarshalAs(UnmanagedType.Struct), In] object Distance,
    [In] bool FlipExtendDirection = false);

  /// <summary>Method that sets ruled surface to sweep type.</summary>
  /// <param name="GeneratrixCurves">
  ///     <summary>Input RuledSurfaceEdgeFacePairs object containing edge face pairs that the edges are connected end-to-end with each other, or Path object containing the 2D/3D sketch curves.</summary>
  /// </param>
  /// <param name="Distance">
  ///     <summary>Input Variant that defines the length of the ruled surface.  This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="Vector">
  ///                 <summary>Input object that defines the extend direction of ruled surface.
  /// Valid inputs are Edge, Face, WorkAxis, WorkPlane, SketchLine, and SketchLine3D.</summary>
  ///             </param>
  /// <param name="FlipExtendDirection">
  ///     <summary>Optional input Boolean that specifies whether flip the extend direction or not.</summary>
  /// </param>
  /// <returns />
  [DispId(84050186)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToSweep(
    [MarshalAs(UnmanagedType.IDispatch), In] object GeneratrixCurves,
    [MarshalAs(UnmanagedType.Struct), In] object Distance,
    [MarshalAs(UnmanagedType.IDispatch), In] object Vector,
    [In] bool FlipExtendDirection = false);

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  RuledSurfaceFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets the extend direction of the ruled surface.</summary>
  [DispId(84050187)]
  object Vector { [DispId(84050187), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(84050187), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
