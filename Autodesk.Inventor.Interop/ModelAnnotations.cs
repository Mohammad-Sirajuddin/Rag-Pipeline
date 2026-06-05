// Decompiled with JetBrains decompiler
// Type: Inventor.ModelAnnotations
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

/// <summary>The ModelAnnotations collection object provides access to all of the annotations in a part or assembly.  This includes dimensions and other types of annotations.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("9789E1AC-1767-4225-96DD-FD06F614AD59")]
[ComImport]
public interface ModelAnnotations : IEnumerable
{
  [DispId(84019981)]
  Inventor.Application _Application { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(84019981), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  ModelAnnotation this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Read-only property that returns the ModelFeatureControlFrames collection object.&amp;nbsp;This object provides access to all of the feature controls frames in the part or assembly.</summary>
  [DispId(84019969)]
  ModelFeatureControlFrames ModelFeatureControlFrames { [DispId(84019969), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the ModelSurfaceTextureSymbols collection object.&amp;nbsp;This object provides access to all of the surface texture symbols in the part or assembly.</summary>
  [DispId(84019970)]
  ModelSurfaceTextureSymbols ModelSurfaceTextureSymbols { [DispId(84019970), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the ModelDimensions collection object.&amp;nbsp;This object provides access to all of the model dimensions in the part or assembly.</summary>
  [DispId(84019971)]
  ModelDimensions ModelDimensions { [DispId(84019971), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the ModelHoleThreadNotes collection object.&amp;nbsp;This object provides access to all of the model dimensions in the part or assembly.</summary>
  [DispId(84019972)]
  ModelHoleThreadNotes ModelHoleThreadNotes { [DispId(84019972), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the ModelLeaderNotes collection object.&amp;nbsp;This object provides access to all of the model dimensions in the part or assembly.</summary>
  [DispId(84019973)]
  ModelLeaderNotes ModelLeaderNotes { [DispId(84019973), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the ModelDatumIdentifiers collection object. This object provides access to all of the datum ID’s in the part or assembly.</summary>
  [DispId(84019974)]
  ModelDatumIdentifiers ModelDatumIdentifiers { [DispId(84019974), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that determines all of the valid annotation planes for the given input.&amp;nbsp;The definitions for these annotation planes is returned as a collection, allowing you to select the desired annotation plane to use when creating annotation.</summary>
  /// <param name="AnnotationType">
  ///     <summary>Input AnnotationTypeEnum that defines the type of annotation you intend on using the annotation plane to create.</summary>
  /// </param>
  /// <param name="IntentOne">
  ///     <summary>Input GeometryIntent object that defines the first geometry that specifies the position of the annotation plane.</summary>
  /// </param>
  /// <param name="IntentTwo">
  ///     <summary>Optional Input GeometryIntent object that defines the second geometry that specifies the position of the annotation plane.  If there is only one geometry defininng the annotation plane, you can pass Nothing for this argument.</summary>
  /// </param>
  /// <param name="IntentThree">
  ///     <summary>Optional Input GeometryIntent object that defines the third geometry that specifies the position of the annotation plane.  If there is only one or two geometries defining the annotation plane, you can pass Nothing for this argument.</summary>
  /// </param>
  /// <param name="XAxis">
  ///     <summary>Input linear entity that defines the x-axis of the annotation plane.  If not provided a default orientation is determined.  A valid input object for the axis is a linear edge, work axis, 2D sketch line.</summary>
  /// </param>
  /// <returns />
  [DispId(84019975)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AnnotationPlaneDefinitionsEnumerator CreateAnnotationPlaneDefinitionUsingIntents(
    [In] ObjectTypeEnum AnnotationType,
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent IntentOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object IntentTwo,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object IntentThree,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object XAxis);

  /// <summary>Method that returns an annotation plane definition for the given planar entity.&amp;nbsp;The object returned is not an annotation plane, but is the information that defines a plane and can be used to create an annotation plane when an annotation is created.</summary>
  /// <param name="Plane">
  ///     <summary>Input planar entity that the annotation plane will lie on.  The input object can be a planar face or work plane</summary>
  /// </param>
  /// <param name="XAxisDirection">
  ///     <summary>Input linear entity that defines the x-axis of the annotation plane.  If not provided a default orientation is determined.  A valid input object for the axis is a linear edge, work axis, 2D sketch line.</summary>
  /// </param>
  /// <returns />
  [DispId(84019976)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AnnotationPlaneDefinition CreateAnnotationPlaneDefinitionUsingPlane(
    [MarshalAs(UnmanagedType.IDispatch), In] object Plane,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object XAxisDirection);

  /// <summary>Read-only property that returns ModelCompositeAnnotations collection object.</summary>
  [DispId(84019977)]
  ModelCompositeAnnotations ModelCompositeAnnotations { [DispId(84019977), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns ModelGeneralNotes collection object.</summary>
  [DispId(84019978)]
  ModelGeneralNotes ModelGeneralNotes { [DispId(84019978), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the ModelDatums collection object.</summary>
  [DispId(84019979)]
  ModelDatums ModelDatums { [DispId(84019979), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the ModelWeldingSymbols collection object.</summary>
  [DispId(84019980)]
  ModelWeldingSymbols ModelWeldingSymbols { [DispId(84019980), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
