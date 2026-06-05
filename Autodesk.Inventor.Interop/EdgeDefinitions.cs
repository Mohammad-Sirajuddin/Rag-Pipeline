// Decompiled with JetBrains decompiler
// Type: Inventor.EdgeDefinitions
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

/// <summary>The EdgeDefinitions collection provides access to existing EdgeDefinition objects and allows creation of new EdgeDefinition objects.</summary>
[Guid("7F842490-A580-4A3A-AF94-DF8E5D292A42")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface EdgeDefinitions : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  EdgeDefinition this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new EdgeDefinition within the associated SurfaceBodyDefinition.</summary>
  /// <param name="StartVertex">
  ///     <summary>Optional input VertexDefinition object that defines the start of the edge.</summary>
  /// </param>
  /// <param name="EndVertex">
  ///     <summary>Optional input VertexDefinition object that defines the end of the edge.</summary>
  /// </param>
  /// <param name="ModelSpaceCurve">
  ///     <summary>Optional input transient geometry curve object that defines the shape of this edge using 3d geometry in model space. Valid input is Arc3d, BsplineCurve, Circle, EllipseFull, EllipticalArc, LineSegment and Polyline3D.</summary>
  /// </param>
  /// <param name="ParameterSpaceCurveOne">
  ///     <summary>Optional input transient geometry curve object that defines the shape of this edge using 2d geometry in the parametric space of the surface defined by the FaceOne argument. Valid input is Arc2d, BsplineCurve2d, Circle2d, EllipseFull2d, EllipticalArc2d, LineSegment2d and Polyline2D.</summary>
  /// </param>
  /// <param name="FaceOne">
  ///     <summary>Optional input FaceDefinition object that either defines the parametric space that the curve provided in ParameterSpaceCurveOne argument is defined within or it defines the first of two faces to be intersected to calculate the edge.</summary>
  /// </param>
  /// <param name="ParameterSpaceCurveTwo">
  ///     <summary>Optional input transient geometry curve object that defines the shape of this edge using 2d geometry in the parametric space of the surface defined by the FaceOne argument. Valid input is Arc2d, BsplineCurve2d, Circle2d, EllipseFull2d, EllipticalArc2d, LineSegment2d and Polyline2D.</summary>
  /// </param>
  /// <param name="FaceTwo">
  ///     <summary>Optional input FaceDefinition object that either defines the parametric space that the curve provided in ParameterSpaceCurveTwo argument is defined within or it defines the second of two faces to be intersected to calculate the edge.</summary>
  /// </param>
  /// <returns />
  [DispId(50429697)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  EdgeDefinition Add(
    [MarshalAs(UnmanagedType.Interface), In] VertexDefinition StartVertex,
    [MarshalAs(UnmanagedType.Interface), In] VertexDefinition EndVertex,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ModelSpaceCurve,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ParameterSpaceCurveOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object FaceOne,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ParameterSpaceCurveTwo,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object FaceTwo);
}
