// Decompiled with JetBrains decompiler
// Type: Inventor.Tolerance
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The Tolerance object represents information about tolerance.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("77B88412-A66B-43BE-BEE2-06CFE38B0C70")]
[ComImport]
public interface Tolerance
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns a constant specifying the tolerance type.</summary>
  [DispId(50377985)]
  ToleranceTypeEnum ToleranceType { [DispId(50377985), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns a constant specifying the upper variation from the nominal value in database units.</summary>
  [DispId(50377986)]
  double Upper { [DispId(50377986), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the lower variation from the nominal value in database units.</summary>
  [DispId(50377987)]
  double Lower { [DispId(50377987), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns a string specifying the hole tolerance.</summary>
  [DispId(50377988)]
  string HoleTolerance { [DispId(50377988), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the shaft tolerance.</summary>
  [DispId(50377989)]
  string ShaftTolerance { [DispId(50377989), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Method that sets the tolerance to the default value.</summary>
  /// <returns />
  [DispId(50377990)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToDefault();

  /// <summary>Method that sets the type of this tolerance to be a deviation tolerance.</summary>
  /// <param name="UpperTolerance">
  ///     <summary>Input Variant that defines the upper limit of the deviation.</summary>
  /// </param>
  /// <param name="LowerTolerance">
  ///     <summary>Input Variant that defines the lower limit of the deviation.</summary>
  /// </param>
  /// <returns />
  [DispId(50377991)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToDeviation([MarshalAs(UnmanagedType.Struct), In] object UpperTolerance, [MarshalAs(UnmanagedType.Struct), In] object LowerTolerance);

  /// <summary>Method that sets the type of this tolerance to be a fits tolerance.</summary>
  /// <param name="FitsToleranceType">
  ///     <summary>Input constant that specifies the type of tolerance.</summary>
  /// </param>
  /// <param name="HoleTolerance">
  ///     <summary>Input String that specifies the tolerance for the hole feature.</summary>
  /// </param>
  /// <param name="ShaftTolerance">
  ///     <summary>Input String that specifies the tolerance for the shaft.</summary>
  /// </param>
  /// <returns />
  [DispId(50377992)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToFits([In] ToleranceTypeEnum FitsToleranceType, [MarshalAs(UnmanagedType.BStr), In] string HoleTolerance, [MarshalAs(UnmanagedType.BStr), In] string ShaftTolerance);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50377993)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _SetToLimits([MarshalAs(UnmanagedType.Struct), In] object UpperTolerance, [MarshalAs(UnmanagedType.Struct), In] object LowerTolerance);

  /// <summary>Method that sets the type of this tolerance to be a limits tolerance.</summary>
  /// <param name="LimitsToleranceType">
  ///     <summary>constant Indicates the type of limits tolerance.</summary>
  /// </param>
  /// <param name="UpperTolerance">
  ///     <summary>Input Variant that defines the upper limit of the tolerance.</summary>
  /// </param>
  /// <param name="LowerTolerance">
  ///     <summary>Input Variant that defines the lower limit of the tolerance.</summary>
  /// </param>
  /// <returns />
  [DispId(50377997)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToLimits(
    [In] ToleranceTypeEnum LimitsToleranceType,
    [MarshalAs(UnmanagedType.Struct), In] object UpperTolerance,
    [MarshalAs(UnmanagedType.Struct), In] object LowerTolerance);

  [DispId(50377994)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToMinMax([In] ToleranceTypeEnum MinMaxToleranceType, [MarshalAs(UnmanagedType.Struct), In, Optional] object DeviationValue);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50377995)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToShowFits([In] ToleranceTypeEnum FitsToleranceType, [MarshalAs(UnmanagedType.BStr), In] string HoleOrShaftTolerance);

  /// <summary>Method that sets the type of this tolerance to be a symmetric tolerance.</summary>
  /// <param name="Tolerance">
  ///     <summary>Input Variant that specifies the tolerance.</summary>
  /// </param>
  /// <returns />
  [DispId(50377996)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToSymmetric([MarshalAs(UnmanagedType.Struct), In] object Tolerance);

  /// <summary>Sets the type of this tolerance to be a MIN type of tolerance.</summary>
  /// <returns />
  [DispId(50377998)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToMin();

  /// <summary>Sets the type of this tolerance to be a MAX type of tolerance.</summary>
  /// <returns />
  [DispId(50377999)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToMax();

  /// <summary>Sets the type of this tolerance to be a basic type of tolerance (only valid for drawing dimensions).</summary>
  /// <returns />
  [DispId(50378000)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToBasic();

  /// <summary>Sets the type of this tolerance to be a reference type of tolerance (only valid for drawing dimensions).</summary>
  /// <returns />
  [DispId(50378001)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToReference();
}
