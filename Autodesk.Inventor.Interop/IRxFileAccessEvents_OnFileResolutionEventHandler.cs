// Decompiled with JetBrains decompiler
// Type: Inventor.IRxFileAccessEvents_OnFileResolutionEventHandler
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComVisible(false)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public delegate void IRxFileAccessEvents_OnFileResolutionEventHandler(
  [MarshalAs(UnmanagedType.BStr), In] string RelativeFileName,
  [MarshalAs(UnmanagedType.BStr), In] string LibraryName,
  [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In] ref byte[] CustomLogicalName,
  [MarshalAs(UnmanagedType.BStr)] out string FullFileName,
  out HandlingCodeEnum HandlingCode);
