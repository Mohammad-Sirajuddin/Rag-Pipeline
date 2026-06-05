// Decompiled with JetBrains decompiler
// Type: Inventor.ViewTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>View Types.</summary>
[Guid("6C852F46-DFF2-11D3-B7A1-0060B0F159EF")]
public enum ViewTypeEnum
{
  /// <summary>Unknown View type.</summary>
  kUnknownViewType = 9217, // 0x00002401
  /// <summary>View showing the pictorial representation of the Document.</summary>
  kGraphicsViewType = 9218, // 0x00002402
  /// <summary>View showing the tree representation of the contents in the Document.</summary>
  kBrowserViewType = 9219, // 0x00002403
  /// <summary>View showing the Engineers Notebook aspect of the Document.</summary>
  kNoteBookViewType = 9220, // 0x00002404
}
