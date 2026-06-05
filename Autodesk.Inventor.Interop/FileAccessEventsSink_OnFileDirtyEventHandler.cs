// Decompiled with JetBrains decompiler
// Type: Inventor.FileAccessEventsSink_OnFileDirtyEventHandler
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComVisible(false)]
public delegate void FileAccessEventsSink_OnFileDirtyEventHandler(
  [MarshalAs(UnmanagedType.BStr), In] string RelativeFileName,
  [MarshalAs(UnmanagedType.BStr), In] string LibraryName,
  [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] CustomLogicalName,
  [MarshalAs(UnmanagedType.BStr), In] string FullFileName,
  [MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject,
  [In] EventTimingEnum BeforeOrAfter,
  [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
  out HandlingCodeEnum HandlingCode);
