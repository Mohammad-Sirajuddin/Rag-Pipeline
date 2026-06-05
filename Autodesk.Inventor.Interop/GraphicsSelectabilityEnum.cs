// Decompiled with JetBrains decompiler
// Type: Inventor.GraphicsSelectabilityEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Indicates whether some, all, or none of the client graphics are visible.</summary>
[Guid("EB4C55A5-4633-11D5-8E2F-0010B547BBF8")]
public enum GraphicsSelectabilityEnum
{
  /// <summary>No client graphics are selectable.</summary>
  kNoGraphicsSelectable = 25345, // 0x00006301
  /// <summary>Some, but not all, client graphics are selectable.</summary>
  kSomeGraphicsSelectable = 25346, // 0x00006302
  /// <summary>All client graphics are selectable.</summary>
  kAllGraphicsSelectable = 25347, // 0x00006303
}
