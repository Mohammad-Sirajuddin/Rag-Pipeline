// Decompiled with JetBrains decompiler
// Type: Inventor.ThumbnailSaveOptionEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the save options for a document¡¯s thumbnail.</summary>
[Guid("30CC942C-3F31-491A-AECF-A526A1A194C8")]
public enum ThumbnailSaveOptionEnum
{
  /// <summary>No thumbnail is set.</summary>
  kNoThumbnail = 79873, // 0x00013801
  /// <summary>The isometric view of the document is set as thumbnail on save.</summary>
  kActiveComponentIsoViewOnSave = 79874, // 0x00013802
  /// <summary>The active view of the document is set as thumbnail on save.</summary>
  kActiveWindowOnSave = 79875, // 0x00013803
  /// <summary>The currently active view is immediately set as thumbnail.</summary>
  kActiveWindow = 79876, // 0x00013804
  /// <summary>The specified image file is set as thumbnail.</summary>
  kImportFromFile = 79877, // 0x00013805
}
