// Decompiled with JetBrains decompiler
// Type: Inventor.SculptFeatures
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

/// <summary>The SculptFeatures collection object provides access to all of the SculptFeature objects in a part component definition and provides methods to create additional SculptFeatures.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("EAADC3AE-D599-495E-A56C-FA79AE3E8848")]
[ComImport]
public interface SculptFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  SculptFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that specifies the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83970049)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SculptFeature _Add([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Surfaces, [In] bool FillOperation);

  /// <summary>Method that creates a new SculptSurface object. The new SculptSurface is returned.</summary>
  /// <param name="Surface">
  ///     <summary>Object that defines a boundary surface for the sculpt feature. Valid input objects for the surface are WorkSurface and WorkPlane.</summary>
  /// </param>
  /// <param name="Direction">
  ///     <summary>Optional input constant that specifies the sculpt direction for the surface specified by the Surface argument. The direction specifies the side of the surface that should be used when creating the sculpt feature. Valid input is kPositiveExtentDirection, kNegativeExtentDirection or kSymmetricExtentDirection. If no value is specified, then kPositiveExtentDirection will be assumed for the direction.</summary>
  /// </param>
  /// <returns />
  [DispId(83970050)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SculptSurface CreateSculptSurface([MarshalAs(UnmanagedType.IDispatch), In] object Surface, [In] PartFeatureExtentDirectionEnum Direction = PartFeatureExtentDirectionEnum.kPositiveExtentDirection);

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new SculptFeature. If the sculpt feature is created successfully, a SculptFeature object corresponding to the newly created sculpt feature is returned from this method.</summary>
  /// <param name="Surfaces">
  ///     <summary>ObjectCollection that contains SculptSurface objects that represent the set of surfaces and the corresponding directions that are required to create the sculpt feature. The CreateSculptSurface method should be used to create each of the SculptSurface objects which should then be added to an ObjectCollection. The ObjectCollection that contains these SculptSurface objects can be created using the CreateObjectCollection method of the TransientObjects object. The ObjectCollection should contain only SculptSurface objects, if the collection contains other types of objects, then the creation of the sculpt feature will fail.</summary>
  /// </param>
  /// <param name="Operation">
  ///                 <summary>Input PartFeatureOperationEnum that specifies the operation type (kJoinOperation, kCutOperation and kNewBodyOperation).
  /// If kJoinOperation is specified, then the fill operation will be performed to add material. If kCutOperation is specified, then the drain operation will be performed to remove material.  If kCutOperation is specified, then the part model should contain solid material that can be removed. Specifying kNewBodyOperation will result in creation of a new body.</summary>
  ///             </param>
  /// <param name="AffectedBody">
  ///     <summary>Optional input SurfaceBody object that specifies the body that should be affected by this sculpt operation.  Applies only if kJoinOperation or kCutOperation is specified as the operation type.  If not specified, a default body is used.</summary>
  /// </param>
  /// <returns />
  [DispId(83970051)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SculptFeature Add(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection Surfaces,
    [In] PartFeatureOperationEnum Operation,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object AffectedBody);
}
