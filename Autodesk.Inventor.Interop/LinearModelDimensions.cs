// Decompiled with JetBrains decompiler
// Type: Inventor.LinearModelDimensions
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

/// <summary>The LinearModelDimensions collection object provides access to all of the linear model dimensions in a part or assembly and provides functionality to create new linear dimensions.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("D60D7065-70F2-4E41-AE17-17E36EE573DF")]
[ComImport]
public interface LinearModelDimensions : IEnumerable
{
  [DispId(84020995)]
  Inventor.Application _Application { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(84020995), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  LinearModelDimension this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a linear dimension.</summary>
  /// <param name="Definition">
  ///     <summary>Input LinearModelDimensionDefinition object that defines the dimension to be created.</summary>
  /// </param>
  /// <returns />
  [DispId(84020993)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  LinearModelDimension Add([MarshalAs(UnmanagedType.Interface), In] LinearModelDimensionDefinition Definition);

  /// <summary>Method that creates a linear dimension definition.&amp;nbsp;This is a not a linear dimension but an object that encapsulates all of the information that defines a dimension.&amp;nbsp;You use the methods an properties of this object to define the dimension you want to create and then provide it as input to the Add method.</summary>
  /// <param name="IntentOne">
  ///                 <summary>Input GeometryIntent object that defines the first geometry to dimension to. The GeometryIntent object can be created using the CreateGeometryIntent method on the PartComponentDefinition or AssemblyComponentDefinition object.
  /// Valid entity combinations for the IntentOne and IntentTwo arguments are:
  /// Two points.
  /// Two linear entities. (Non-parallel lines will result in an angular dimension.)
  /// A linear entity and a point.
  /// A point and a linear entity.
  /// One linear entity.
  /// One circular entity (with DimensionType set to kAlignedDimensionType for chord length and kArcLengthDimensionType for arc length)</summary>
  ///             </param>
  /// <param name="IntentTwo">
  ///     <summary>Input entity that specifies the second geometry to dimension. In the cases where there is only one entity needed this argument should be set to Nothing (null);</summary>
  /// </param>
  /// <param name="AnnotationPlaneDefinition">
  ///     <summary>Input AnnotationPlaneDefinition object that defines the annotation plane the annotation will be created on.  An existing annotation plane can be specified by using the AnnotationPlaneDefinition object associated with the existing annotation plane.</summary>
  /// </param>
  /// <param name="TextPosition">
  ///     <summary>Input Point object that specifies the position of the dimension text.  The point will be projected onto the orientation plane.</summary>
  /// </param>
  /// <param name="DimensionType">
  ///                 <summary>Input DimensionTypeEnum that specifies the linear dimension type. Valid values (based on the input intents) are kAlignedDimensionType, kHorizontalDimensionType, kVerticalDimensionType, kArcLengthDimensionType, kSymmetricDimensionType, kDiametricDimensionType, and kArcLengthDimensionType
  /// An error will occur if the specified type is invalid for the input intents. For instance, kSymmetricDimensionType &amp; kDiametricDimensionType are valid only when two intents are providedone intent is provided as input. the first intent (an edge) is specified. kArcLengthDimensionType is only valid if two intents are supplied and they represent end points of an arc or a single intent is supplied and it represents an arc.</summary>
  ///             </param>
  /// <returns />
  [DispId(84020994)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  LinearModelDimensionDefinition CreateDefinition(
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent IntentOne,
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent IntentTwo,
    [MarshalAs(UnmanagedType.Interface), In] AnnotationPlaneDefinition AnnotationPlaneDefinition,
    [MarshalAs(UnmanagedType.Interface), In] Point TextPosition,
    [In] DimensionTypeEnum DimensionType);
}
