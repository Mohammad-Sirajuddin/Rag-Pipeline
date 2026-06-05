// Decompiled with JetBrains decompiler
// Type: Inventor.RadiusModelDimensions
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

/// <summary>The RadiusModelDimensions collection object provides access to all of the radial model dimensions in a part or assembly and provides functionality to create new radius dimensions.</summary>
[Guid("7C6BCC40-95D1-4B47-AE7F-A5EBFEF95851")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface RadiusModelDimensions : IEnumerable
{
  [DispId(84022275)]
  Inventor.Application _Application { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(84022275), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property returning kRadiusModelDimensionsObject indicating this objects type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  RadiusModelDimension this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates an angular dimension.</summary>
  /// <param name="Definition">
  ///     <summary>Input RadiusModelDimensionDefinition object that defines the dimension to be created.</summary>
  /// </param>
  /// <returns />
  [DispId(84022273)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RadiusModelDimension Add([MarshalAs(UnmanagedType.Interface), In] RadiusModelDimensionDefinition Definition);

  /// <summary>Method that creates a radius dimension definition.&amp;nbsp;This is a not a radius dimension but an object that encapsulates all of the information that defines a dimension.&amp;nbsp;You use the methods an properties of this object to define the dimension you want to create and then provide it as input to the Add method.</summary>
  /// <param name="Intent">
  ///     <summary>Input GeometryIntent object that defines the geometry to dimension to.  For a radius dimension this can be a circular edge, cylindrical face, sketch arc, or sketch circle.</summary>
  /// </param>
  /// <param name="AnnotationPlaneDefinition">
  ///     <summary>Input AnnotationPlaneDefinition object that defines the annotation plane the annotation will be created on.  An existing annotation plane can be specified by using the AnnotationPlaneDefinition object associated with the existing annotation plane.</summary>
  /// </param>
  /// <param name="LandingPosition">
  ///     <summary>Input Point object that specifies the landing position of the dimension.  The point will be projected onto the orientation plane.</summary>
  /// </param>
  /// <returns />
  [DispId(84022274)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RadiusModelDimensionDefinition CreateDefinition(
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent Intent,
    [MarshalAs(UnmanagedType.Interface), In] AnnotationPlaneDefinition AnnotationPlaneDefinition,
    [MarshalAs(UnmanagedType.Interface), In] Point LandingPosition);
}
