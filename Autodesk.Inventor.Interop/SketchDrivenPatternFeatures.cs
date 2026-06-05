// Decompiled with JetBrains decompiler
// Type: Inventor.SketchDrivenPatternFeatures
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

/// <summary>Part Sketch Driven Pattern Features Collection Object.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("DC6DA623-B4F1-4185-B954-92F92F3C8E21")]
[ComImport]
public interface SketchDrivenPatternFeatures : IEnumerable
{
  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  SketchDrivenPatternFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new sketch driven pattern feature.&amp;nbsp;The new SketchDrivenPatternFeature object is returned.</summary>
  /// <param name="Definition">
  ///     <summary>Input SketchDrivenPatternDefinition objet that defines the  SketchDrivenPatternFeature you want to create.</summary>
  /// </param>
  /// <returns />
  [DispId(84051969)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchDrivenPatternFeature Add([MarshalAs(UnmanagedType.Interface), In] SketchDrivenPatternDefinition Definition);

  /// <summary>Method that creates a new sketch driven pattern feature definition.</summary>
  /// <param name="ParentFeatures">
  ///     <summary>Input ObjectCollection object that contains the features to be patterned.  The collection could contain the various part features, sheet metal features, work planes, work axes, work points, or a SurfaceBody. If a SurfaceBody is supplied, the only other objects that can be in the collection are work features and surface part features.</summary>
  /// </param>
  /// <param name="Sketch">
  ///     <summary>Input PlanarSketch or Sketch3D object that contains the sketch points to locate the pattern occurrences.</summary>
  /// </param>
  /// <param name="BasePoint">
  ///     <summary>Optional input object that indicates the position of base point.  This can be a SketchPoint, SketchPoint3D, WorkPoint, or GeometryIntent that indicates a point on geometry. If a GeometryIntent is provided, you can specify the mid-point of sketch line,  start/end/mid-point of a linear edge, the center of a circular/elliptical edge, planar face center, the start/mid/end point of the axis of a cylindrical/conical face, or the center of torus/spherical face.</summary>
  /// </param>
  /// <param name="ReferenceFaces">
  ///     <summary>Optional input FaceCollection that specifies the reference faces.</summary>
  /// </param>
  /// <returns />
  [DispId(84051970)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchDrivenPatternDefinition CreateDefinition(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection ParentFeatures,
    [MarshalAs(UnmanagedType.IDispatch), In] object Sketch,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BasePoint,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ReferenceFaces);
}
