// Decompiled with JetBrains decompiler
// Type: Inventor.SplitFeatures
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

/// <summary>The Part SplitFeatures object represents a collection of objects.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("209DF795-8088-4158-969C-0CC120E0A2A3")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface SplitFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  SplitFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83916033)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Path CreatePath([MarshalAs(UnmanagedType.Interface), In] SketchEntity SketchCurve);

  [DispId(83916034)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SplitFeature SplitPart([MarshalAs(UnmanagedType.IDispatch), In] object SplitTool, [In] bool RemovePositiveSide = true);

  /// <summary>Method that creates a new SplitFeature by splitting faces of a part. The new SplitFeature is returned.</summary>
  /// <param name="SplitTool">
  ///     <summary>Input Object that defines the parting line for the split. The input can be a WorkPlane, WorkSurface, SurfaceBody or a Path. Use the CreatePath or CreateSpecifiedPath method on the PartFeatures object to create a Path. Currently, a Path may only consist of 2D sketch elements.</summary>
  /// </param>
  /// <param name="SplitAll">
  ///     <summary>Optional input Boolean that indicates whether to split all the faces possible on the part. The default is true indicating that all possible faces will be split. If False, the FacesOrBody argument must be supplied as an ObjectCollection and must contain at least one face</summary>
  /// </param>
  /// <param name="FacesOrBody">
  ///     <summary>Optional input Variant that specifies either an ObjectCollection containing the faces to be split or the SurfaceBody object that contains the faces to be split. If an ObjectCollection of faces is supplied, all the faces must belong to the same body. This argument must be specified if the SplitAll argument is False. If the SplitAll argument is True and this argument is not supplied, all the faces on the solid body are split.</summary>
  /// </param>
  /// <returns />
  [DispId(83916035)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SplitFeature SplitFaces([MarshalAs(UnmanagedType.IDispatch), In] object SplitTool, [In] bool SplitAll = true, [MarshalAs(UnmanagedType.Struct), In, Optional] object FacesOrBody);

  /// <summary>Method that creates a new SplitFeature by splitting a body. The original body is consumed by the operation and two new bodies are created. The new SplitFeature is returned.</summary>
  /// <param name="SplitTool">
  ///     <summary>Input Object that specifies the entity that will be used to define the split. The input can be a WorkPlane, WorkSurface, or 2D Path. Use the CreatePath or CreateSpecifiedPath method on the PartFeatures object to create a Path. Currently, a Path may only consist of 2D sketch elements.</summary>
  /// </param>
  /// <param name="Body">
  ///     <summary>Input SurfaceBody object that specifies the body to be split.</summary>
  /// </param>
  /// <returns />
  [DispId(83916036)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SplitFeature SplitBody([MarshalAs(UnmanagedType.IDispatch), In] object SplitTool, [MarshalAs(UnmanagedType.Interface), In] SurfaceBody Body);

  /// <summary>Method that creates a new SplitFeature by splitting a solid body. The specified portion of the solid is removed. The new SplitFeature is returned.</summary>
  /// <param name="SplitTool">
  ///     <summary>Input Object that specifies the entity that will be used to define the split. The input can be a WorkPlane, WorkSurface, or 2D Path. Use the CreatePath or CreateSpecifiedPath method on the PartFeatures object to create a Path. Currently, a Path may only consist of 2D sketch elements.</summary>
  /// </param>
  /// <param name="Body">
  ///     <summary>Input SurfaceBody object that specifies the body to be trimmed. Only solid bodies are valid.</summary>
  /// </param>
  /// <param name="RemovePositiveSide">
  ///     <summary>Optional input Boolean that indicates which portion of the split body is to be removed. The default value is True, which indicates that the positive side will be removed.</summary>
  /// </param>
  /// <returns />
  [DispId(83916037)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SplitFeature TrimSolid([MarshalAs(UnmanagedType.IDispatch), In] object SplitTool, [MarshalAs(UnmanagedType.Interface), In] SurfaceBody Body, [In] bool RemovePositiveSide = true);
}
