// Decompiled with JetBrains decompiler
// Type: Inventor.tagSTATSTG
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct tagSTATSTG
{
  [MarshalAs(UnmanagedType.LPWStr)]
  public string pwcsName;
  public uint Type;
  public _ULARGE_INTEGER cbSize;
  public _FILETIME mtime;
  public _FILETIME ctime;
  public _FILETIME atime;
  public uint grfMode;
  public uint grfLocksSupported;
  public Guid clsid;
  public uint grfStateBits;
  public uint Reserved;
}
