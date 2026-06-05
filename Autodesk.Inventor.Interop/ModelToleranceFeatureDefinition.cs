// Decompiled with JetBrains decompiler
// Type: Inventor.ModelToleranceFeatureDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>ModelToleranceFeatureDefinition Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("A342F0A8-2B29-44B8-BB55-C6A89EC0A977")]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ModelToleranceFeatureDefinition
{
  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(84056075)]
  Inventor.Application _Application { [DispId(84056075), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ModelToleranceFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the ModelAnnotationsEnumerator collection that contains all the ModelAnnotation objects consumed by the tolerance annotation.</summary>
  [DispId(84056065)]
  ModelAnnotationsEnumerator Annotations { [DispId(84056065), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Adds a new member to the model tolerance feature.</summary>
  /// <param name="ModelAnnotation">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(84056066)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AddAnnotation([MarshalAs(UnmanagedType.Interface), In] ModelAnnotation ModelAnnotation);

  /// <summary>Removes a member from the model tolerance feature.</summary>
  /// <param name="ModelAnnotation">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(84056067)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemoveAnnotation([MarshalAs(UnmanagedType.Interface), In] ModelAnnotation ModelAnnotation);

  /// <summary>Creates a copy of this ModelToleranceFeatureDefinition object.</summary>
  /// <returns />
  [DispId(84056068)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ModelToleranceFeatureDefinition Copy();

  /// <summary>Gets or sets the faces the model tolerance feature is associative with.</summary>
  [DispId(84056069)]
  FaceCollection Faces { [DispId(84056069), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84056069), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets or sets the model tolerance feature type.</summary>
  [DispId(84056070)]
  ModelToleranceFeatureTypeEnum FeatureType { [DispId(84056070), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84056070), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Returns the subfeatures in the model tolerance feature.</summary>
  [DispId(84056071)]
  ModelToleranceFeaturesEnumerator SubFeatures { [DispId(84056071), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Adds a new subfeature to the model tolerance feature.</summary>
  /// <param name="ModelToleranceFeature">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(84056072)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AddSubFeature([MarshalAs(UnmanagedType.Interface), In] ModelToleranceFeature ModelToleranceFeature);

  /// <summary>Removes a subfeature from the model tolerance feature.</summary>
  /// <param name="ModelToleranceFeature">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(84056073)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemoveSubFeature([MarshalAs(UnmanagedType.Interface), In] ModelToleranceFeature ModelToleranceFeature);

  [DispId(84056074)]
  ModelDatum ModelDatum { [DispId(84056074), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84056074), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }
}
