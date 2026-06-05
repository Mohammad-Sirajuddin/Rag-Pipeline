// Decompiled with JetBrains decompiler
// Type: Inventor.DiameterModelDimensions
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

/// <summary>The DiameterModelDimensions collection object provides access to all of the diameter model dimensions in a part or assembly and provides functionality to create new diameter dimensions.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("17BE1D0D-0A2B-4A92-9CB2-A9725D391143")]
[ComImport]
public interface DiameterModelDimensions : IEnumerable
{
  [DispId(84022531)]
  Inventor.Application _Application { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(84022531), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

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
  DiameterModelDimension this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a diameter dimension.</summary>
  /// <param name="Definition">
  ///     <summary>Input DiameterModelDimensionDefinition object that defines the dimension to be created.</summary>
  /// </param>
  /// <returns />
  [DispId(84022529)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DiameterModelDimension Add([MarshalAs(UnmanagedType.Interface), In] DiameterModelDimensionDefinition Definition);

  /// <summary>Method that creates a diameter dimension definition.&amp;nbsp;This is a not a diameter dimension but an object that encapsulates all of the information that defines a dimension.&amp;nbsp;You use the methods and properties of this object to define the dimension you want to create and then provide it as input to the Add method.</summary>
  /// <param name="Intent">
  ///     <summary>Input GeometryIntent object that defines the geometry to dimension to.  For a diameter dimension this can be a circular edge, cylindrical face, sketch arc, or sketch circle.</summary>
  /// </param>
  /// <param name="AnnotationPlaneDefinition">
  ///     <summary>Input AnnotationPlaneDefinition object that defines the annotation plane the annotation will be created on.  An existing annotation plane can be specified by using the AnnotationPlaneDefinition object associated with the existing annotation plane.</summary>
  /// </param>
  /// <param name="LandingPosition">
  ///     <summary>Input Point object that specifies the landing position of the dimension.  The point will be projected onto the orientation plane.</summary>
  /// </param>
  /// <returns />
  [DispId(84022530)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DiameterModelDimensionDefinition CreateDefinition(
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent Intent,
    [MarshalAs(UnmanagedType.Interface), In] AnnotationPlaneDefinition AnnotationPlaneDefinition,
    [MarshalAs(UnmanagedType.Interface), In] Point LandingPosition);
}
