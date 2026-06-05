// Decompiled with JetBrains decompiler
// Type: Inventor.StorageTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Type to indicate the kind of storage medium being referred to.</summary>
[Guid("FBCADB34-9CBE-11D3-B799-0060B0F159EF")]
public enum StorageTypeEnum
{
  /// <summary>Storage medium is unknown.</summary>
  kUnknownStorage = 6145, // 0x00001801
  /// <summary>Storage medium is a file on a persistent storage device.</summary>
  kFileStorage = 6146, // 0x00001802
  /// <summary>Storage medium is a Structured Storage Stream (accessed by IStream*).</summary>
  kStreamStorage = 6147, // 0x00001803
  /// <summary>Storage medium could be either a file or a Structure Storage Stream.</summary>
  kFileOrStreamStorage = 6148, // 0x00001804
  /// <summary>Storage medium is a Structured Storage Storage (accessed by IStorage*).</summary>
  kStorageStorage = 6149, // 0x00001805
}
