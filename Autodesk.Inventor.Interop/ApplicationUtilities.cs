// Decompiled with JetBrains decompiler
// Type: Inventor.ApplicationUtilities
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>ApplicationUtilities Object.</summary>
[Guid("DB93184E-4A45-4C38-96B4-42051502413D")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ApplicationUtilities
{
  /// <summary>Method that creates a MoldDefinition object that can be used for analyzing and creating core/cavity geometry.</summary>
  /// <param name="PartBody">
  ///     <summary />
  /// </param>
  /// <param name="WorkpieceBody">
  ///     <summary />
  /// </param>
  /// <param name="RunoffSurfaces">
  ///     <summary />
  /// </param>
  /// <param name="PullDirection">
  ///     <summary />
  /// </param>
  /// <param name="Tolerance">
  ///     <summary />
  /// </param>
  /// <param name="HolePatches">
  ///     <summary />
  /// </param>
  /// <param name="Inserts">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50434561)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MoldDefinition CreateMoldDefinition(
    [MarshalAs(UnmanagedType.Interface), In] SurfaceBody PartBody,
    [MarshalAs(UnmanagedType.Interface), In] SurfaceBody WorkpieceBody,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection RunoffSurfaces,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector PullDirection,
    [In] double Tolerance = 0.0010000000474974513,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object HolePatches,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Inserts);

  /// <summary>Modifies a surface body by removing the specified holes have been removed.</summary>
  /// <param name="HoleEdges">
  ///     <summary />
  /// </param>
  /// <param name="PatchSpecifiedHoles">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50434562)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CreateHolePatch([MarshalAs(UnmanagedType.Interface), In] EdgeCollection HoleEdges, [In] bool PatchSpecifiedHoles);

  /// <summary>Creates a new body that represents the patch of the defined hole.</summary>
  /// <param name="EdgeUseLoop">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50434563)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SurfaceBody CreateHolePatch2([MarshalAs(UnmanagedType.Interface), In] ObjectCollection EdgeUseLoop);

  /// <summary>Creates a new body that represents the patch of the defined hole.</summary>
  /// <param name="Edge">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50434564)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SurfaceBody CreateHolePatch3([MarshalAs(UnmanagedType.Interface), In] Edge Edge);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50434565)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RunoffSurfaceDefinition CreateRunoffSurfaceDefinition([MarshalAs(UnmanagedType.Interface), In] Box RangeBox);

  [DispId(50434566)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExportMoldCoolingAnalysisData(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection MoldBlocks,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection BlockAttributes,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection CoolingCurves,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection CoolingAttributes,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection RunnerCurves,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection RunnerAttributes,
    [MarshalAs(UnmanagedType.BStr), In] string FileName);
}
