// Decompiled with JetBrains decompiler
// Type: Inventor.FileUIEventsSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[Guid("63AD687A-3898-44E2-B857-C9DAD84FC9EC")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface FileUIEventsSink
{
  [DispId(50378754)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnFileNewDialog(
    [MarshalAs(UnmanagedType.BStr), In] string TemplateDir,
    [In] int ParentHWND,
    [MarshalAs(UnmanagedType.BStr)] out string TemplateFileName,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50378755)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnFileOpenDialog(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In] ref string[] FileTypes,
    [In] int ParentHWND,
    [MarshalAs(UnmanagedType.BStr)] out string FileName,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50378756)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnFileSaveAsDialog(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In] ref string[] FileTypes,
    [In] bool SaveCopyAs,
    [In] int ParentHWND,
    [MarshalAs(UnmanagedType.BStr)] out string FileName,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50378757)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnFileInsertNewDialog(
    [MarshalAs(UnmanagedType.BStr), In] string TemplateDir,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In] ref string[] FileTypes,
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [In] int ParentHWND,
    [MarshalAs(UnmanagedType.BStr)] out string TemplateFileName,
    [MarshalAs(UnmanagedType.BStr)] out string FileName,
    [MarshalAs(UnmanagedType.BStr)] out string RelativeFileName,
    [MarshalAs(UnmanagedType.BStr)] out string LibraryName,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] CustomLogicalName,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50378758)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnFileInsertDialog(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In] ref string[] FileTypes,
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [In] int ParentHWND,
    [MarshalAs(UnmanagedType.BStr)] out string FileName,
    [MarshalAs(UnmanagedType.BStr)] out string RelativeFileName,
    [MarshalAs(UnmanagedType.BStr)] out string LibraryName,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] CustomLogicalName,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50378759)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnFileOpenFromMRU(
    [MarshalAs(UnmanagedType.BStr), In, Out] ref string FullFileName,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50378760)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnFileNew(
    [In] DocumentTypeEnum DocumentType,
    [MarshalAs(UnmanagedType.BStr), In, Out] ref string TemplateFileName,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  [DispId(50378761)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnPopulateFileMetadata(
    [MarshalAs(UnmanagedType.Interface), In] ObjectsEnumerator FileMetadataObjects,
    [MarshalAs(UnmanagedType.BStr), In] string Formulae,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);
}
