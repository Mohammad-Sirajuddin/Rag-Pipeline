// Decompiled with JetBrains decompiler
// Type: Inventor.MirrorFeatures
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

/// <summary>The MirrorFeatures object provides access to all of the objects in a component definition and provides methods to create additional MirrorFeature objects.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("26C57F9F-A6AC-4FCD-BE7C-DAE2F0940E8E")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface MirrorFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  MirrorFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [DispId(83913473)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MirrorFeature _Add([MarshalAs(UnmanagedType.Interface), In] ObjectCollection ParentFeatures, [MarshalAs(UnmanagedType.IDispatch), In] object MirrorPlaneEntity, [In] bool AdjustToModel = false);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83913474)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MirrorFeature Add(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection ParentFeatures,
    [MarshalAs(UnmanagedType.IDispatch), In] object MirrorPlaneEntity,
    [In] bool RemoveOriginal = false,
    [In] PatternComputeTypeEnum ComputeType = PatternComputeTypeEnum.kOptimizedCompute);

  /// <summary>Method that creates a new mirror feature.</summary>
  /// <param name="Definition">
  ///     <summary>Input MirrorFeatureDefinition objet that defines the  MirrorFeature you want to create.</summary>
  /// </param>
  /// <returns />
  [DispId(83913475)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MirrorFeature AddByDefinition([MarshalAs(UnmanagedType.Interface), In] MirrorFeatureDefinition Definition);

  /// <summary>Method that creates a new MirrorFeatureDefinition object.</summary>
  /// <param name="ParentFeatures">
  ///     <summary>Input ObjectCollection object that contains the features or solids to be patterned. The collection could contain the various part features, sheet metal features, work planes, work axes, work points, or SurfaceBody objects. If SurfaceBody objects are supplied, the only other objects that can be in the collection are work planes, work axes, work points, and surface part features. Finish features such as fillets and chamfers may be included only if their parent feature is also included.</summary>
  /// </param>
  /// <param name="MirrorPlaneEntity">
  ///     <summary>Input planar entity that defines the mirror plane.  This can be either a planar face or a work plane.</summary>
  /// </param>
  /// <param name="ComputeType">
  ///                 <summary>Optional input enum that indicates the method of solution for the pattern.
  /// 
  /// &lt;P&gt;If specified as kOptimizedCompute, patterns are optimized for faster calculation.
  /// 
  /// &lt;P&gt;If kIdenticalCompute is specified, all occurrences in the pattern use an identical termination, regardless of where they intersect another feature.  Use this method to efficiently pattern large numbers of features when the feature being duplicated has a distance termination or terminates on a work plane.
  /// 
  /// &lt;P&gt;If kAdjustToModelCompute is specified, the termination of each occurrence is calculated individually.  Computation time can be lengthy for patterns with a large number of occurrences.  You must use this method if the parent feature terminates on a model face.</summary>
  ///             </param>
  /// <returns />
  [DispId(83913476)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MirrorFeatureDefinition CreateDefinition(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection ParentFeatures,
    [MarshalAs(UnmanagedType.IDispatch), In] object MirrorPlaneEntity,
    [In] PatternComputeTypeEnum ComputeType = PatternComputeTypeEnum.kOptimizedCompute);
}
