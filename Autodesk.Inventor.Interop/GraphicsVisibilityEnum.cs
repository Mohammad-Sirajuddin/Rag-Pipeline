// Decompiled with JetBrains decompiler
// Type: Inventor.GraphicsVisibilityEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Indicates whether some, all, or none of the client graphics are visible.</summary>
[Guid("EB4C55A4-4633-11D5-8E2F-0010B547BBF8")]
public enum GraphicsVisibilityEnum
{
  /// <summary>No client graphics are selectable.</summary>
  kNoGraphicsVisible = 25089, // 0x00006201
  /// <summary>Some, but not all, client graphics are selectable.</summary>
  kSomeGraphicsVisible = 25090, // 0x00006202
  /// <summary>All client graphics are selectable.</summary>
  kAllGraphicsVisible = 25091, // 0x00006203
}
