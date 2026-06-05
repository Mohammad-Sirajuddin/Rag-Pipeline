// Decompiled with JetBrains decompiler
// Type: Inventor.ModelDatums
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

/// <summary>ModelDatums Object.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("E677C0A8-70E7-4098-8282-4E08E5350CD7")]
[ComImport]
public interface ModelDatums : IEnumerable
{
  [DispId(84080132)]
  Inventor.Application _Application { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(84080132), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  ModelDatum this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a model datum.</summary>
  /// <param name="Definition">
  ///     <summary>Input ModelDatumDefinition object that defines the model datum to be created.</summary>
  /// </param>
  /// <returns />
  [DispId(84080129)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ModelDatum Add([MarshalAs(UnmanagedType.Interface), In] ModelDatumDefinition Definition);

  /// <summary>Method that creates a model datum definition.</summary>
  /// <param name="DatumTargetPoints">
  ///                 <summary>Input ObjectCollection including the points that define the datum target points. Valid entities for the datum target points are:
  /// WorkPoint
  /// SketchPoint(the SketchPoint should be on the sketch that was created from a planar Face)
  /// GeometryIntent (When GeometryIntent is provided, the point should be on a planar Face. The GeometryIntent object can be created using the CreateGeometryIntent method on the PartComponentDefinition or AssemblyComponentDefinition object.).
  /// 
  /// When provide the datum target points base on WorkPoint, the WorkPoint objects can not be on the same plane, and no datum target points base on other type of object can be provided. When provide the datum target points base on planar Face, all the datum target points should attach to the same Face or the Faces that are coplanar and from the same feature. When provide SketchPoint as datum target points they should be from the same planar sketch and the sketch should depend on a planar Face.</summary>
  ///             </param>
  /// <param name="DatumTargetPlanes">
  ///     <summary>Optional input ObjectCollection including the AnnotationPlaneDefinition objects that define the datum target planes that control the datum target texts’ orientation.</summary>
  /// </param>
  /// <param name="DatumTargetTextPositions">
  ///     <summary>Optional input ObjectCollection including the Point objects that define the datum target texts’ positions.</summary>
  /// </param>
  /// <param name="DatumTargetIndices">
  ///     <summary>Optional input Long array to specify the indices of the datum targets. The item count of this array should be the same as the item count of the DatumTargetPoints.</summary>
  /// </param>
  /// <param name="DatumTargetType">
  ///     <summary>Optional input the ModelDatumTargetTypeEnum that specifies the datum target type. If not specified the default ModelDatumTargetTypePoint is used.</summary>
  /// </param>
  /// <param name="DatumTargetAreaValueOne">
  ///     <summary>Optional input Double array that specifies the datum target area size. If not specified the default values will be used. If the DatumTargetType is specified as kModelDatumTargetTypeCircle the values indicate the area diameter, If the DatumTargetType is kModelDatumTargetTypeRectangle the values indicate the area width. For other DatumTargetType values this is ignored.</summary>
  /// </param>
  /// <param name="DatumTargetAreaValueTwo">
  ///     <summary>Optional input Double array that specifies the datum target area size. If not specified the default values will be used. If the DatumTargetType is specified as kModelDatumTargetTypeRectangle the values indicate the area height. For other DatumTargetType values this is ignored.</summary>
  /// </param>
  /// <param name="DatumText">
  ///     <summary>Optional input String that specifies the datum label. If not specified an available label will be used.</summary>
  /// </param>
  /// <returns />
  [DispId(84080130)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ModelDatumDefinition CreateDefinition(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection DatumTargetPoints,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DatumTargetPlanes,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DatumTargetTextPositions,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DatumTargetIndices,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DatumTargetType,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DatumTargetAreaValueOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DatumTargetAreaValueTwo,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DatumText);

  /// <summary>Returns a string value that indicates an unused datum text.</summary>
  [DispId(84080131)]
  string NextAvailableDatumText { [DispId(84080131), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }
}
