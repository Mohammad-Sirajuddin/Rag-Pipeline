// Decompiled with JetBrains decompiler
// Type: Inventor.RunoffSurfaceDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>This object represents a runoff surface definition.</summary>
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("6D78B55D-0148-442F-9EF5-E00611FCD8FF")]
[ComImport]
public interface RunoffSurfaceDefinition
{
  /// <summary>Method that adds an extrusion type of runoff surface to this runoff surface definition.</summary>
  /// <param name="EdgeUses">
  ///     <summary>Input ObjectCollection of EdgeUse objects that define the curve(s) to use to create the runoff extrusion. The object collection can contain one or more EdgeUse objects.</summary>
  /// </param>
  /// <param name="Direction">
  ///     <summary>Input UnitVector that defines the direction of the extrusion. The length of the extrusion is defined by the range box associated with the RunoffSurfaceDefinition.</summary>
  /// </param>
  /// <returns />
  [DispId(50417665)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  int AddExtrusionPiece([MarshalAs(UnmanagedType.Interface), In] ObjectCollection EdgeUses, [MarshalAs(UnmanagedType.Interface), In] UnitVector Direction);

  /// <summary>Method that adds an extrusion type of runoff surface to this runoff surface definition.</summary>
  /// <param name="EdgeUse">
  ///     <summary>Input EdgeUse object that defines the curve to use to create the radiate runoff piece.</summary>
  /// </param>
  /// <param name="RulingPoints">
  ///     <summary>Input ObjectCollection of Point objects. These are points along the input edge where you want to define a ruling condition. For each point in this collection there must be a matching vector supplied in the RulingVectors argument.</summary>
  /// </param>
  /// <param name="RulingVectors">
  ///     <summary>Input ObjectCollection of UnitVector objects. These are vectors that define the radiate direction. These vectors match up with the ruling points to define a position along the curve and a direction for the ruling. This collection must contain the same number of vectors as there are points in the ObjectCollection supplied for the RulingPoints argument.</summary>
  /// </param>
  /// <returns />
  [DispId(50417666)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  int AddRadiatePiece(
    [MarshalAs(UnmanagedType.IDispatch), In] object EdgeUse,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection RulingPoints,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection RulingVectors);

  /// <summary>Method that creates a runoff piece by extending the face attached to the input EdgeUse object.</summary>
  /// <param name="EdgeUse">
  ///     <summary>Input EdgeUse object that defines the surface to extend.</summary>
  /// </param>
  /// <returns />
  [DispId(50417670)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  int AddSurfaceExtensionPiece([MarshalAs(UnmanagedType.IDispatch), In] object EdgeUse);

  /// <summary>Method that adds a planar patch to fill in a corner of the runoff surface.</summary>
  /// <param name="Corner">
  ///     <summary>Input Vertex object that defines the corner of the open area of the runoff surface that you want to generate a patch to fill.</summary>
  /// </param>
  /// <param name="StartVector">
  ///     <summary>Input UnitVector that defines the start edge of the corner patch.</summary>
  /// </param>
  /// <param name="EndVector">
  ///     <summary>Input UnitVector that defines the end edge of the corner patch.</summary>
  /// </param>
  /// <returns />
  [DispId(50417667)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  int AddCornerPiece([MarshalAs(UnmanagedType.Interface), In] Vertex Corner, [MarshalAs(UnmanagedType.Interface), In] UnitVector StartVector, [MarshalAs(UnmanagedType.Interface), In] UnitVector EndVector);

  /// <summary>Method that creates the runoff surface for a single piece of the runoff definition.</summary>
  /// <param name="Index">
  ///     <summary>Input Long that specifies the index of the runoff piece you want to create. This is the index that was returned by the call to the AddExtrusionPiece, AddRadiatePiece, AddSurfaceExtensionPiece, or AddCornerPiece method.</summary>
  /// </param>
  /// <returns />
  [DispId(50417668)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SurfaceBody CreateSingleRunoffPiece([In] int Index);

  /// <summary>Method that creates the runoff surface for all of the pieces defined in the RunoffSurfaceDefinition object.</summary>
  /// <returns />
  [DispId(50417669)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SurfaceBody CreateRunoff();

  /// <summary>Adds a runoff surface by tangentially extending the face attached to the input EdgeUse object.&amp;nbsp;This method returns the index identifying this piece of the runoff.</summary>
  /// <param name="EdgeUses">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50417671)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  int AddTangentExtensionPiece([MarshalAs(UnmanagedType.Interface), In] ObjectCollection EdgeUses);
}
