// Decompiled with JetBrains decompiler
// Type: Inventor.FileUIEventsSink_OnFileInsertNewDialogEventHandler
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComVisible(false)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public delegate void FileUIEventsSink_OnFileInsertNewDialogEventHandler(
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
