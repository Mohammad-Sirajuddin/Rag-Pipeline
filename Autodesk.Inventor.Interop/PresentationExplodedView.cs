// Decompiled with JetBrains decompiler
// Type: Inventor.PresentationExplodedView
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The PresentationExplodedView object represents an exploded view within a presentation document.</summary>
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[Guid("1F917159-C90E-4746-A4E3-E543894ADFD3")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface PresentationExplodedView
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the name of the exploded view.</summary>
  [DispId(134218753 /*0x08000401*/)]
  string Name { [DispId(134218753 /*0x08000401*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Method that activates the exploded view.</summary>
  /// <returns />
  [DispId(134218754 /*0x08000402*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Activate();

  /// <summary>Method that deletes the exploded view.</summary>
  /// <returns />
  [DispId(134218755 /*0x08000403*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Method that returns the transform of a particular occurrence within the exploded view.</summary>
  /// <param name="Occurrence">
  ///     <summary>Occurrence to get the transform matrix of.</summary>
  /// </param>
  /// <returns />
  [DispId(134218756 /*0x08000404*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Matrix GetTransform([MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence);

  /// <summary>Method that returns the visibility of a particular occurrence or the entire document within the exploded view.</summary>
  /// <param name="Occurrence">
  ///     <summary>Occurrence to determine visibility of.</summary>
  /// </param>
  /// <returns />
  [DispId(134218757 /*0x08000405*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool GetVisibility([MarshalAs(UnmanagedType.IDispatch), In] object Occurrence);

  /// <summary />
  /// <param name="Occurrence">
  ///     <summary>Object to set the visibility state of.</summary>
  /// </param>
  /// <param name="Visible">
  ///     <summary>Boolean that specifies whether the input object is visible in the drawing view.</summary>
  /// </param>
  /// <returns />
  [DispId(134218758 /*0x08000406*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetVisibility([MarshalAs(UnmanagedType.IDispatch), In] object Occurrence, [In] bool Visible);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(134218759 /*0x08000407*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RenderStyle GetRenderStyle([MarshalAs(UnmanagedType.IDispatch), In] object Occurrence);

  [DispId(134218760 /*0x08000408*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetRenderStyle([MarshalAs(UnmanagedType.IDispatch), In] object Occurrence, [MarshalAs(UnmanagedType.Interface), In] RenderStyle RenderStyle);

  [DispId(134218761 /*0x08000409*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TrailsEnumerator get_Trails([MarshalAs(UnmanagedType.Struct), In, Optional] object Occurrence);

  [DispId(134218762 /*0x0800040A*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Asset get_Appearance([MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence);

  [DispId(134218762 /*0x0800040A*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void set_Appearance([MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence, [MarshalAs(UnmanagedType.Interface), In] Asset _param2);

  [DispId(134218763 /*0x0800040B*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  AppearanceSourceTypeEnum get_AppearanceSourceType([MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence);

  [DispId(134218763 /*0x0800040B*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void set_AppearanceSourceType([MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence, [In] AppearanceSourceTypeEnum _param2);

  [DispId(134218764 /*0x0800040C*/)]
  DocumentDescriptor ReferencedDocumentDescriptor { [DispId(134218764 /*0x0800040C*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(134218765 /*0x0800040D*/)]
  PresentationTasks Tasks { [DispId(134218765 /*0x0800040D*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(134218766 /*0x0800040E*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetAnimationParams(out int Intervals, out int Repetitions);

  [DispId(134218767 /*0x0800040F*/)]
  Camera SavedCamera { [DispId(134218767 /*0x0800040F*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
