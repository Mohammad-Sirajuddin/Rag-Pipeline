// Decompiled with JetBrains decompiler
// Type: Inventor.AngularModelDimensionProxy
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>AngularModelDimensionProxy Object.</summary>
[Guid("95137870-2785-4E40-BE13-1D23D6CDF348")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface AngularModelDimensionProxy
{
  [DispId(84020238)]
  Inventor.Application _Application { [DispId(84020238), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the parent component definition of the object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ComponentDefinition Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that generates and returns the reference key for this entity.</summary>
  /// <param name="ReferenceKey">
  ///     <summary>Input/output array of Bytes that contains the reference key.</summary>
  /// </param>
  /// <param name="KeyContext">
  ///     <summary>Input Long that specifies the key context. The key context must be supplied when working with any B-Rep entities (and SurfaceBody, FaceShell, Face, Edge, EdgeUse and Vertex objects). A key context is created using the CreateKeyContext method of the ReferenceKeyManager object. For all other object types, the key context argument is not used and is ignored if provided.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706454)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetReferenceKey([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] ReferenceKey, [In] int KeyContext = 0);

  /// <summary>Method that deletes the ModelDimension.</summary>
  /// <returns />
  [DispId(84020225)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Method that returns simple linear geometry that represents the display geometry of the annotation.&amp;nbsp;The result is returned as groups of connected lines (polylines).&amp;nbsp;Groups can optionally be filled with internal voids.</summary>
  /// <param name="Camera">
  ///     <summary>Input Camera object that specifies the view orientation. This can either be a transient Camera object or that got from View object etc.. And the camera properties can be changed but not applied.</summary>
  /// </param>
  /// <param name="GroupCount">
  ///     <summary>Output Long that indicates the number of groups.  A group is a set of related polylines where there can be one outer and multiple inner polylines.  Groups can optionally also be filled.</summary>
  /// </param>
  /// <param name="PolylinesPerGroup">
  ///                 <summary>Output array of Longs that indicates the number of polylines in each of the groups.  The array size will be GroupCount where each value of this array indicates the number of polylines within each group.
  /// When reading the polylines within a group, the first polyline is the outer polyline and any additional closed polylines represent internal voids if the group is filled.</summary>
  ///             </param>
  /// <param name="FilledGroups">
  ///     <summary>Output array of Booleans that indicates which groups are filled.  A value of True indicates the corresponding group is filled.  The array size will be GroupCount.  If a group is filled, the first polyline in the group defines the outer loop.  Any other polylines for that group represent internal loops and voids in the fill.</summary>
  /// </param>
  /// <param name="PolylineCount">
  ///     <summary>Output Long that indicates the total number of polylines.</summary>
  /// </param>
  /// <param name="PolylineLengths">
  ///     <summary>Output array of Longs that indicates the number of vertices used in each polyline.</summary>
  /// </param>
  /// <param name="VertexCount">
  ///     <summary>Output Long that indicates the total number of vertices.</summary>
  /// </param>
  /// <param name="VertexCoordinates">
  ///     <summary>Output array of Doubles that contains the coordinates.</summary>
  /// </param>
  /// <returns />
  [DispId(84020226)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetDisplayGeometry(
    [MarshalAs(UnmanagedType.Interface), In] Camera Camera,
    out int GroupCount,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4)] out int[] PolylinesPerGroup,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BOOL)] out bool[] FilledGroups,
    out int PolylineCount,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4)] out int[] PolylineLengths,
    out int VertexCount,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] VertexCoordinates);

  /// <summary>Property that returns an enum indicating the current state of the object.</summary>
  [DispId(84020228)]
  HealthStatusEnum HealthStatus { [DispId(84020228), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the visibility of the annotation.</summary>
  [DispId(84020229)]
  bool Visible { [DispId(84020229), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84020229), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Returns facets’ coordinates of the filled areas of the annotation.</summary>
  /// <param name="Camera">
  ///     <summary>Input Camera object that specifies the view orientation. This can either be a transient Camera object or that got from View object etc.. And the camera properties can be changed but not applied.</summary>
  /// </param>
  /// <param name="TextVertexCount">
  ///     <summary>Output Long value that indicates vertex count of filled texts.</summary>
  /// </param>
  /// <param name="TextFacetCount">
  ///     <summary>Output Long value that indicates facet count of filled texts.</summary>
  /// </param>
  /// <param name="TextVertexCoordinates">
  ///     <summary>Output array of Doubles that indicates the vertices coordinates of the filled texts. The array is a single dimension array containing sequential x, y, z values.</summary>
  /// </param>
  /// <param name="TextVertexIndices">
  ///     <summary>Output array of Longs that are used as index values to index into the filled text vertex coordinate list. The first coordinate in the vertex coordinate list is index 1. Using vertex indices allows vertex coordinates to be reused by more than one triangle, thus reducing the overall resources required to define the entire mesh.</summary>
  /// </param>
  /// <param name="SymbolVertexCount">
  ///     <summary>Output Long value that indicates vertex count of filled symbols.</summary>
  /// </param>
  /// <param name="SymbolFacetCount">
  ///     <summary>Output Long value that indicates facet count of filled symbols.</summary>
  /// </param>
  /// <param name="SymbolVertexCoordinates">
  ///     <summary>Output array of Doubles that indicates the vertices coordinates of the filled symbols. The array is a single dimension array containing sequential x, y, z values.</summary>
  /// </param>
  /// <param name="SymbolVertexIndices">
  ///     <summary>Output array of Longs that are used as index values to index into the filled symbol vertex coordinate list. The first coordinate in the vertex coordinate list is index 1. Using vertex indices allows vertex coordinates to be reused by more than one triangle, thus reducing the overall resources required to define the entire mesh.</summary>
  /// </param>
  /// <returns />
  [DispId(84020230)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetFilledAreaFacetsInfo(
    [MarshalAs(UnmanagedType.Interface), In] Camera Camera,
    out int TextVertexCount,
    out int TextFacetCount,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] TextVertexCoordinates,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4)] out int[] TextVertexIndices,
    out int SymbolVertexCount,
    out int SymbolFacetCount,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] SymbolVertexCoordinates,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4)] out int[] SymbolVertexIndices);

  /// <summary>Read-write property that gets and sets the name of the annotation.</summary>
  [DispId(84020227)]
  string Name { [DispId(84020227), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(84020227), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Returns whether this annotation is a member of a ModelCompositeAnnotation.</summary>
  [DispId(84020231)]
  bool IsMemberOfCompositeAnnotation { [DispId(84020231), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the ModelCompositeAnnotation object if this annotation is a member of it. This returns Nothing if the IsMemberOfCompositeAnnotation returns False.</summary>
  [DispId(84020232)]
  ModelCompositeAnnotation CompositeAnnotation { [DispId(84020232), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns whether this annotation is owned by a ModelToleranceFeature.</summary>
  [DispId(84020233)]
  bool IsOwnedByToleranceFeature { [DispId(84020233), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the owning ModelToleranceFeature object.</summary>
  [DispId(84020234)]
  ModelToleranceFeature OwnedByToleranceFeature { [DispId(84020234), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the top ModelToleranceFeature object.</summary>
  [DispId(84020235)]
  ModelToleranceFeature TopToleranceFeature { [DispId(84020235), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the internal name (GUID) of the model annotation.</summary>
  [DispId(84020236)]
  string InternalName { [DispId(84020236), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(84020237)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GenerateInternalName([MarshalAs(UnmanagedType.Struct), In] object Context, [MarshalAs(UnmanagedType.Struct), In, Optional] object InternalName);

  /// <summary>Read-write property that gets and sets the definition associated with this dimension.&amp;nbsp;When reading this property, the definition returned remains associated to the dimension and any changes made to the definition will be immediately reflected in the dimension.</summary>
  [DispId(84020737)]
  ModelDimensionDefinition Definition { [DispId(84020737), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84020737), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-only property that gets the dimension value as defined in the model.</summary>
  [DispId(84020738)]
  double ModelValue { [DispId(84020738), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the first extension line of the dimension. This property may return Nothing in cases where there are no extension lines.</summary>
  [DispId(84022785)]
  LineSegment ExtensionLineOne { [DispId(84022785), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the second extension line of the dimension. This property may return Nothing in cases where there are no extension lines.</summary>
  [DispId(84022787)]
  LineSegment ExtensionLineTwo { [DispId(84022787), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that centers the dimension text on the dimension line.</summary>
  /// <returns />
  [DispId(84022795)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CenterText();

  /// <summary>Gets the object in the context of the definition instead of the containing assembly.</summary>
  [DispId(67114033)]
  AngularModelDimension NativeObject { [DispId(67114033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ComponentOccurrence that the native object is being referenced through. The returned occurrence is the containing occurrence.</summary>
  [DispId(67114035)]
  ComponentOccurrence ContainingOccurrence { [DispId(67114035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
