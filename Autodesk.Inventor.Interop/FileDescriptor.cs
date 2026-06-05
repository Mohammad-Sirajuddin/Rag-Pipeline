// Decompiled with JetBrains decompiler
// Type: Inventor.FileDescriptor
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The FileDescriptor object represents a reference to an Autodesk Inventor file or a foreign file.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("67CF708B-CA38-419D-8016-19CEAA5FBB7D")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface FileDescriptor
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent File object of this descriptor.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  File Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the full path name of the file as currently found (or the last known full file name, if the reference is not found).</summary>
  [DispId(50407681)]
  string FullFileName { [DispId(50407681), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the relative file name from the resolved location of this reference. This property is only valid when ReferenceMissing is false.</summary>
  [DispId(50407694)]
  string RelativeFileName { [DispId(50407694), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the type of location this reference was resolved in. This property is only valid when ReferenceMissing is false.</summary>
  [DispId(50407695)]
  LocationTypeEnum LocationType { [DispId(50407695), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the name of the library this reference was resolved in. This property is only valid when ReferenceMissing is false.</summary>
  [DispId(50407696)]
  string LibraryName { [DispId(50407696), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the File object being referenced. The property returns Nothing for foreign file references.</summary>
  [DispId(50407682)]
  File ReferencedFile { [DispId(50407682), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns type of the referenced file.</summary>
  [DispId(50407683)]
  FileTypeEnum ReferencedFileType { [DispId(50407683), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Similar in nature to the Logical Filename, except that the application interprets and perhaps controls the location and access to the file being referenced.</summary>
  /// <returns />
  [DispId(50407684)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1)]
  byte[] GetCustomLogicalFileName();

  [DispId(50407685)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutCustomLogicalFileName([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In] ref byte[] Value);

  /// <summary>Method that replaces the referenced file.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input string that specifies the full file name to which the reference should be switched.</summary>
  /// </param>
  /// <returns />
  [DispId(50407686)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ReplaceReference([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Property that returns the save counter associated with the file.</summary>
  [DispId(50407687)]
  int FileSaveCounter { [DispId(50407687), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns whether the referenced file is missing (unresolved).</summary>
  [DispId(50407688)]
  bool ReferenceMissing { [DispId(50407688), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets whether the link to this file is disabled.</summary>
  [DispId(50407697)]
  bool ReferenceDisabled { [DispId(50407697), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets whether the internal name of the referenced file is different from the last time the parent (referencing) file was saved. A value of True indicates that the currently referenced file has a different internal name than the originally referenced file.</summary>
  [DispId(50407698)]
  bool ReferenceInternalNameDifferent { [DispId(50407698), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets whether the file path or the file name of the referenced file is different from the last time the parent (referencing) file was saved. A value of True indicates that the currently referenced file has a different file path or file name.</summary>
  [DispId(50407699)]
  bool ReferenceLocationDifferent { [DispId(50407699), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50407691)]
  string ResolvedFullFileName { [DispId(50407691), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50407692)]
  FileOwnershipEnum OwnershipType { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50407692), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50407693)]
  string ReferencedFileInternalName { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50407693), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50407689)]
  bool ReferenceReplaced { [DispId(50407689), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
