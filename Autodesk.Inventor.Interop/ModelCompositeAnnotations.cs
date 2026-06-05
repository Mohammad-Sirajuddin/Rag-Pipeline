// Decompiled with JetBrains decompiler
// Type: Inventor.ModelCompositeAnnotations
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

/// <summary>The ModelCompositeAnnotations collection object provides access to all of the annotation groups in a part or assembly.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("45EEBC4D-5D77-4D15-A138-4522B26F1631")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ModelCompositeAnnotations : IEnumerable
{
  [DispId(84053763)]
  Inventor.Application _Application { [DispId(84053763), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [DispId(0)]
  ModelCompositeAnnotation this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Adds a new ModelCompositeAnnotation object.</summary>
  /// <param name="Definition">
  ///     <summary>Input ModelCompositeAnnotationDefinition object that specifies the inputs to create a new ModelCompositeAnnotation.</summary>
  /// </param>
  /// <param name="ClientId">
  ///     <summary>Input String value that uniquely identifies the client. This is the CLSID of the AddIn in a string form, e.g. "{C9A6C580-3817-11D0-BE4E-080036E87B02}".</summary>
  /// </param>
  /// <returns />
  [DispId(84053761)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ModelCompositeAnnotation Add([MarshalAs(UnmanagedType.Interface), In] ModelCompositeAnnotationDefinition Definition, [MarshalAs(UnmanagedType.Struct), In, Optional] object ClientId);

  /// <summary>Creates a model composite annotation definition.</summary>
  /// <param name="BaseAnnotation">
  ///     <summary>Input ModelAnnotation object that specifies the base annotation in the ModelCompositeAnnotation. Valid base annotation can be a ModelDimension, ModelFeatureControlFrame, ModelSurfaceTextureSymbol, ModelLeaderNote and ModelHoleThreadNote.</summary>
  /// </param>
  /// <param name="AnnotationType">
  ///     <summary>Optional input String value that specifies the annotation type of the ModelCompositeAnnotation.</summary>
  /// </param>
  /// <returns />
  [DispId(84053762)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ModelCompositeAnnotationDefinition CreateDefinition(
    [MarshalAs(UnmanagedType.Interface), In] ModelAnnotation BaseAnnotation,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object AnnotationType);
}
