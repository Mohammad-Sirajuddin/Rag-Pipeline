// Decompiled with JetBrains decompiler
// Type: Inventor.BrowserFolderDisplayTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The display type of BrowserFolder for different contexts.</summary>
[Guid("0581DD17-5CD1-4D95-8307-CB1E81E5B69E")]
public enum BrowserFolderDisplayTypeEnum
{
  /// <summary>The browser folder will be displayed in all contexts.</summary>
  kAlwaysDisplay = 122625, // 0x0001DF01
  /// <summary>The browser folder will be displayed only in the active edit (its parent document is active or in in-place edit) context.</summary>
  kDisplayInActiveEditContextOnly = 122626, // 0x0001DF02
  /// <summary>The browser folder will be displayed only in the top-level document context.</summary>
  kDisplayInTopDocumentOnly = 122627, // 0x0001DF03
}
