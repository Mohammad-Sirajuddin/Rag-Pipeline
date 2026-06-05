// Decompiled with JetBrains decompiler
// Type: Inventor.ModelCompositeAnnotationDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>ModelCompositeAnnotationDefinition Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("F874F2B3-E7C0-434A-BC00-DE5E1B687452")]
[ComImport]
public interface ModelCompositeAnnotationDefinition
{
  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(84028422)]
  Inventor.Application _Application { [DispId(84028422), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ModelCompositeAnnotation Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the ModelAnnotationsEnumerator collection that contains all the ModelAnnotation objects in the composite annotation.</summary>
  [DispId(84028420)]
  ModelAnnotationsEnumerator Annotations { [DispId(84028420), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the base annotation for the model composite annotation.</summary>
  [DispId(84028421)]
  ModelAnnotation BaseAnnotation { [DispId(84028421), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Adds a new member to the model composite annotation.</summary>
  /// <param name="ModelAnnotation">
  ///     <summary>Input ModelAnnotation object that specifies the ModelAnnotation to be added to the ModelCompositeAnnotation. A valid ModelAnnotation to be added to this ModelCompositeAnnotation should be directly or indirectly attached to the base annotation of this ModelCompositeAnnotation.</summary>
  /// </param>
  /// <returns />
  [DispId(84054273)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AddAnnotation([MarshalAs(UnmanagedType.Interface), In] ModelAnnotation ModelAnnotation);

  /// <summary>Removes a member from the model composite annotation.</summary>
  /// <param name="ModelAnnotation">
  ///     <summary>Input ModelAnnotation object that specifies the ModelAnnotation to be removed from the ModelCompositeAnnotation. The ModelAnnotation being removed should not be the base annotation.</summary>
  /// </param>
  /// <returns />
  [DispId(84054274)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemoveAnnotation([MarshalAs(UnmanagedType.Interface), In] ModelAnnotation ModelAnnotation);

  /// <summary>Creates a copy of this ModelCompositeAnnotationDefinition object.</summary>
  /// <returns />
  [DispId(84054275)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ModelCompositeAnnotationDefinition Copy();
}
