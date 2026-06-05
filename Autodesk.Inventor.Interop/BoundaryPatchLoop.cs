// Decompiled with JetBrains decompiler
// Type: Inventor.BoundaryPatchLoop
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The BoundaryPatchLoop object is used to define a boundary loop for a boundary patch feature.</summary>
[Guid("4DF199B9-D7C8-4770-9954-2EFF94867CEC")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface BoundaryPatchLoop
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that gets and sets the boundary path for a boundary patch loop.</summary>
  [DispId(83990017)]
  object BoundaryPath { [DispId(83990017), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(83990017), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  /// <summary>Method that gets the boundary condition for the specified boundary path loop entity.</summary>
  /// <param name="BoundaryPathEntity">
  ///     <summary>Input object that specifies the boundary path loop entity for which the boundary condition needs to be returned. If a boundary condition is not applicable to the boundary path entity, then this method will fail. The valid objects for the boundary path entity depend on the type of the boundary path object, i.e. the object returned by the BoundaryPath property. The following list shows the valid BoundaryPathEntity objects for the corresponding BoundaryPath object: * If BoundaryPath object is Profile3D, then the BoundaryPathEntity object can be one of the sketch 3D entities that constitute the Profile3D. * If BoundaryPath object is Path, then the BoundaryPathEntity object can be one of the sketch 2D or 3D entities that constitute the Path. * If BoundaryPath object is EdgeLoop, then the BoundaryPathEntity object can be one of the edges that constitute the EdgeLoop. * If BoundaryPath object is EdgeCollection, then the BoundaryPathEntity object can be one of the edges that belong to the EdgeCollection. * If BoundaryPath object is an ObjectCollection that contains SketchEntity, SketchEntity3D or Edge objects, then the BoundaryPathEntity object can be one of the entities that belong to the ObjectCollection.</summary>
  /// </param>
  /// <returns />
  [DispId(83990018)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  BoundaryPatchConditionEnum GetBoundaryCondition([MarshalAs(UnmanagedType.IDispatch), In] object BoundaryPathEntity);

  /// <summary>Method that sets the boundary condition for the specified boundary path loop entity.</summary>
  /// <param name="BoundaryPathEntity">
  ///                 <summary>Input object that specifies the boundary path loop entity to which the boundary condition needs to be applied. If a boundary condition is not applicable to the boundary path entity, then this method will fail. The valid objects for the boundary path entity depend on the type of the boundary path object, i.e. the object returned by the BoundaryPath property. The following table lists the valid BoundaryPathEntity objects for the corresponding BoundaryPath object:
  /// If BoundaryPath object is: Then, the BoundaryPathEntity object can be:
  /// Profile3D One of the sketch 3D entities that constitute the Profile3D
  /// Path One of the sketch 2D or 3D entities that constitute the Path
  /// EdgeLoop One of the edges that constitute the EdgeLoop
  /// EdgeCollection One of the edges that belong to the EdgeCollection
  /// ObjectCollection that contains SketchEntity, SketchEntity3D or Edge objects One of the entities that belong to the ObjectCollectionNote: If the boundary path object, i.e. the object returned by the BoundaryPath property is a Profile then the boundary condition does not apply. If the Profile object or one of the sketch 2D entities that constitute the profile is specified for the BoundaryPathEntity argument then, this method will fail.</summary>
  ///             </param>
  /// <param name="BoundaryPathCondition">
  ///     <summary>Input constant that specifies the type of boundary condition to apply. Valid input is one of the values in BoundaryPatchConditionEnum: kFreeBoundaryPatchCondition or kTangentBoundaryPatchCondition. If the specified condition cannot be applied to the boundary path entity, then this method will fail.</summary>
  /// </param>
  /// <returns />
  [DispId(83990019)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetBoundaryCondition(
    [MarshalAs(UnmanagedType.IDispatch), In] object BoundaryPathEntity,
    [In] BoundaryPatchConditionEnum BoundaryPathCondition);

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that deletes this boundary patch loop.</summary>
  /// <returns />
  [DispId(83990020)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Method that gets the tangent weight for the specified boundary path loop entity.</summary>
  /// <param name="BoundaryPathEntity">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(83990021)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Struct)]
  object GetBoundaryTangentWeight([MarshalAs(UnmanagedType.IDispatch), In] object BoundaryPathEntity);

  /// <summary>Method that sets the tangetn weight for the specified boundary path loop entity.</summary>
  /// <param name="BoundaryPathEntity">
  ///     <summary />
  /// </param>
  /// <param name="BoundaryPathTangentWeight">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(83990022)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetBoundaryTangentWeight([MarshalAs(UnmanagedType.IDispatch), In] object BoundaryPathEntity, [MarshalAs(UnmanagedType.Struct), In] object BoundaryPathTangentWeight);
}
