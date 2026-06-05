// Decompiled with JetBrains decompiler
// Type: Inventor.OLEDocumentTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>OLE Document Types.</summary>
[Guid("9CAF989D-33EA-11D3-B78F-0060B0F159EF")]
public enum OLEDocumentTypeEnum
{
  /// <summary>OLE Unknown Document.</summary>
  kOLEDocumentUnknownObject = 3329, // 0x00000D01
  /// <summary>OLE Embedding Document.</summary>
  kOLEDocumentEmbeddingObject = 3330, // 0x00000D02
  /// <summary>OLE Link Document.</summary>
  kOLEDocumentLinkObject = 3331, // 0x00000D03
}
