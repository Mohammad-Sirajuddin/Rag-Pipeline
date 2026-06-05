// Decompiled with JetBrains decompiler
// Type: Inventor.LoftFeatures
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

/// <summary>The LoftFeatures collection object provides access to existing loft features and supports the ability to create new loft features.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("24A0170B-C253-4A3C-9639-5DE9818A8F31")]
[ComImport]
public interface LoftFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  LoftFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new MapPointCurves object. You then use functionality provided by the resulting MapPointCurves object to define the specific point mapping.</summary>
  /// <param name="Sections">
  ///     <summary>Input ObjectCollection that contains the sections for the loft. The sections provided for input must be the same sections that will be used as input for the LoftFeatures.Add method.</summary>
  /// </param>
  /// <returns />
  [DispId(83912962)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MapPointCurves CreateMapCurves([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Sections);

  [DispId(83912961)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  LoftFeature _Add(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection Sections,
    [In] PartFeatureOperationEnum Operation,
    [In] LoftConditionEnum StartSectionCondition = LoftConditionEnum.kFreeLoftCondition,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object StartSectionImpact,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object StartSectionAngle,
    [In] LoftConditionEnum EndSectionCondition = LoftConditionEnum.kFreeLoftCondition,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object EndSectionImpact,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object EndSectionAngle,
    [In] bool Closed = false,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Rails,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object MapPointCurves);

  /// <summary>Method that creates a new loft.</summary>
  /// <param name="Definition">
  ///     <summary>Input LoftDefinition object that defines the input definition for the loft. The LoftDefinition object can be created using the CreateLoftDefinition method of the LoftFeatures object. The LoftDefinition object defines the following input data for creating the loft feature: the loft sections, the boundary conditions for the starting and ending sections, a centerline or rails with any applicable boundary conditions, the mapping between the sections, an option to indicate whether the loft should be closed or not and an option to indicate whether tangent faces should be merged or not.</summary>
  /// </param>
  /// <returns />
  [DispId(83912963)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  LoftFeature Add([MarshalAs(UnmanagedType.Interface), In] LoftDefinition Definition);

  /// <summary>Method that creates a LoftDefinition object that defines the input definition for a loft feature.</summary>
  /// <param name="Sections">
  ///     <summary>Input ObjectCollection that contains the sections for the loft. Valid objects for sections are Profile, Profile3D, EdgeLoop, EdgeCollection, SketchPoint, SketchPoint3D, WorkPoint and Vertex objects. If a point (SketchPoint, SketchPoint3D, WorkPoint or Vertex object) is used, it must be either the first section or the last section and there must be at least one other intermediate section which is not a point. If an EdgeCollection object is used it may contain either a single edge or a set of tangentially connected edges. The order of the sections within the ObjectCollection defines the fit order of the loft through the sections. The sections must be either all open or all closed; you cannot mix open and closed sections.</summary>
  /// </param>
  /// <param name="Operation">
  ///     <summary>Input constant that indicates the type of operation to perform. Valid input is kJoinOperation, kCutOperation, kIntersectOperation or kSurfaceOperation.</summary>
  /// </param>
  /// <returns />
  [DispId(83912964)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  LoftDefinition CreateLoftDefinition([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Sections, [In] PartFeatureOperationEnum Operation);
}
