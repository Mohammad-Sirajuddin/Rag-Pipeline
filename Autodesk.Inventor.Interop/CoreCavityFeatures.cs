// Decompiled with JetBrains decompiler
// Type: Inventor.CoreCavityFeatures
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

/// <summary>This CoreCavityFeatures collection provides access to existing CoreCavityFeature objects. It's also through the CoreCavityFeatures object that you create new CoreCavityFeature objects.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[Guid("C44DF7B9-A598-407F-AE04-2594D11B9DC7")]
[ComImport]
public interface CoreCavityFeatures : IEnumerable
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  CoreCavityFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that specifies the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new CoreCavityFeature object. The newly created CoreCavityFeature object is returned.</summary>
  /// <param name="Definition">
  ///                 <summary>Input CoreCavityDefinition object that defines the core-cavity feature you want to create.
  /// A CoreCavityDefinition object can be created using the CreateCoreCavityDefinition method on the CoreCavityFeatures object.</summary>
  ///             </param>
  /// <returns />
  [DispId(84010241)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CoreCavityFeature Add([MarshalAs(UnmanagedType.Interface), In] CoreCavityDefinition Definition);

  /// <summary>Method that creates a new CoreCavityDefinition object. This object is not a core-cavity feature but contains the information that defines a core-cavity feature and can be used to create a new core-cavity feature. Properties on the returned CoreCavityDefinition object can be used to define additional inputs for the core-cavity feature.</summary>
  /// <param name="PartBody">
  ///     <summary>solid SurfaceBody object used to define the geometry of the part. This body represents the part that is being molded.</summary>
  /// </param>
  /// <param name="WorkpieceBody">
  ///     <summary>Input solid SurfaceBody object used to define the work piece used for a CoreCavityFeature object. The work piece is a solid that represents the shape of the mold base and will be split into the core and cavity pieces.</summary>
  /// </param>
  /// <param name="RunoffSurfaces">
  ///     <summary>Input ObjectCollection of SurfaceBody objects that define the run off surfaces. The ObjectCollection must contain at least one surface body.</summary>
  /// </param>
  /// <param name="PullDirection">
  ///     <summary>Input UnitVector that defines the pull direction. The portion generated on the positive direction side is the cavity, the other is the core.</summary>
  /// </param>
  /// <returns />
  [DispId(84010242)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CoreCavityDefinition CreateDefinition(
    [MarshalAs(UnmanagedType.Interface), In] SurfaceBody PartBody,
    [MarshalAs(UnmanagedType.Interface), In] SurfaceBody WorkpieceBody,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection RunoffSurfaces,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector PullDirection);
}
