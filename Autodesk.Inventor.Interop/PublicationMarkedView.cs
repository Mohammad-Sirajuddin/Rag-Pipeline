// Decompiled with JetBrains decompiler
// Type: Inventor.PublicationMarkedView
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>PublicationMarkedView object.</summary>
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[Guid("35D84E9C-ABB8-49CE-831D-62BBC8B0594A")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface PublicationMarkedView
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  Publication Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns whether the PublicationMarkedView is associative with a Storyboard object.</summary>
  [DispId(134222593)]
  bool Associative { [DispId(134222593), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the Id of the PublicationMarkedView.</summary>
  [DispId(134222594)]
  string Id { [DispId(134222594), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Read-write property that gets and sets the publication marked view display name.</summary>
  [DispId(134222595)]
  string DisplayName { [DispId(134222595), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(134222595), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Read-write property that get and sets the frame time.</summary>
  [DispId(134222596)]
  double Time { [DispId(134222596), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(134222596), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that returns whether the publication marked view requires update or not.</summary>
  [DispId(134222597)]
  bool RequireUpdate { [DispId(134222597), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the associative Storyboard object.</summary>
  [DispId(134222598)]
  Storyboard AssociativeStoryboard { [DispId(134222598), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that creates a copy of this PublicationMarkedView object, the newly copied PublicationMarkedView is returned.</summary>
  /// <param name="DisplayName">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(134222600)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PublicationMarkedView Copy([MarshalAs(UnmanagedType.Struct), In, Optional] object DisplayName);

  /// <summary>Method that breaks the associativity of PublicationMarkedView and Storyboard.</summary>
  /// <param name="StoryboardObjects">
  ///     <summary />
  /// </param>
  /// <param name="MarkedViewObjects">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(134222599)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void BreakAssociativity([MarshalAs(UnmanagedType.Struct), In, Optional] object StoryboardObjects, [MarshalAs(UnmanagedType.Struct), Optional] out object MarkedViewObjects);

  /// <summary>Method that deletes the publication marked view.</summary>
  /// <returns />
  [DispId(134222601)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Method that enters the publication marked view edit mode.</summary>
  /// <returns />
  [DispId(134222602)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Edit();

  /// <summary>Method that exits the publication marked view edit mode.</summary>
  /// <returns />
  [DispId(134222603)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExitEdit();

  /// <summary>Method that sets which data in publication marked view should be updated.</summary>
  /// <param name="MarkedViewDataType">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(134222604)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetUpdateDataType([In] MarkedViewDataTypeEnum MarkedViewDataType);

  /// <summary>Method that updates the publication marked view.</summary>
  /// <returns />
  [DispId(134222605)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Update();

  /// <summary>Read-write property that gets and sets camera for current publication marked view.</summary>
  [DispId(134222606)]
  Camera Camera { [DispId(134222606), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(134222606), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Method that sets override visibility.</summary>
  /// <param name="PublicationComponents">
  ///     <summary />
  /// </param>
  /// <param name="Visible">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(134222607)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetVisibility([MarshalAs(UnmanagedType.Interface), In] ObjectCollection PublicationComponents, bool Visible);

  /// <summary>Method that gets visibility of the specified publication component.</summary>
  /// <param name="PublicationComponent">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(134222608)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool GetVisibility([MarshalAs(UnmanagedType.Interface), In] PublicationComponent PublicationComponent);

  /// <summary>Method that transforms specified publication components.</summary>
  /// <param name="PublicationComponents">
  ///     <summary />
  /// </param>
  /// <param name="Transform">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(134222609)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void TransformComponents([MarshalAs(UnmanagedType.Interface), In] ObjectCollection PublicationComponents, [MarshalAs(UnmanagedType.Interface), In] Matrix Transform);

  /// <summary>Method that gets the transformation for specified publication component.</summary>
  /// <param name="PublicationComponent">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(134222610)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Matrix GetComponentTransformation([MarshalAs(UnmanagedType.Interface), In] PublicationComponent PublicationComponent);

  /// <summary>Method that sets override opacity.</summary>
  /// <param name="PublicationComponents">
  ///     <summary />
  /// </param>
  /// <param name="Opacity">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(134222611)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetOpacity([MarshalAs(UnmanagedType.Interface), In] ObjectCollection PublicationComponents, [In] double Opacity);

  /// <summary>Method that gets opacity of specified publication component.</summary>
  /// <param name="PublicationComponent">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(134222612)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double GetOpacity([MarshalAs(UnmanagedType.Interface), In] PublicationComponent PublicationComponent);

  /// <summary>Read-only property that returns the PublicationTweaks collection.</summary>
  [DispId(134222613)]
  PublicationTweaks Tweaks { [DispId(134222613), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the PublicationTrails collection.</summary>
  [DispId(134222614)]
  PublicationTrails Trails { [DispId(134222614), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that rollbacks the marked view to a publication tweak.</summary>
  /// <param name="Tweak">
  ///     <summary />
  /// </param>
  /// <param name="Before">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(134222615)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Rollback([MarshalAs(UnmanagedType.Interface), In] PublicationTweak Tweak, [MarshalAs(UnmanagedType.Struct), In, Optional] object Before);

  [DispId(134222616)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetAppearance([MarshalAs(UnmanagedType.Interface), In] ObjectCollection PublicationComponents, [MarshalAs(UnmanagedType.Interface), In] Asset pAsset);
}
