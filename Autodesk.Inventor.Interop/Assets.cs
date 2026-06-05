// Decompiled with JetBrains decompiler
// Type: Inventor.Assets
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

/// <summary>The Assets collection object provides access to assets within a library and supports the creation of new assets.  Depending on where the Assets object was obtained from it will provide access to different types of assets.</summary>
[Guid("7289A75E-C37E-468C-904F-B2BADC61F272")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface Assets : IEnumerable
{
  /// <summary>Read-only property returning kAssetsObject indicating this object’s type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  Asset this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new asset. The new created Asset object is returned. Currently only material and appearance assets can be created. When a material asset is created a physical asset is automatically created that is associated with it that you can edit.</summary>
  /// <param name="AssetType">
  ///     <summary>The type of asset to be created, either an appearance or material asset.</summary>
  /// </param>
  /// <param name="LocalType">
  ///                 <summary>If the AssetType argument is kAssetAppearanceType, then you can specify the type of appearance asset you want to create. If a material asset is being created, this argument is ignored. If an appearance argument is being created and this argument is not provided it will default to creating a Generic type of appearance asset.
  /// 
  /// The valid types of assets that can be created are: “Ceramic”, “Concrete”, “Generic”, “Glazing”, “Masonry”, “Metal”, “Metallic Paint”, “Mirror”, “Plastic”, “Solid Glass”, “Stone”, “Wall Paint”, “Water” and “Wood”.</summary>
  ///             </param>
  /// <param name="Reserved">
  ///     <summary>Reserved for future use.</summary>
  /// </param>
  /// <param name="DisplayName">
  ///     <summary>Displayed name of the asset as shown to the user in the browser. If no name is specified, Inventor creates a default name.</summary>
  /// </param>
  /// <returns />
  [DispId(50448129)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Asset Add([In] AssetTypeEnum AssetType, [MarshalAs(UnmanagedType.BStr), In] string LocalType, [MarshalAs(UnmanagedType.Struct), In, Optional] object Reserved, [MarshalAs(UnmanagedType.Struct), In, Optional] object DisplayName);
}
