// Decompiled with JetBrains decompiler
// Type: Inventor.LoftSectionDimensions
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

/// <summary>The LoftSectionDimensions object is used to define the placed section dimensions for an area-graph type loft.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("F8FBACE4-75A7-4493-B2D8-492AC937F3E5")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface LoftSectionDimensions : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  LoftSectionDimension this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that specifies the number of LoftSectionDimension objects in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new LoftSectionDimension that represents a driven placed section for an area-graph type loft feature.</summary>
  /// <param name="Position">
  ///     <summary>Specifies the positional distance (from the starting section) of the placed section for an area-graph type loft feature. The valid range of values for this argument depends on the value of the PositionAsAbsoluteDistance argument. If the PositionAsAbsoluteDistance argument is True, then the value specified by this argument represents an absolute distance value (measured along the centerline of the loft from the starting section) and any Double value that represents this absolute distance can be specified. If the PositionAsAbsoluteDistance argument is False, then the value specified by this argument represents a proportional distance value (relative to the starting section). The valid range of values for the proportional distance is 0.0 to 1.0 (including 0.0 and 1.0). This proportional distance is defined as the absolute distance of the placed section from the starting section divided by the absolute distance of the ending section from the starting section where both the distances are measured along the centerline of the loft. For example, for a placed section that coincides with the starting section the value of the proportional distance will be 0.0 and for a placed section that coincides with the ending section the value of the proportional distance will be 1.0. For intermediate placed sections, the value of the proportional distance will be between 0.0 and 1.0.</summary>
  /// </param>
  /// <param name="PositionAsAbsoluteDistance">
  ///     <summary>Indicates whether the positional distance of the placed section for an area-graph type loft feature is specified as an absolute distance value. A value of True indicates that the positional distance (specified by the Position argument) of the placed section is specified as an absolute distance value (measured along the centerline of the loft from the starting section). A value of False indicates that the positional distance (specified by the Position argument) of the placed section is specified as a proportional distance value (relative to the starting section). This proportional distance is defined as the absolute distance of the placed section from the starting section divided by the absolute distance of the ending section from the starting section where both the distances are measured along the centerline of the loft. For example, for a placed section that coincides with the starting section the value of the proportional distance will be 0.0 and for a placed section that coincides with the ending section the value of the proportional distance will be 1.0. For intermediate placed sections, the value of the proportional distance will be between 0.0 and 1.0. If no value is explicitly specified, a default value of False will be assumed to indicate that positional distance is specified as a proportional distance value.</summary>
  /// </param>
  /// <returns />
  [DispId(83992321)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  LoftSectionDimension AddDrivenSection([In] double Position, [In] bool PositionAsAbsoluteDistance = false);

  /// <summary>Method that creates a new LoftSectionDimension that represents a driving placed section for an area-graph type loft feature.</summary>
  /// <param name="Position">
  ///     <summary>Specifies the positional distance (from the starting section) of the placed section for an area-graph type loft feature. The valid range of values for this argument depends on the value of the PositionAsAbsoluteDistance argument. If the PositionAsAbsoluteDistance argument is True, then the value specified by this argument represents an absolute distance value (measured along the centerline of the loft from the starting section) and any Double value that represents this absolute distance can be specified. If the PositionAsAbsoluteDistance argument is False, then the value specified by this argument represents a proportional distance value (relative to the starting section). The valid range of values for the proportional distance is 0.0 to 1.0 (including 0.0 and 1.0). This proportional distance is defined as the absolute distance of the placed section from the starting section divided by the absolute distance of the ending section from the starting section where both the distances are measured along the centerline of the loft. For example, for a placed section that coincides with the starting section the value of the proportional distance will be 0.0 and for a placed section that coincides with the ending section the value of the proportional distance will be 1.0. For intermediate placed sections, the value of the proportional distance will be between 0.0 and 1.0.</summary>
  /// </param>
  /// <param name="Size">
  ///     <summary>Specifies the size of the placed section for an area-graph type loft feature. The specified value will either represent an absolute area value or a scale factor value depending on the value of the SizeAsScaleFactor argument. If the SizeAsScaleFactor argument is True, then the value specified by this argument represents a scale factor for the size of the placed section (i.e. by what scale factor should the placed section be re-sized from its default size). For example, for a placed section whose area needs to be the same as its default size, the value of the scale factor will be 1.0 and for a placed section whose area needs to be half the default size, the value of the scale factor will be 0.5. If the SizeAsScaleFactor argument is False, then the value specified by this argument represents the absolute area of the placed section.</summary>
  /// </param>
  /// <param name="PositionAsAbsoluteDistance">
  ///     <summary>Indicates whether the positional distance of the placed section for an area-graph type loft feature is specified as an absolute distance value. A value of True indicates that the positional distance (specified by the Position argument) of the placed section is specified as an absolute distance value (measured along the centerline of the loft from the starting section). A value of False indicates that the positional distance (specified by the Position argument) of the placed section is specified as a proportional distance value (relative to the starting section). This proportional distance is defined as the absolute distance of the placed section from the starting section divided by the absolute distance of the ending section from the starting section where both the distances are measured along the centerline of the loft. For example, for a placed section that coincides with the starting section the value of the proportional distance will be 0.0 and for a placed section that coincides with the ending section the value of the proportional distance will be 1.0. For intermediate placed sections, the value of the proportional distance will be between 0.0 and 1.0. If no value is explicitly specified, a default value of False will be assumed to indicate that positional distance is specified as a proportional distance value.</summary>
  /// </param>
  /// <param name="SizeAsScaleFactor">
  ///     <summary>Indicates whether the size of the placed section for an area-graph type loft feature is specified as a scale factor with respect to its default size. A value of True indicates that the size (specified by the Size argument) of the placed section is specified in terms of a scale factor with respect to its default size. For example, for a placed section whose area needs to be the same as its default size, the value of the scale factor will be 1.0 and for a placed section whose area needs to be half the default size, the value of the scale factor will be 0.5. A value of False indicates that the size (specified by the Size argument) of the placed section is specified as an absolute area value. If no value is explicitly specified, a default value of False will be assumed to indicate that that the size of the placed section is specified as an absolute area value.</summary>
  /// </param>
  /// <returns />
  [DispId(83992322)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  LoftSectionDimension AddDrivingSection(
    [In] double Position,
    [In] double Size,
    [In] bool PositionAsAbsoluteDistance = false,
    [In] bool SizeAsScaleFactor = false);
}
