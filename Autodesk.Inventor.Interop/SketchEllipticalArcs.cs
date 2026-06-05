// Decompiled with JetBrains decompiler
// Type: Inventor.SketchEllipticalArcs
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

/// <summary>The SketchEllipticalArcs object provides access to all the objects in a sketch. See the article in the overviews section.</summary>
[Guid("C173A089-012F-11D5-8DEA-0010B541CAA8")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface SketchEllipticalArcs : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  SketchEllipticalArc this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new sketch elliptical arc.</summary>
  /// <param name="CenterPoint">
  ///     <summary>Input object that defines the center point. This can be either a SketchPoint or Point2d object. In the case where a SketchPoint object is input, the ellipse will be attached to the point.</summary>
  /// </param>
  /// <param name="MajorAxisVector">
  ///     <summary>Input UnitVector2d that defines the direction of the major axis.</summary>
  /// </param>
  /// <param name="MajorRadius">
  ///     <summary>Input Double that defines the major radius in centimeters.</summary>
  /// </param>
  /// <param name="MinorRadius">
  ///     <summary>Input Double that defines the minor radius in centimeters.</summary>
  /// </param>
  /// <param name="StartAngle">
  ///     <summary>Input Double that defines the start angle in radians. The start angle is defined with respect to the major axis.</summary>
  /// </param>
  /// <param name="SweepAngle">
  ///     <summary>Input Double that defines the sweep angle in radians. The sweep is in a counter-clockwise direction from the start angle.</summary>
  /// </param>
  /// <returns />
  [DispId(83904513)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchEllipticalArc Add(
    [MarshalAs(UnmanagedType.IDispatch), In] object CenterPoint,
    [MarshalAs(UnmanagedType.Interface), In] UnitVector2d MajorAxisVector,
    [In] double MajorRadius,
    [In] double MinorRadius,
    [In] double StartAngle,
    [In] double SweepAngle);
}
