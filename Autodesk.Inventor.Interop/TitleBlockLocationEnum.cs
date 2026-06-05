// Decompiled with JetBrains decompiler
// Type: Inventor.TitleBlockLocationEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the position of the title block on the sheet.</summary>
[Guid("A907AEA5-A78F-11D5-8DF8-0010B541CAA8")]
public enum TitleBlockLocationEnum
{
  /// <summary>Constant identifying the top left corner of the sheet.</summary>
  kTopLeftPosition = 29441, // 0x00007301
  /// <summary>Constant identifying the top right corner of the sheet.</summary>
  kTopRightPosition = 29442, // 0x00007302
  /// <summary>Constant identifying the bottom left corner of the sheet.</summary>
  kBottomLeftPosition = 29443, // 0x00007303
  /// <summary>Constant identifying the bottom right corner of the sheet.</summary>
  kBottomRightPosition = 29444, // 0x00007304
}
