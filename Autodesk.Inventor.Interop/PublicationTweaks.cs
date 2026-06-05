// Decompiled with JetBrains decompiler
// Type: Inventor.PublicationTweaks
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

/// <summary>PublicationTweaks collection object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[Guid("31B59E93-AB77-4236-9F8B-781B150CD754")]
[ComImport]
public interface PublicationTweaks : IEnumerable
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  PublicationTweak this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that adds a new PublicationTweak object.</summary>
  /// <param name="Definition">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(134221569 /*0x08000F01*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PublicationTweak Add([MarshalAs(UnmanagedType.Interface), In] PublicationTweakDefinition Definition);

  /// <summary>Method that creates a PublicationTweakDefinition object.</summary>
  /// <param name="TweakType">
  ///     <summary />
  /// </param>
  /// <param name="PublicationComponents">
  ///     <summary />
  /// </param>
  /// <param name="DirectionOrAxis">
  ///     <summary />
  /// </param>
  /// <param name="Distance">
  ///     <summary />
  /// </param>
  /// <param name="RotationAngle">
  ///     <summary />
  /// </param>
  /// <param name="Transform">
  ///     <summary />
  /// </param>
  /// <param name="DisplayTrails">
  ///     <summary />
  /// </param>
  /// <param name="StartTime">
  ///     <summary />
  /// </param>
  /// <param name="EndTime">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(134221570 /*0x08000F02*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PublicationTweakDefinition CreateTweakDefinition(
    [In] TweakTypeEnum TweakType,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection PublicationComponents,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DirectionOrAxis,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Distance,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object RotationAngle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Transform,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DisplayTrails,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object StartTime,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object EndTime);

  /// <summary>Method that starts to monitor the selection in an interaction events for triad origin.</summary>
  /// <returns />
  [DispId(134221571 /*0x08000F03*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void StartToMonitorTriadOriginSelection();

  /// <summary>Method that ends to monitor the selection in an interaction events for triad origin.</summary>
  /// <returns />
  [DispId(134221572 /*0x08000F04*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void EndToMonitorTriadOriginSelection();

  /// <summary>Read-write property that gets and sets Origin Geometry Intent.</summary>
  [DispId(134221573 /*0x08000F05*/)]
  GeometryIntent TriadOrigin { [DispId(134221573 /*0x08000F05*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(134221573 /*0x08000F05*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets Alignment Geometry.</summary>
  [DispId(134221574 /*0x08000F06*/)]
  object TriadAlignment { [DispId(134221574 /*0x08000F06*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(134221574 /*0x08000F06*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  /// <summary>Read-Only property that get triad matrix.</summary>
  [DispId(134221575 /*0x08000F07*/)]
  Matrix TriadMatrix { [DispId(134221575 /*0x08000F07*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets whether there is selected component.</summary>
  [DispId(134221576 /*0x08000F08*/)]
  bool HasSelectedComponent { [DispId(134221576 /*0x08000F08*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(134221576 /*0x08000F08*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets to select origin.</summary>
  [DispId(134221577 /*0x08000F09*/)]
  bool SelectTriadOrigin { [DispId(134221577 /*0x08000F09*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(134221577 /*0x08000F09*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets to select alignment.</summary>
  [DispId(134221578 /*0x08000F0A*/)]
  bool SelectTriadAlignment { [DispId(134221578 /*0x08000F0A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(134221578 /*0x08000F0A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets Local/World.</summary>
  [DispId(134221579 /*0x08000F0B*/)]
  bool Local { [DispId(134221579 /*0x08000F0B*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(134221579 /*0x08000F0B*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets to select trail anchor.</summary>
  [DispId(134221580 /*0x08000F0C*/)]
  bool SelectTrailAnchor { [DispId(134221580 /*0x08000F0C*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(134221580 /*0x08000F0C*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets to select trail segment.</summary>
  [DispId(134221581 /*0x08000F0D*/)]
  bool SelectTrailSegment { [DispId(134221581 /*0x08000F0D*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(134221581 /*0x08000F0D*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that gets trail anchor points.</summary>
  [DispId(134221582 /*0x08000F0E*/)]
  ObjectCollection TrailAnchors { [DispId(134221582 /*0x08000F0E*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that gets trail segments to delete.</summary>
  [DispId(134221583 /*0x08000F0F*/)]
  ObjectCollection TrailSegments { [DispId(134221583 /*0x08000F0F*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets whether to add or delete the full trail when edit.</summary>
  [DispId(134221584 /*0x08000F10*/)]
  bool FullTrailOperationMode { [DispId(134221584 /*0x08000F10*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(134221584 /*0x08000F10*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets to select tweak path.</summary>
  [DispId(134221585)]
  bool SelectTweakPath { [DispId(134221585), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(134221585), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets tweak for preview.</summary>
  [DispId(134221586)]
  PublicationTweak TweakForPreview { [DispId(134221586), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(134221586), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Method to clear the trail info.</summary>
  /// <returns />
  [DispId(134221587)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ClearTrailInfo();

  [DispId(134221588)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PublicationTweak Add2([MarshalAs(UnmanagedType.Interface), In] PublicationTweakDefinition Definition, [In] bool IsBrepUnattached);
}
