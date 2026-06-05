// Decompiled with JetBrains decompiler
// Type: Inventor.ContentCenterOptions
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The ContentCenterOptions object provides access to properties that provide read and write access of the content center related application options.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("650A171B-40E1-4C3B-B55E-DFB3D31C2CB8")]
[DefaultMember("Type")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface ContentCenterOptions
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that gets the access option for content center (Inventor Desktop or Vault/Productstream).</summary>
  /// <param name="AccessOption">
  ///     <summary>Output ContentCenterAccessOptionEnum value that returns the access option for content center. This can either be kInventorDesktopAccess or kVaultOrProductstreamServerAccess. If kInventorDesktopAccess is returned, the LibrariesLocation argument returns the location of the libraries.</summary>
  /// </param>
  /// <param name="LibrariesLocation">
  ///     <summary>Output String that returns the location of the libraries if the access option is kInventorDesktopAccess. The argument returns a null string if the access option is kVaultOrProductstreamServerAccess.</summary>
  /// </param>
  /// <returns />
  [DispId(50421249)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetAccessOption(out ContentCenterAccessOptionEnum AccessOption, [MarshalAs(UnmanagedType.BStr)] out string LibrariesLocation);

  /// <summary>Method that sets the access option for content center (Inventor Desktop or Vault/Productstream).</summary>
  /// <param name="AccessOption">
  ///     <summary>Input ContentCenterAccessOptionEnum value that specifies the access option for content center. This can either be kInventorDesktopAccess or kVaultOrProductstreamServerAccess. If kInventorDesktopAccess is input, the LibrariesLocation argument must be specified.</summary>
  /// </param>
  /// <param name="LibrariesLocation">
  ///     <summary>Optional input String that specifies the location of the libraries if the access option is kInventorDesktopAccess. The argument must be specified for kInventorDesktopAccess, and can be ignored for kVaultOrProductstreamServerAccess.</summary>
  /// </param>
  /// <returns />
  [DispId(50421250)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetAccessOption([In] ContentCenterAccessOptionEnum AccessOption, [MarshalAs(UnmanagedType.BStr), In] string LibrariesLocation = "");

  /// <summary>Gets/sets whether to automatically refresh out of date standard parts during placement.</summary>
  [DispId(50421251)]
  bool RefreshOutOfDateStandardParts { [DispId(50421251), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50421251), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/sets whether to place Family with custom's columns As Standard or As Custom.</summary>
  [DispId(50421252)]
  bool CustomFamilyAsStandard { [DispId(50421252), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50421252), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/sets how to handle linked families - check/do not check for parent version.</summary>
  [DispId(50421253)]
  bool CheckFamiliesUpdates { [DispId(50421253), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50421253), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50421255)]
  ContentCenterDecimalMarkerOptionEnum FilenameDecimalMarker { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50421255), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
