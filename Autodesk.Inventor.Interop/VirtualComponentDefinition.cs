// Decompiled with JetBrains decompiler
// Type: Inventor.VirtualComponentDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>This object derives from the ComponentDefinition object. It represents a ComponentDefinition that exists solely for the BOM.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("D4652AC1-D4B9-4D65-8C2B-942D74411B1C")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface VirtualComponentDefinition
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns all of the result SurfaceBody objects contained within this ComponentDefinition.</summary>
  [DispId(67113265)]
  SurfaceBodies SurfaceBodies { [DispId(67113265), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the collection object.</summary>
  [DispId(67113268)]
  ComponentOccurrences Occurrences { [DispId(67113268), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the containing Document object.</summary>
  [DispId(67113270)]
  object Document { [DispId(67113270), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the object that directly deals with I/O to and from a storage-medium, including Streams(IStream).</summary>
  [DispId(67113273)]
  DataIO DataIO { [DispId(67113273), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ClientGraphicsCollection object.</summary>
  [DispId(67113280)]
  ClientGraphicsCollection ClientGraphicsCollection { [DispId(67113280), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a string that can be used to determine if the document has been modified. This version string is changed every time the assembly is modified. By saving a previous version string, you can compare the current version string to see if the assembly has been modified.</summary>
  [DispId(67113281)]
  string ModelGeometryVersion { [DispId(67113281), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets how the component is used/viewed in a BOM.</summary>
  [DispId(67113282)]
  BOMStructureEnum BOMStructure { [DispId(67113282), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67113282), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the BOMQuantity object.</summary>
  [DispId(67113283)]
  BOMQuantity BOMQuantity { [DispId(67113283), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a Box object which contains the opposing points of a rectangular box that is guaranteed to enclose this object.</summary>
  [DispId(67113285)]
  Box RangeBox { [DispId(67113285), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets a bounding box that tightly encloses all the solid and surface bodies under the ComponentDefinition.</summary>
  [DispId(67113288)]
  Box PreciseRangeBox { [DispId(67113288), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the oriented minimum range box for this object.</summary>
  [DispId(67113289)]
  OrientedBox OrientedMinimumRangeBox { [DispId(67113289), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(67113286)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectsEnumerator FindUsingPoint(
    [MarshalAs(UnmanagedType.Interface), In] Point Point,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4), In] ref SelectionFilterEnum[] ObjectTypes,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ProximityTolerance,
    [In] bool VisibleObjectsOnly = true);

  [DispId(67113269)]
  ComponentDefinitionReferences ImmediateReferencedDefinitions { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(67113269), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(67113284)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _InvalidateSketchNodes();

  [DispId(67113287)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectsEnumerator FindUsingVector(
    [MarshalAs(UnmanagedType.Interface), In] Point OriginPoint,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector Direction,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4), In] ref SelectionFilterEnum[] ObjectTypes,
    [In] bool UseCylinder = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ProximityTolerance,
    [In] bool VisibleObjectsOnly = true,
    [MarshalAs(UnmanagedType.Struct), Optional] out object LocationPoints);

  /// <summary>Method that gets the unused sketches and work features.</summary>
  /// <param name="UnusedGeometries">
  ///     <summary>Output ObjectCollection object the includes the unused sketches and work features.</summary>
  /// </param>
  /// <returns />
  [DispId(67113296)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetUnusedGeometries([MarshalAs(UnmanagedType.Interface)] out ObjectCollection UnusedGeometries);

  /// <summary>Method that purges unused sketches and work features.</summary>
  /// <param name="UnusedGeometries">
  ///     <summary>Optional input ObjectCollection that including the sketches and work features to purge. The unused sketches and work features can be retrieved using GetUnusedGeometries method. If this is not provided then all unused sketches and work features will be purged.</summary>
  /// </param>
  /// <returns />
  [DispId(67113297)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PurgeUnusedGeometries([MarshalAs(UnmanagedType.Struct), In, Optional] object UnusedGeometries);

  /// <summary>Gets and sets the name of the virtual component.</summary>
  [DispId(100675073)]
  string DisplayName { [DispId(100675073), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(100675073), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that gets the PropertySets object associated with the virtual component.</summary>
  [DispId(100675074)]
  PropertySets PropertySets { [DispId(100675074), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100675075)]
  string _PropertySetsId { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(100675075), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(100675076)]
  Material Material { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(100675076), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(100675076), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the material for the VirtualComponentDefinition.</summary>
  [DispId(100675077)]
  Asset ActiveMaterial { [DispId(100675077), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(100675077), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }
}
