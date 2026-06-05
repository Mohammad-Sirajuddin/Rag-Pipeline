// Decompiled with JetBrains decompiler
// Type: Inventor.CosmeticWeldDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Cosmetic Weld Definition Object.</summary>
[Guid("D857DD50-A568-4AA5-BB97-DA1B5C460F63")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface CosmeticWeldDefinition
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that provides access to the area of the cosmetic weld.</summary>
  [DispId(100708353 /*0x0600B001*/)]
  object Area { [DispId(100708353 /*0x0600B001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; [DispId(100708353 /*0x0600B001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; }

  /// <summary>Read only property that gets and set the extent type for the weld.</summary>
  [DispId(100708354 /*0x0600B002*/)]
  PartFeatureExtentEnum ExtentType { [DispId(100708354 /*0x0600B002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets the set of edges the cosmetic weld is on.</summary>
  [DispId(100708355 /*0x0600B003*/)]
  EdgeCollection Edges { [DispId(100708355 /*0x0600B003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; [DispId(100708355 /*0x0600B003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read only property that gets and sets a planar object as beginning plane to terminate the cosmetic weld.</summary>
  [DispId(100708356 /*0x0600B004*/)]
  object FromFace { [DispId(100708356 /*0x0600B004*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Read only property that gets and sets a planar object as ending plane to terminate the cosmetic weld.</summary>
  [DispId(100708357 /*0x0600B005*/)]
  object ToFace { [DispId(100708357 /*0x0600B005*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that set the extent type to from-to extent for the weld. Calling this method will set the ExtentType to kFromToExtent.</summary>
  /// <param name="FromFace">
  ///     <summary />
  /// </param>
  /// <param name="ToFace">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(100708358 /*0x0600B006*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetFromToExtent([MarshalAs(UnmanagedType.IDispatch), In] object FromFace, [MarshalAs(UnmanagedType.IDispatch), In] object ToFace);

  /// <summary>Method that changes the extents to be “through all” extents.</summary>
  /// <returns />
  [DispId(100708360 /*0x0600B008*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetThroughAllExtent();

  /// <summary>Creates a copy of this CosmeticWeldDefinition object.</summary>
  /// <returns />
  [DispId(100708359 /*0x0600B007*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CosmeticWeldDefinition Copy();
}
