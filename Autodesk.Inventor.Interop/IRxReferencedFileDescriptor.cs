// Decompiled with JetBrains decompiler
// Type: Inventor.IRxReferencedFileDescriptor
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComConversionLoss]
[Guid("00C8476D-E79F-11D2-B785-0060B0F159EF")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[ComImport]
public interface IRxReferencedFileDescriptor
{
  [DispId(50337665)]
  DocumentTypeEnum DocumentType { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetLogicalFileName([MarshalAs(UnmanagedType.BStr)] out string pbstrRelativeFileName, [MarshalAs(UnmanagedType.BStr)] out string pbstrLibraryName);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _PutLogicalFileName([MarshalAs(UnmanagedType.BStr), In] string bstrRelativeFileName, [MarshalAs(UnmanagedType.BStr), In] string bstrLibraryName);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutLogicalFileNameUsingFull([MarshalAs(UnmanagedType.BStr), In] string bstrFullFileName);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetCustomLogicalFileName([In, Out] ref int pnSize, [Out] IntPtr ppCustomLogicalFileName);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutCustomLogicalFileName([In] int nSize, [In] ref byte pCustomLogicalFileName);

  [DispId(50337671)]
  string DisplayName { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50337672)]
  string FullFileName { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50337673)]
  int FileSaveCounter { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50337674)]
  object FileVersion { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IUnknown)] get; }

  [DispId(50337675)]
  IRxFileAndReferences ReferencedDocument { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
