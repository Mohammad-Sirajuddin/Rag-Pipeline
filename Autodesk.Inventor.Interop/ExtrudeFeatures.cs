// Decompiled with JetBrains decompiler
// Type: Inventor.ExtrudeFeatures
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

/// <summary>The ExtrudeFeatures collection object provides access to all of the ExtrudeFeature object in a part component definition and provides methods to create additional ExtrudeFeatures.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("F05DFBBD-F824-48A1-8272-A62F1A524F42")]
[ComImport]
public interface ExtrudeFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  ExtrudeFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [DispId(83910913)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ExtrudeFeature AddByDistanceExtent(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [MarshalAs(UnmanagedType.Struct), In] object Distance,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [In] PartFeatureOperationEnum Operation,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TaperAngle);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83910914)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ExtrudeFeature AddByToFaceExtent(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [MarshalAs(UnmanagedType.IDispatch), In] object ToFace,
    [In] bool ExtendToFace,
    [In] PartFeatureOperationEnum Operation,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TaperAngle);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83910919)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ExtrudeFeature AddByToExtent(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [MarshalAs(UnmanagedType.IDispatch), In] object ToEntity,
    [In] PartFeatureOperationEnum Operation,
    [In] bool ExtendToFace = false,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TaperAngle);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83910915)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ExtrudeFeature AddByFromToExtent(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [MarshalAs(UnmanagedType.IDispatch), In] object FromFace,
    [In] bool ExtendFromFace,
    [MarshalAs(UnmanagedType.IDispatch), In] object ToFace,
    [In] bool ExtendToFace,
    [In] PartFeatureOperationEnum Operation,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TaperAngle);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83910916)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ExtrudeFeature _AddByToNextExtent(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [In] PartFeatureOperationEnum Operation,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TaperAngle);

  [DispId(83910918)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ExtrudeFeature AddByToNextExtent(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [MarshalAs(UnmanagedType.Interface), In] SurfaceBody Terminator,
    [In] PartFeatureOperationEnum Operation,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TaperAngle);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83910917)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ExtrudeFeature AddByThroughAllExtent(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [In] PartFeatureOperationEnum Operation,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TaperAngle);

  /// <summary>Method that creates a new Extrude feature.</summary>
  /// <param name="Definition">
  ///     <summary>Input ExtrudeDefinition object that defines the extrude feature you want to create.  An ExtrudeDefinition object can be created using the ExtrudeFeatures.CreateExtrudeDefinition method.  It can also be obtained from an existing ExtrudeFeature object.</summary>
  /// </param>
  /// <returns />
  [DispId(83910920)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ExtrudeFeature Add([MarshalAs(UnmanagedType.Interface), In] ExtrudeDefinition Definition);

  /// <summary>Method that creates a new ExtrudeDefinition object.&amp;nbsp;The object created does not represent an extrude feature but instead is a representation of the information that defines an extrude feature.&amp;nbsp;You can use this object as input to the ExtrudeFeatures.Add method to create the actual feature.</summary>
  /// <param name="Profile">
  ///     <summary>Input Profile object that specifies the sketch profile to use for the extrude feature.</summary>
  /// </param>
  /// <param name="Operation">
  ///     <summary>Input that specifies the type of operation used to add the feature to the model.  Valid inputs are kNewBodyOperation, kJoinOperation, kCutOperation, kIntersectOperation and kSurfaceOperation.</summary>
  /// </param>
  /// <returns />
  [DispId(83910921)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ExtrudeDefinition CreateExtrudeDefinition([MarshalAs(UnmanagedType.Interface), In] Profile Profile, [In] PartFeatureOperationEnum Operation);
}
