// Decompiled with JetBrains decompiler
// Type: Inventor.CoreCavityDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The CoreCavityDefinition object represents all of the information that defines a core-cavity feature. The CoreCavityDefinition object is used in two ways. First it is used as input when creating a core-cavity feature. Second it is used to query and edit existing core-cavity features.</summary>
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("6486F293-4BCF-42EA-91A3-08C82ADBED52")]
[ComImport]
public interface CoreCavityDefinition
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent CoreCavityDefintion object of this CoreCavityDefintion object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  CoreCavityFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that gets and sets the solid, (SurfaceBody.IsSolid is True), SurfaceBody object used to define the geometry of the part. This body represents the part that is being molded.</summary>
  [DispId(84009473)]
  SurfaceBody PartBody { [DispId(84009473), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84009473), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that allows you to get and set the surfaces that define the run-off for the core-cavity feature. The ObjectCollection must consist of SurfaceBody objects and must contain at least one surface body. The input SurfaceBody objects must be open surfaces, (SurfaceBody.IsSolid is False).</summary>
  [DispId(84009474)]
  ObjectCollection RunoffSurfaces { [DispId(84009474), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84009474), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that allows you to get and set the surfaces that define any hole patches the core-cavity feature. The ObjectCollection must contain only SurfaceBody objects or it can be empty if there aren't any hole patches. The input SurfaceBody objects must be open surfaces, (SurfaceBody.IsSolid is False).</summary>
  [DispId(84009475)]
  ObjectCollection HolePatches { [DispId(84009475), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84009475), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that allows you to get and set the solids that define any inserts that are part of the core-cavity feature. The input SurfaceBody objects must be solids, (SurfaceBody.IsSolid is True), or the collection can be empty if there aren't any inserts.</summary>
  [DispId(84009476)]
  ObjectCollection Inserts { [DispId(84009476), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84009476), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that gets and sets the solid, (SurfaceBody.IsSolid is True), SurfaceBody object used to define the work piece used for a CoreCavityFeature object. The work piece is a solid that represents the shape of the mold base and will be split into the core and cavity pieces.</summary>
  [DispId(84009477)]
  SurfaceBody WorkpieceBody { [DispId(84009477), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84009477), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that gets and sets the pull direction of the CoreCavityFeature object. The portion generated on the positive direction side is the cavity, the other is the core.</summary>
  [DispId(84009478)]
  UnitVector PullDirection { [DispId(84009478), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84009478), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that defines the tolerance used when attempting to fix certain failure cases such as when small gaps are detected between individual runoff surfaces or between the runoff surface and the base. The default value is 0.00005 (cm). The units are centimeters.</summary>
  [DispId(84009479)]
  double Tolerance { [DispId(84009479), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84009479), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that creates a copy of this CoreCavityDefinition object. The new CoreCavityDefinition object is independent of any feature. It can be edited and used as input to edit an existing feature or to create a new core-cavity feature.</summary>
  /// <returns />
  [DispId(84009480)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CoreCavityDefinition Copy();
}
