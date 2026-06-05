// Decompiled with JetBrains decompiler
// Type: Inventor.IOMechanismEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the type of an input-output operation.</summary>
[Guid("6BA435D1-BBD6-11D4-8DE6-0010B541CAA8")]
public enum IOMechanismEnum
{
  /// <summary>An unspecified IO operation.</summary>
  kUnspecifiedIOMechanism = 13057, // 0x00003301
  /// <summary>A data drop IO operation.</summary>
  kDataDropIOMechanism = 13058, // 0x00003302
  /// <summary>A file browse IO operation.</summary>
  kFileBrowseIOMechanism = 13059, // 0x00003303
  /// <summary>A paste special IO operation.</summary>
  kPasteSpecialIOMechanism = 13060, // 0x00003304
}
