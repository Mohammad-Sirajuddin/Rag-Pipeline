// Decompiled with JetBrains decompiler
// Type: Inventor.AngularModelDimensions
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

/// <summary>The AngularModelDimensions collection object provides access to all of the angular model dimensions in a part or assembly and provides functionality to create new angular dimensions.</summary>
[Guid("29C4F94E-2656-4727-8510-2B0DAF6FCEFE")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface AngularModelDimensions : IEnumerable
{
  [DispId(84022019)]
  Inventor.Application _Application { [DispId(84022019), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  AngularModelDimension this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates an angular dimension.</summary>
  /// <param name="Definition">
  ///     <summary>Input AngularModelDimensionDefinition object that defines the dimension to be created.</summary>
  /// </param>
  /// <returns />
  [DispId(84022017)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AngularModelDimension Add([MarshalAs(UnmanagedType.Interface), In] AngularModelDimensionDefinition Definition);

  /// <summary>Method that creates an angular dimension definition.&amp;nbsp;This is a not an angular dimension but an object that encapsulates all of the information that defines a dimension.&amp;nbsp;You use the methods an properties of this object to define the dimension you want to create and then provide it as input to the Add method.</summary>
  /// <param name="IntentOne">
  ///                 <summary>Input GeometryIntent object that defines the first geometry to dimension to. The GeometryIntent object can be created using the CreateGeometryIntent method on the PartComponentDefinition or AssemblyComponentDefinition object.
  /// Valid entity combinations for the IntentOne, IntentTwo, and IntentThree arguments are:
  /// Three points (Vertex, WorkPoint, SketchPoint, or SketchPoint3D objects)
  /// Two linear entities (linear Edge, WorkAxis, SketchLine, SketchLine3D)
  /// A plane (planar face or work plane) and a linear entity (linear Edge, WorkAxis, SketchLine, SketchLine3D).
  /// 
  /// Two planes (planar face or work plane)</summary>
  ///             </param>
  /// <param name="IntentTwo">
  ///     <summary>Input entity that specifies the second geometry to dimension. In the cases where the second entity is not needed this argument should be set to Nothing (null).</summary>
  /// </param>
  /// <param name="IntentThree">
  ///     <summary>Input entity that specifies the third geometry to dimension. In the cases where the third entity is not needed this argument should be set to Nothing (null).</summary>
  /// </param>
  /// <param name="AnnotationPlaneDefinition">
  ///     <summary>Input AnnotationPlaneDefinition object that defines the annotation plane the annotation will be created on.  An existing annotation plane can be specified by using the AnnotationPlaneDefinition object associated with the existing annotation plane.</summary>
  /// </param>
  /// <param name="TextPosition">
  ///     <summary>Input Point object that specifies the position of the dimension text.  The point will be projected onto the orientation plane.</summary>
  /// </param>
  /// <returns />
  [DispId(84022018)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AngularModelDimensionDefinition CreateDefinition(
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent IntentOne,
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent IntentTwo,
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent IntentThree,
    [MarshalAs(UnmanagedType.Interface), In] AnnotationPlaneDefinition AnnotationPlaneDefinition,
    [MarshalAs(UnmanagedType.Interface), In] Point TextPosition);
}
