// Decompiled with JetBrains decompiler
// Type: Inventor.PartsListFilterSettings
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

/// <summary>PartsListFilterSettings Object.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("AB2774F4-A381-4BEF-8204-2D10ED650D1C")]
[ComImport]
public interface PartsListFilterSettings : IEnumerable
{
  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  PartsListFilterItem this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that returns the specified PartsListFilterItem object from the collection.</summary>
  /// <param name="PartsListFilterItemType">
  ///     <summary>Input PartsListFilterItemTypeEnum value that specifies the PartsListFilterItem to add. If the same type item already exists, this returns an error.</summary>
  /// </param>
  /// <param name="Options">
  ///                 <summary>Optional input NameValueMap that specifies the options to set. Below are valid values: OptionsApplied to
  /// Name = “StandardContentOnly”. Value = Boolean value that specifies whether to show only the standard content or not.kStandardContentFilterItem
  /// Name = “PurchasedItemsOnly”. Value = Boolean value that specifies whether to show the purchased items only.kPurchasedItemsFilterItem
  /// Name = “ItemNumberRange”. Value = String value that specifies the item number range(e.g.:1,3,7-10 ). kItemNumberRangeFilterItem
  /// Name = “AssemblyViewRepresentation”. Value = DesignViewRepresentation object that specifies the assembly design view representation. AssemblyViewRepresentation
  /// Name = “LimitQTYToVisibleComponentsOnly”. Value = Boolean value that specifies whether limit QTY to visible components only.AssemblyViewRepresentation </summary>
  ///             </param>
  /// <returns />
  [DispId(117506817)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PartsListFilterItem Add(
    [In] PartsListFilterItemTypeEnum PartsListFilterItemType,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);

  /// <summary>Read-write property that gets and sets whether the filter settings is enabled or not.</summary>
  [DispId(117506818)]
  bool Enabled { [DispId(117506818), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117506818), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [DispId(2130706436 /*0x7F000004*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PartsListFilterItem get__Item([In] int Index);
}
