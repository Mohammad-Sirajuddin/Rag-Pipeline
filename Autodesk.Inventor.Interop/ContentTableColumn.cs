// Decompiled with JetBrains decompiler
// Type: Inventor.ContentTableColumn
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The ContentTableColumn object represents the column of the table associated with a particular content center family.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("20C36669-DC84-413C-84A7-4D0983BAD319")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ContentTableColumn
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets/Sets the display name of this column.</summary>
  [DispId(50422529)]
  string DisplayHeading { [DispId(50422529), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50422529), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that indicates the type of value defined for this column. Values this property can return are kIntegerType, kDoubleType, kStringType, and kBooleanType.</summary>
  [DispId(50422530)]
  ValueTypeEnum DataType { [DispId(50422530), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets/Sets the expression to use to automatically populate the rows of this column.</summary>
  [DispId(50422531)]
  object Expression { [DispId(50422531), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(50422531), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Method that gets the information associated with a custom expression. This method is only valid when the HasPropertyMap property returns True.</summary>
  /// <param name="PropertySetId">
  ///     <summary>Output String that specifies the name of the property set that contains the property. This is the name associated with the property set.</summary>
  /// </param>
  /// <param name="PropertyIdentifier">
  ///     <summary>Output String that identifies a property. This name of the property.</summary>
  /// </param>
  /// <returns />
  [DispId(50422532)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetPropertyMap([MarshalAs(UnmanagedType.BStr)] out string PropertySetId, [MarshalAs(UnmanagedType.BStr)] out string PropertyIdentifier);

  /// <summary>Method that sets the information associated with a custom expression.</summary>
  /// <param name="PropertySetId">
  ///     <summary>Input String that specifies the name of the property set that contains the property. This is the InternalName or Name associated with the property set.</summary>
  /// </param>
  /// <param name="PropertyIdentifier">
  ///     <summary>Input Variant that identifies a property. This can be a Long value that specifies the PropId of a property within the specified property set or the name of a property.</summary>
  /// </param>
  /// <returns />
  [DispId(50422533)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetPropertyMap([MarshalAs(UnmanagedType.BStr), In] string PropertySetId, [MarshalAs(UnmanagedType.Struct), In] object PropertyIdentifier);

  /// <summary>Method that removes any property mapping for this column.</summary>
  /// <returns />
  [DispId(50422537)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ClearPropertyMap();

  /// <summary>Property that indicates if this column is mapped to an iProperty.</summary>
  [DispId(50422534)]
  bool HasPropertyMap { [DispId(50422534), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50422539)]
  bool IsInvProperty { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50422539), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that gets and sets the name of this column.</summary>
  [DispId(50422535)]
  string InternalName { [DispId(50422535), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the ContentFamily object this column is associated with.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ContentFamily Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write Property that allows you to get and set the units of the column.</summary>
  [DispId(50422536)]
  object Units { [DispId(50422536), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(50422536), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Read-write Property that allows you to get and set the KeyWeight of the column.</summary>
  [DispId(50422538)]
  int KeyColumnOrder { [DispId(50422538), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50422538), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that returns True if the column is a custom column.</summary>
  [DispId(50422540)]
  bool IsCustom { [DispId(50422540), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
