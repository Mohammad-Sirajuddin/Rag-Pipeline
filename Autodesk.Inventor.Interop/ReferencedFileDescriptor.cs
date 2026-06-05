// Decompiled with JetBrains decompiler
// Type: Inventor.ReferencedFileDescriptor
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Object that represents a reference held within this Document, to a file.</summary>
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("9E0BA9CA-E916-11D2-B785-0060B0F159EF")]
[ComImport]
public interface ReferencedFileDescriptor
{
  /// <summary>Property that returns the type of document being referenced.</summary>
  [DispId(50337537)]
  DocumentTypeEnum DocumentType { [DispId(50337537), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that returns the logical filename information for the reference. The logical filename is essentially the relative path, including the filename, of the file where the path is evaluated using the project paths.</summary>
  /// <param name="RelativeFileName">
  ///     <summary>Output String value that specifies the relative path and filename of the reference.</summary>
  /// </param>
  /// <param name="LibraryName">
  ///     <summary>Output String value that specifies the name of the library if the reference is to a library file. If it is not in a library it returns an empty string.</summary>
  /// </param>
  /// <returns />
  [DispId(50337538)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetLogicalFileName([MarshalAs(UnmanagedType.BStr)] out string RelativeFileName, [MarshalAs(UnmanagedType.BStr)] out string LibraryName);

  /// <summary>Posts the logical file name of the referenced file indirectly, by supplying its full filename.</summary>
  /// <param name="FullFileName">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50337540)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutLogicalFileNameUsingFull([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Obtains the custom logical name of the file saved in this Document.</summary>
  /// <returns />
  [DispId(50337541)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1)]
  byte[] GetCustomLogicalFileName();

  /// <summary>Method that sets the custom logical filename for the reference.</summary>
  /// <param name="CustomLogicalFileName">
  ///     <summary>Input Byte array that specifies the custom logical name associated with the file.</summary>
  /// </param>
  /// <returns />
  [DispId(50337542)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutCustomLogicalFileName([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] CustomLogicalFileName);

  /// <summary>Property that returns the display name of the document. This is the name that is displayed for a document when it is open within Autodesk Inventor. By default, it is the same as the filename, but it can be changed using the DisplayName property of the Document and ApprenticeServerDocument objects.</summary>
  [DispId(50337543)]
  string DisplayName { [DispId(50337543), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the full filename of the referenced file.</summary>
  [DispId(50337544)]
  string FullFileName { [DispId(50337544), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the current value of the file save counter of the referenced document. This counter is incremented whenever the referenced file is saved.</summary>
  [DispId(50337545)]
  int FileSaveCounter { [DispId(50337545), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the Document object being referenced.</summary>
  [DispId(50337547)]
  object ReferencedDocument { [DispId(50337547), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IUnknown)] get; }

  /// <summary>Property returning a constant indicating the status of the file reference.</summary>
  [DispId(50342413)]
  ReferenceStatusEnum ReferenceStatus { [DispId(50342413), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the corresponding DocumentDescriptor for this descriptor.</summary>
  [DispId(50337551)]
  DocumentDescriptor DocumentDescriptor { [DispId(50337551), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50337539)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _PutLogicalFileName([MarshalAs(UnmanagedType.BStr), In] string RelativeFileName, [MarshalAs(UnmanagedType.BStr), In] string LibraryName);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50337548)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutLogicalFileNameUsingFullSpl([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  [DispId(50337549)]
  bool DifferentDocument { [DispId(50337549), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50337550)]
  bool DocumentFound { [DispId(50337550), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
