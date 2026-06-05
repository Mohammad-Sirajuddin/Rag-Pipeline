// Decompiled with JetBrains decompiler
// Type: Inventor.ModelFeatureControlFrameRows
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

/// <summary>Object provides access to all rows of a feature control frame in a part or assembly.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("181A614B-8F7D-4E15-BCF9-08ECC5F225E2")]
[ComImport]
public interface ModelFeatureControlFrameRows : IEnumerable
{
  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  ModelFeatureControlFrameRow this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that adds a row to the feature control frame.</summary>
  /// <param name="GeometricCharacteristic">
  ///     <summary>Input GeometricCharacteristicEnum that specifies the geometric characteristic symbol for the row.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Input Double that specifies the tolerance associated with this geometric characteristic.  For length values the units for the value is always centimeters and for angles the value is always radians.  The actual displayed value will use the units and precision specified by the style.</summary>
  /// </param>
  /// <param name="ToleranceModifierPrefix">
  ///     <summary>Optional input GDTSymbolEnum that specifies a symbol to use as a prefix for the tolerance. For example, the n symbol is used when the tolerance zone is cylindrical.</summary>
  /// </param>
  /// <param name="ToleranceMaterialCondition">
  ///     <summary>Optional input GDTSymbolEnum that specifies a symbol to use as material condition for the tolerance. For example, the m symbol is used to specify maximum material condition. Valid values for this argument are kGDTNoSymbol, kGDTMaximumMaterialCondition and kGDTLeastMaterialCondition.</summary>
  /// </param>
  /// <param name="PrimaryDatumIdentifier">
  ///     <summary>Optional input ModelDatumIdentifier object that specifies the primary datum reference. If the geometric characteristic is kStraightness, kFlatness, kCircularity, or kCylindricity no datum identifiers are needed and the datum arguments will be ignored.</summary>
  /// </param>
  /// <param name="PrimaryDatumModifier">
  ///     <summary>Optional input GDTSymbolEnum enum value that specifies the material condition symbol to append to the primary datum. For example, the m symbol is used to specify maximum material condition. The PrimaryDatumIdentifier argument must be specified for this argument to be used.</summary>
  /// </param>
  /// <param name="SecondaryDatumIdentifier">
  ///     <summary>Optional input ModelDatumIdentifier object that specifies the secondary datum reference. The first datum identifier must be specified before the secondary will be used.</summary>
  /// </param>
  /// <param name="SecondaryDatumModifier">
  ///     <summary>Optional input GDTSymbolEnum enum value that specifies the material condition symbol to append to the secondary datum. For example, the m symbol is used to specify maximum material condition. The SecondaryDatumIdentifier argument must be specified for this argument to be used.</summary>
  /// </param>
  /// <param name="TertiaryDatumIdentifier">
  ///     <summary>Optional input ModelDatumIdentifier object that specifies the tertiary datum reference.  The first and second datum identifiers must be specified before the tertiary will be used.</summary>
  /// </param>
  /// <param name="TertiaryDatumModifier">
  ///     <summary>Optional input GDTSymbolEnum enum value that specifies the material condition symbol to append to the tertiary datum. For example, the m symbol is used to specify maximum material condition. The TertiaryDatumIdentifier argument must be specified for this argument to be used.</summary>
  /// </param>
  /// <returns />
  [DispId(84030465)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ModelFeatureControlFrameRow Add(
    [In] GeometricCharacteristicEnum GeometricCharacteristic,
    [In] double Tolerance,
    [In] GDTSymbolEnum ToleranceModifierPrefix = GDTSymbolEnum.kGDTNoSymbol,
    [In] GDTSymbolEnum ToleranceMaterialCondition = GDTSymbolEnum.kGDTNoSymbol,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object PrimaryDatumIdentifier,
    [In] GDTSymbolEnum PrimaryDatumModifier = GDTSymbolEnum.kGDTNoSymbol,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object SecondaryDatumIdentifier,
    [In] GDTSymbolEnum SecondaryDatumModifier = GDTSymbolEnum.kGDTNoSymbol,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TertiaryDatumIdentifier,
    [In] GDTSymbolEnum TertiaryDatumModifier = GDTSymbolEnum.kGDTNoSymbol);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(84030466)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ModelFeatureControlFrameRow Add2(
    [In] GeometricCharacteristicEnum GeometricCharacteristic,
    [In] double Tolerance,
    [In] GDTSymbolEnum ToleranceModifierPrefix = GDTSymbolEnum.kGDTNoSymbol,
    [In] GDTSymbolEnum ToleranceMaterialCondition = GDTSymbolEnum.kGDTNoSymbol,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DatumReferenceFrame);
}
