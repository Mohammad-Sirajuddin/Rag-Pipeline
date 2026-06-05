// Decompiled with JetBrains decompiler
// Type: Inventor.DSValueGraph
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The DSValueGraph object represents the graph that defines  a value at various time steps.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("7771DA57-AFDF-4E9A-9055-1CAA9B9CFFE5")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface DSValueGraph
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that returns the interpolation method used for the specified curve segment.&amp;nbsp;A curve segment is defined as the curve between two of the value points.&amp;nbsp;There are PointCount-1 segments.</summary>
  /// <param name="SegmentIndex">
  ///     <summary>Input index value of the segment to get the interpolation information for.  This must be a value of 1 to PointCount-1.</summary>
  /// </param>
  /// <param name="InterpolationType">
  ///     <summary>The type of interpolation used for this curve segment.</summary>
  /// </param>
  /// <param name="AdditionalInfo">
  ///     <summary>Additional information used to define the shape of the segment for certain interpolation types.</summary>
  /// </param>
  /// <returns />
  [DispId(100702977)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetSegmentInterpolationType(
    [In] int SegmentIndex,
    out DSGraphInterpolationTypeEnum InterpolationType,
    [MarshalAs(UnmanagedType.Interface)] out NameValueMap AdditionalInfo);

  /// <summary>Gets the values in the graph.&amp;nbsp;The array consists of time-value pairs.&amp;nbsp;The unit type of the value will vary depending on the type of value this result represents.</summary>
  /// <param name="TimeValueArray">
  ///     <summary>Output Double array that contains the time-value pairs.  The first value (x) is the time in seconds and should be a value within the range of the simulation.  The second value (y) is the value for whatever is being defined.  The units for this value depend on what is being set.  For example, setting the velocity of a linear motion is always expressed in the database length unit of centimeters and the time unit of seconds.</summary>
  /// </param>
  /// <returns />
  [DispId(100702978)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetValueArray([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] TimeValueArray);

  /// <summary>Gets the number of points in the graph.</summary>
  [DispId(100702979)]
  int PointCount { [DispId(100702979), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Sets the interpolation method used for the specified curve segment.&amp;nbsp;A curve segment is defined as the curve between two of the value points.&amp;nbsp;There are PointCount-1 segments.</summary>
  /// <param name="SegmentIndex">
  ///     <summary>Input index value of the segment to set the interpolation information for.  This must be a value of 1 to PointCount-1.</summary>
  /// </param>
  /// <param name="InterpolationType">
  ///     <summary>The type of interpolation to use for this curve segment.</summary>
  /// </param>
  /// <param name="AdditionalInfo">
  ///     <summary>Additional information used to define the shape of the segment for certain interpolation types.</summary>
  /// </param>
  /// <returns />
  [DispId(100702980)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetSegmentInterpolationType(
    [In] int SegmentIndex,
    [In] DSGraphInterpolationTypeEnum InterpolationType,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap AdditionalInfo);

  [DispId(100702981)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetValueUsingArray(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In] ref double[] TimeValueArray,
    [In] DSGraphInterpolationTypeEnum InterpolationType = DSGraphInterpolationTypeEnum.kLinearRampInterpolationType);
}
