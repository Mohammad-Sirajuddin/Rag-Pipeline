// Decompiled with JetBrains decompiler
// Type: Inventor.SketchHatchRegions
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

/// <summary>SketchHatchRegions Object.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("2AAB49B8-DD1A-49A1-9388-A312ABD85381")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface SketchHatchRegions : IEnumerable
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  SketchHatchRegion this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new SketchHatchRegion.&amp;nbsp;The new created SketchHatchRegion is returned.</summary>
  /// <param name="Profile">
  ///     <summary>Input Profile object that being hatched.</summary>
  /// </param>
  /// <param name="DrawingHatchPattern">
  ///     <summary>Optional input DrawingHatchPattern that specifies the hatch pattern. If this is left empty, the default pattern will be used for the sketch hatch region. If not provided the “ANSI 31” will be used. The “Solid” pattern can be used to set the color fill region.</summary>
  /// </param>
  /// <param name="Angle">
  ///     <summary>Optional input Double that defines the rotation angle of the hatch pattern in radians.</summary>
  /// </param>
  /// <param name="Scale">
  ///     <summary>Optional input Double that indicates the scale factor when applying the pattern.</summary>
  /// </param>
  /// <param name="Shift">
  ///     <summary>Optional input Double that specifies the distance to offset the hatch original hatch pattern position.</summary>
  /// </param>
  /// <param name="LineWeight">
  ///     <summary>Optional input Double that specifies the line weight in centimeters. A value of 0 indicates By Layer.</summary>
  /// </param>
  /// <param name="DoublePattern">
  ///     <summary>Optional input Boolean that specifies if a duplicate hatch pattern should be created that is perpendicular to the hatch pattern assigned to the sketch hatch region.</summary>
  /// </param>
  /// <param name="Color">
  ///     <summary>Optional input Color object that specifies the color for hatch pattern.  A value of Nothing indicates that the layer color should be used.</summary>
  /// </param>
  /// <returns />
  [DispId(84077825)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchHatchRegion Add(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DrawingHatchPattern,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Angle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Scale,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Shift,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object LineWeight,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DoublePattern,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Color);
}
