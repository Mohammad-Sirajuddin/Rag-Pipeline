// Decompiled with JetBrains decompiler
// Type: Inventor.PresentationSnapshotView
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>PresentationSnapshotView object.</summary>
[Guid("3851834F-2FC9-4D4A-8739-0C2DB105C795")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface PresentationSnapshotView
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  PresentationScene Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets the presentation snapshot view name.</summary>
  [DispId(134230785)]
  string DisplayName { [DispId(134230785), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(134230785), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Read-only property that returns the saved camera for current presentation snapshot view.</summary>
  [DispId(134230786)]
  Camera SavedCamera { [DispId(134230786), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write&amp;nbsp;property that gets and sets whether the PresentationSnapshotView is associative with a PresentationStoryboard object. This is only writable when you set it to False to break the associativity between the storyboard and snapshot view. This shoud be set to False to break the associativity between the snapshot view and sotryboard for editing the snapshot view, otherwise the edit will fail.</summary>
  [DispId(134230787)]
  bool StoryboardAssociative { [DispId(134230787), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(134230787), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that enters the presentation snapshot view edit mode. Currently the edit(or even for some query functions) out of edit mode for snapshot view is not allowed.</summary>
  /// <returns />
  [DispId(134230788)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Edit();

  /// <summary>Method that exits the presentation snapshot view edit mode.</summary>
  /// <returns />
  [DispId(134230789)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExitEdit();

  /// <summary>Read-only property that returns the PresentationTrails collection object.</summary>
  [DispId(134230790)]
  PresentationTrails Trails { [DispId(134230790), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that sets override appearance. This is applicable to the leaf component.</summary>
  /// <param name="PresentationComponents">
  ///     <summary>Input ObjectCollection object that includes the PresentationComponent objects.</summary>
  /// </param>
  /// <param name="Appearance">
  ///     <summary>Input Asset object that specifies the appearance to set for the PresentationComponent objects.</summary>
  /// </param>
  /// <returns />
  [DispId(134230791)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetAppearance([MarshalAs(UnmanagedType.Interface), In] ObjectCollection PresentationComponents, [MarshalAs(UnmanagedType.Interface), In] Asset Appearance);

  /// <summary>Method that sets override opacity to PresentationComponent objects.</summary>
  /// <param name="PresentationComponents">
  ///     <summary>Input ObjectCollection object that includes the PresentationComponent objects.</summary>
  /// </param>
  /// <param name="Opacity">
  ///     <summary>Input Double value that specifies the opacity. Valid value is from 0 to 1.</summary>
  /// </param>
  /// <returns />
  [DispId(134230792)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetOpacity([MarshalAs(UnmanagedType.Interface), In] ObjectCollection PresentationComponents, [In] double Opacity);

  /// <summary>Method that sets override visibility to PresentationComponent objects.</summary>
  /// <param name="PresentationComponents">
  ///     <summary>Input ObjectCollection object that includes the PresentationComponent objects.</summary>
  /// </param>
  /// <param name="Visible">
  ///     <summary>Input Boolean value that specifies the visibility.</summary>
  /// </param>
  /// <returns />
  [DispId(134230793)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetVisibility([MarshalAs(UnmanagedType.Interface), In] ObjectCollection PresentationComponents, [In] bool Visible);
}
