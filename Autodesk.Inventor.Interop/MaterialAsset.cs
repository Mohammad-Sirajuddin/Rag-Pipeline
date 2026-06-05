// Decompiled with JetBrains decompiler
// Type: Inventor.MaterialAsset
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

/// <summary>The MaterialAsset object is derived from the Asset object and represents a material.  A material is a simple asset that references an appearance and a physical properties asset.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("A095B86B-84EF-4364-888E-1F6F03EAA73F")]
[ComImport]
public interface MaterialAsset : IEnumerable
{
  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  AssetValue this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Read-only property that returns the parent object of this asset.&amp;nbsp;This can return an AssetLibrary, or Document object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the data type that returns whether this is an appearance, physical properties, or material asset.</summary>
  [DispId(50448641)]
  AssetTypeEnum AssetType { [DispId(50448641), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the category that this asset is a member of. A value of Nothing indicates this asset is not a member of a category. A value of Nothing is also returned when an Asset is associated with a document, rather than a library. Categories don’t exist in a documen.</summary>
  [DispId(50448642)]
  AssetCategory Category { [DispId(50448642), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50448642), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets the name of the category this Asset is designated to be in. This can include the the category and subcategories which are delimited by a colon.</summary>
  [DispId(50448652)]
  string CategoryName { [DispId(50448652), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Method that copies this asset to the specified target and returns the new asset.&amp;nbsp;A failure will occur if you attempt to copy it to the location where it already exists.</summary>
  /// <param name="Target">
  ///                 <summary>Input Variant value that specifies the target where the asset should be copied. Valid values are:
  /// AssetLibrary object - Copied to the asset library, assuming the library is not read only.
  /// AssetCategory object - Copied to the category, assuming the associated library is not read-only.
  /// Document object - Copied to the specified document.
  /// The String “Favorites” - Copies it to the Favorites list of assets.</summary>
  ///             </param>
  /// <param name="ReplaceExisting">
  ///     <summary>Optional input Boolean that specifies whether replace the existing asset if an asset of the same name exists. If set to False, and an asset of the same name exists, this method creates a duplicate asset and returns the new asset. If the asset is a material asset that specify this value will either replace the existing material asset and its referenced appearance and physical assets, or duplicate all of them.</summary>
  /// </param>
  /// <returns />
  [DispId(50448643)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Asset CopyTo([MarshalAs(UnmanagedType.Struct), In] object Target, [MarshalAs(UnmanagedType.Struct), In, Optional] object ReplaceExisting);

  /// <summary>Method that deletes this asset from the library.&amp;nbsp;An asset can only be deleted if it is not currently being used, which you can determine using the IsUsed property.</summary>
  /// <returns />
  [DispId(50448644)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Gets and sets the name of this asset as seen in the Material or Appearance Browser.</summary>
  [DispId(50448645)]
  string DisplayName { [DispId(50448645), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50448645), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Method that creates a copy of this asset within the document using a new display name. This method is only valid when called on an asset that is owned by a document. A failure will occur if you attempt to copy an asset that isn’t owned by a document and if the.</summary>
  /// <param name="NewDisplayName">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50448646)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Asset Duplicate([MarshalAs(UnmanagedType.Struct), In, Optional] object NewDisplayName);

  [DispId(50448647)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _GetProteinAsset([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1)] out byte[] assetBinary, [MarshalAs(UnmanagedType.BStr)] out string referenceLabel);

  /// <summary>Gets the boolean flag that indicates if this asset is read-only. If True any attempted edits will fail.</summary>
  [DispId(50448648)]
  bool IsReadOnly { [DispId(50448648), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the boolean flag that indicates if this asset is being used in the document or in a material definition.</summary>
  [DispId(50448649)]
  bool IsUsed { [DispId(50448649), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the key name of the asset. This name will remain constant for all languages and is the name used as input to the Item property.</summary>
  [DispId(50448650)]
  string Name { [DispId(50448650), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the flag that indicates if this asset has texture.</summary>
  [DispId(50448651)]
  bool HasTexture { [DispId(50448651), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the local type of this asset. This is applicable to appearance asset.</summary>
  [DispId(50448653)]
  AssetLocalTypeEnum LocalType { [DispId(50448653), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the appearance associated with the material. When assigning an appearance, the appearance must exist in the same document as the material.</summary>
  [DispId(50448897)]
  Asset AppearanceAsset { [DispId(50448897), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50448897), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the physical properties associated with the material. When assigning physical properties, the physical properties asset must exist in the same document as the material.</summary>
  [DispId(50448898)]
  Asset PhysicalPropertiesAsset { [DispId(50448898), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50448898), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }
}
