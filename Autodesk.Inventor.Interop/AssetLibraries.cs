// Decompiled with JetBrains decompiler
// Type: Inventor.AssetLibraries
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

/// <summary>The AssetLibraries collection object provides access to the various asset libraries and also supports opening and migrating existing libraries, and creating new libraries.  A library can contain both appearance and physical material assets.</summary>
[Guid("DF8C6267-186F-4A45-8BD4-2545484B102E")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface AssetLibraries : IEnumerable
{
  /// <summary>Read-only property returning kAssetLibrariesObject indicating this object’s type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  AssetLibrary this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new asset library. The newly created AssetLibrary object is returned. The library can contain both appearance and material assets.</summary>
  /// <param name="FullFileName">
  ///     <summary>The full filename of the library to create.  This must be the full path and the filename, including the .adsklib extension.  For example: “C:\MyLibs\Acme.adsklib”</summary>
  /// </param>
  /// <returns />
  [DispId(50447617)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AssetLibrary Add([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Method that open an existing asset library. The opened AssetLibrary object is returned.</summary>
  /// <param name="FullFileName">
  ///     <summary>The full filename of the library to open.</summary>
  /// </param>
  /// <returns />
  [DispId(50447618)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AssetLibrary Open([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Method that migrates existing inventor color and material styles into an existing or new library.</summary>
  /// <param name="InventorLibraryPath">
  ///     <summary>The full path to the existing Inventor styles.</summary>
  /// </param>
  /// <param name="ImportMaterialStyles">
  ///     <summary>Indicates if material styles should be imported.</summary>
  /// </param>
  /// <param name="TargetLibrary">
  ///     <summary>The full path of the library to import the styles into.  If the specified library already exists they will be merged into that library.  If it doesn’t exist, a new library will be created.</summary>
  /// </param>
  /// <returns />
  [DispId(50447619)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void MigrateInventorStyle(
    [MarshalAs(UnmanagedType.BStr), In] string InventorLibraryPath,
    [In] bool ImportMaterialStyles,
    [MarshalAs(UnmanagedType.BStr), In] string TargetLibrary);
}
