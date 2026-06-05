// Decompiled with JetBrains decompiler
// Type: Inventor.IRxFileUIEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[Guid("70109AA6-63C1-11D2-B78B-0060B0EC020B")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[ComImport]
public interface IRxFileUIEvents
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnFileNewDialog(
    [MarshalAs(UnmanagedType.BStr), In] string TemplateDir,
    [In] int ParentHWND,
    [MarshalAs(UnmanagedType.BStr)] out string TemplateFileName,
    out HandlingCodeEnum HandlingCode);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnFileOpenDialog(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In] ref string[] FileTypes,
    [In] int ParentHWND,
    [MarshalAs(UnmanagedType.BStr)] out string FileName,
    out HandlingCodeEnum HandlingCode);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnFileSaveAsDialog(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In] ref string[] FileTypes,
    [In] bool SaveCopyAs,
    [In] int ParentHWND,
    [MarshalAs(UnmanagedType.BStr)] out string FileName,
    out HandlingCodeEnum HandlingCode);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnFileInsertNewDialog(
    [MarshalAs(UnmanagedType.BStr), In] string TemplateDir,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In] ref string[] FileTypes,
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [In] int ParentHWND,
    [MarshalAs(UnmanagedType.BStr)] out string TemplateFileName,
    [MarshalAs(UnmanagedType.BStr)] out string FileName,
    [MarshalAs(UnmanagedType.BStr)] out string RelativeFileName,
    [MarshalAs(UnmanagedType.BStr)] out string LibraryName,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1)] out byte[] CustomLogicalName,
    out HandlingCodeEnum HandlingCode);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnFileInsertDialog(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In] ref string[] FileTypes,
    [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
    [In] int ParentHWND,
    [MarshalAs(UnmanagedType.BStr)] out string FileName,
    [MarshalAs(UnmanagedType.BStr)] out string RelativeFileName,
    [MarshalAs(UnmanagedType.BStr)] out string LibraryName,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1)] out byte[] CustomLogicalName,
    out HandlingCodeEnum HandlingCode);
}
