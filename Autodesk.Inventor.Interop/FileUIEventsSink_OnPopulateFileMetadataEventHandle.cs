// Decompiled with JetBrains decompiler
// Type: Inventor.FileUIEventsSink_OnPopulateFileMetadataEventHandler
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComVisible(false)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public delegate void FileUIEventsSink_OnPopulateFileMetadataEventHandler(
  [MarshalAs(UnmanagedType.Interface), In] ObjectsEnumerator FileMetadataObjects,
  [MarshalAs(UnmanagedType.BStr), In] string Formulae,
  [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
  out HandlingCodeEnum HandlingCode);
