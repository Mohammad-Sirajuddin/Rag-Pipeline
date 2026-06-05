// Decompiled with JetBrains decompiler
// Type: Inventor.DocumentLoadStateEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Describe the cached graphics status in assembly document.</summary>
[Guid("73FB29A5-FE64-4153-B63E-A3A83690068F")]
public enum DocumentLoadStateEnum
{
  /// <summary>Unknown.</summary>
  kDocumentUnknownLoadState = 103937, // 0x00019601
  /// <summary>Express.</summary>
  kDocumentExpressLoadState = 103938, // 0x00019602
  /// <summary>Lite.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kDocumentLiteLoadState = 103938, // 0x00019602
  /// <summary>Full.</summary>
  kDocumentFullLoadState = 103939, // 0x00019603
  /// <summary>Partial.</summary>
  kDocumentPartialLoadState = 103940, // 0x00019604
}
