// Decompiled with JetBrains decompiler
// Type: Inventor.Publication
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Publication object.</summary>
[Guid("B70FB526-7ED8-4345-B5BE-B7DFB062394C")]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface Publication
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  _PresentationDocument Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Generate the sequence of bytes, called this object's reference key, which can be held onto beyond document edits and which will allow the caller to be bound back to the live object.</summary>
  /// <param name="ReferenceKey">
  ///     <summary />
  /// </param>
  /// <param name="KeyContext">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(2130706454)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetReferenceKey([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] ReferenceKey, [In] int KeyContext = 0);

  /// <summary>Read-only property that returns PublicationComponents collection object.</summary>
  [DispId(134220033 /*0x08000901*/)]
  PublicationComponents PublicationComponents { [DispId(134220033 /*0x08000901*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that gets the publication display name.</summary>
  [DispId(134220034 /*0x08000902*/)]
  string DisplayName { [DispId(134220034 /*0x08000902*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(134220034 /*0x08000902*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Read-only property that returns the active storyboard.</summary>
  [DispId(134220035 /*0x08000903*/)]
  Storyboard ActiveStoryboard { [DispId(134220035 /*0x08000903*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that creates a GeometryIntent object for the publication.</summary>
  /// <param name="Geometry">
  ///     <summary />
  /// </param>
  /// <param name="Intent">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(134220047 /*0x0800090F*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  GeometryIntent CreateGeometryIntent([MarshalAs(UnmanagedType.IDispatch), In] object Geometry, [MarshalAs(UnmanagedType.Struct), In, Optional] object Intent);

  /// <summary>Read-only property that returns the Storyboards collection object.</summary>
  [DispId(134220036 /*0x08000904*/)]
  Storyboards Storyboards { [DispId(134220036 /*0x08000904*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets the current frame time in active storyboard.</summary>
  [DispId(134220037 /*0x08000905*/)]
  double CurrentFrameTime { [DispId(134220037 /*0x08000905*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(134220037 /*0x08000905*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that sets the active storyboard with specified current frame time.</summary>
  /// <param name="Storyboard">
  ///     <summary />
  /// </param>
  /// <param name="CurrentFrameTime">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(134220038 /*0x08000906*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetActiveStoryboard([MarshalAs(UnmanagedType.Interface), In] Storyboard Storyboard, [MarshalAs(UnmanagedType.Struct), In, Optional] object CurrentFrameTime);

  /// <summary>Read-only property that returns the PublicationMarkedViews collection object.</summary>
  [DispId(134220039 /*0x08000907*/)]
  PublicationMarkedViews MarkedViews { [DispId(134220039 /*0x08000907*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that gets the GraphicsDataSetsCollection.</summary>
  [DispId(134220040 /*0x08000908*/)]
  GraphicsDataSetsCollection GraphicsDataSetsCollection { [DispId(134220040 /*0x08000908*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that gets the ClientGraphicsCollection.</summary>
  [DispId(134220041 /*0x08000909*/)]
  ClientGraphicsCollection ClientGraphicsCollection { [DispId(134220041 /*0x08000909*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that indicates whether to defer updating of the publication when edit its contents.</summary>
  [DispId(134220042 /*0x0800090A*/)]
  bool DeferUpdates { [DispId(134220042 /*0x0800090A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(134220042 /*0x0800090A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that makes this publication the active one.</summary>
  /// <returns />
  [DispId(134220044 /*0x0800090C*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Activate();

  /// <summary>Method that deletes this publication.</summary>
  /// <returns />
  [DispId(134220045 /*0x0800090D*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Read-only property that returns the initial camera for the publication.</summary>
  [DispId(134220046 /*0x0800090E*/)]
  Camera InitialCamera { [DispId(134220046 /*0x0800090E*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the publication internal name.</summary>
  [DispId(134220192 /*0x080009A0*/)]
  string InternalName { [DispId(134220192 /*0x080009A0*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Read-write property that gets and sets whether in the preview mode or not. The preview mode can be in PublicationTweak creation and edit, or animation preview mode.</summary>
  [DispId(134220193)]
  bool InPreviewMode { [DispId(134220193), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(134220193), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets whether the publication design view is associative or not.</summary>
  [DispId(134220194)]
  bool DesignViewAssociative { [DispId(134220194), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(134220194), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that gets the cloned entity if this Publication is copied from another Publication object.</summary>
  /// <param name="SourceEntity">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(134220195)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.IDispatch)]
  object GetClonedEntity([MarshalAs(UnmanagedType.Struct), In] object SourceEntity);

  /// <summary>Method that sets the override opacity of a set of PublicationComponent objects.</summary>
  /// <param name="__MIDL__Publication0000">
  ///     <summary />
  /// </param>
  /// <param name="__MIDL__Publication0001">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(134220196)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetComponentsOverrideOpacity(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection __MIDL__Publication0000,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In] double[] __MIDL__Publication0001);

  /// <summary>Method that sets the override visibility of a set of PublicationComponent objects.</summary>
  /// <param name="__MIDL__Publication0002">
  ///     <summary />
  /// </param>
  /// <param name="__MIDL__Publication0003">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(134220197)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetComponentsOverrideVisibility(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection __MIDL__Publication0002,
    [In] bool __MIDL__Publication0003);

  /// <summary>Method that clears the override visibility of a set of PublicationComponent objects.</summary>
  /// <param name="__MIDL__Publication0004">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(134220198)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ClearComponentsOverrideVisibility([MarshalAs(UnmanagedType.Interface), In] ObjectCollection __MIDL__Publication0004);

  [DispId(134220199)]
  PublicationComponent TopSceneComponent { [DispId(134220199), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
