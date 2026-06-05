// Decompiled with JetBrains decompiler
// Type: Inventor.IntegerAssetValue
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The IntegerAssetValue object represents an integer value.  The value is returned as a Long and a Long should be used when setting the value.  This object also provides any limits that the value must meet to be valid.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("48D3D9AD-F3F0-41E8-B4D8-6DA2533CCFC9")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface IntegerAssetValue
{
  /// <summary>Read-only property returning kAssetValueObject indicating this object’s type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Read-only property that returns the parent Asset object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  Asset Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the name of this value as seen in the Material or Appearance Browser. This can change based on the current Inventor language.</summary>
  [DispId(50449665)]
  string DisplayName { [DispId(50449665), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the boolean flag that indicates if this asset value is read-only. If True any attempted edits will fail.</summary>
  [DispId(50449666)]
  bool IsReadOnly { [DispId(50449666), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the key name of the value. This name will remain constant for all languages and is the name used as input to the Item property or the Asset object.</summary>
  [DispId(50449667)]
  string Name { [DispId(50449667), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Read-only property that returns the data type that the Value property for this AssetValue object will return.</summary>
  [DispId(50449668)]
  AssetValueTypeEnum ValueType { [DispId(50449668), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the boolean flag that indicates if this value has any limits it must be within to be valid. If True, use the GetLimits method to get the limit values.</summary>
  [DispId(50450433)]
  bool HasLimits { [DispId(50450433), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that returns the limits for this value.</summary>
  /// <param name="HasLowLimit">
  ///     <summary>Output Boolean that indicates if there is a lower limit.  If False then the value of the LowLimit argument should be ignored.</summary>
  /// </param>
  /// <param name="LowLimit">
  ///     <summary>Output Long that is the lowest valid value.</summary>
  /// </param>
  /// <param name="HasHighLimit">
  ///     <summary>Output Boolean that indicates if there is an upper limit.  If False then the value of the HighLimit argument should be ignored.</summary>
  /// </param>
  /// <param name="HighLimit">
  ///     <summary>Output Long that is the upper valid value.</summary>
  /// </param>
  /// <returns />
  [DispId(50450434)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetLimits(out bool HasLowLimit, out int LowLimit, out bool HasHighLimit, out int HighLimit);

  /// <summary>Gets and sets this asset value.</summary>
  [DispId(50450435)]
  int Value { [DispId(50450435), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50450435), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the boolean flag that indicates if this value has multiple values or not.</summary>
  [DispId(50450436)]
  bool HasMultipleValues { [DispId(50450436), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the values associated with this asset value. HasMultipleValues property indicates if this property will be returning more than one value.</summary>
  [DispId(50450437)]
  int[] Values { [DispId(50450437), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4)] get; [DispId(50450437), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4), In] set; }
}
