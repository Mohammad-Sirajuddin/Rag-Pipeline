// Decompiled with JetBrains decompiler
// Type: Inventor.PublicationComponent
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>PublicationComponent object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("D7EF5F2C-9214-426A-BC93-3DCE96FC6573")]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface PublicationComponent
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

  /// <summary>Read-only property that returns the referenced DocumentDescriptor.</summary>
  [DispId(134220545 /*0x08000B01*/)]
  DocumentDescriptor ReferencedDocumentDescriptor { [DispId(134220545 /*0x08000B01*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets the overridden visibility of the publication component.</summary>
  [DispId(134220546 /*0x08000B02*/)]
  bool OverrideVisible { [DispId(134220546 /*0x08000B02*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(134220546 /*0x08000B02*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that gets the publication component name.</summary>
  [DispId(134220547 /*0x08000B03*/)]
  string Name { [DispId(134220547 /*0x08000B03*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Read-only property that returns the parent PublicationComponent object.</summary>
  [DispId(134220548 /*0x08000B04*/)]
  PublicationComponent ParentComponent { [DispId(134220548 /*0x08000B04*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the collection of components for a PublicationComponent object.</summary>
  [DispId(134220549 /*0x08000B05*/)]
  PublicationComponentsEnumerator SubComponents { [DispId(134220549 /*0x08000B05*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets the opacity of a publication component.</summary>
  [DispId(134220550 /*0x08000B06*/)]
  double OverrideOpacity { [DispId(134220550 /*0x08000B06*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(134220550 /*0x08000B06*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that returns the initial visibility of the publication component.</summary>
  [DispId(134220551 /*0x08000B07*/)]
  bool InitialVisible { [DispId(134220551 /*0x08000B07*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns whether the visibility of the publication component is overridden or not.</summary>
  [DispId(134220552 /*0x08000B08*/)]
  bool IsVisibleOverridden { [DispId(134220552 /*0x08000B08*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that clears the visible overrides of the publication component and its sub publication components.</summary>
  /// <returns />
  [DispId(134220553 /*0x08000B09*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ClearVisibleOverrides();

  /// <summary>Read-only property that returns the range box that represents the bounds of the component.</summary>
  [DispId(134220554 /*0x08000B0A*/)]
  Box RangeBox { [DispId(134220554 /*0x08000B0A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the Matrix object indicating the transform of the component.</summary>
  [DispId(134220555 /*0x08000B0B*/)]
  Matrix Transformation { [DispId(134220555 /*0x08000B0B*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that gets the publication component tweak transformation in a storyboard at specified time.</summary>
  /// <param name="Storyboard">
  ///     <summary />
  /// </param>
  /// <param name="Time">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(134220556 /*0x08000B0C*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Matrix GetTweakTransformationAt([MarshalAs(UnmanagedType.Interface), In] Storyboard Storyboard, [In] double Time);

  /// <summary>Read-only property that returns the Matrix object indicating the transform of the component when it was placed in the publication.</summary>
  [DispId(134220557 /*0x08000B0D*/)]
  Matrix InitialTransformation { [DispId(134220557 /*0x08000B0D*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the initial opacity of this publication component.</summary>
  [DispId(134220558 /*0x08000B0E*/)]
  double InitialOpacity { [DispId(134220558 /*0x08000B0E*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns all the PublicationBody objects contained within the publication component.</summary>
  [DispId(134220559 /*0x08000B0F*/)]
  PublicationBodiesEnumerator SurfaceBodies { [DispId(134220559 /*0x08000B0F*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns whether this component is leaf component or not.</summary>
  [DispId(134220560 /*0x08000B10*/)]
  bool IsLeaf { [DispId(134220560 /*0x08000B10*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets the display mode for this object. property is valid when DisplayModeSourceTypeEnum equals to kOverrideDisplayMode.</summary>
  [DispId(134220561)]
  DisplayModeEnum DisplayMode { [DispId(134220561), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(134220561), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the display mode source type for this object.</summary>
  [DispId(134220562)]
  DisplayModeSourceTypeEnum DisplayModeSourceType { [DispId(134220562), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(134220562), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets the current appearance for this publication component.</summary>
  [DispId(134220563)]
  Asset Appearance { [DispId(134220563), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(134220563), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the source of the appearance for this publication component.</summary>
  [DispId(134220564)]
  AppearanceSourceTypeEnum AppearanceSourceType { [DispId(134220564), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(134220564), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(134220565)]
  MeshFeatureSets MeshFeatureSets { [DispId(134220565), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
