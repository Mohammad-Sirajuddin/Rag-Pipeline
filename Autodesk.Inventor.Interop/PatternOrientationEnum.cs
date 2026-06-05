// Decompiled with JetBrains decompiler
// Type: Inventor.PatternOrientationEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the pattern orientation method.</summary>
[Guid("61AF64DC-5465-42CB-93CC-1F34BF26E3BC")]
public enum PatternOrientationEnum
{
  /// <summary>All occurrences are oriented identically.</summary>
  kIdentical = 33793, // 0x00008401
  /// <summary>Orientation of occurrences adjusted to direction 1.</summary>
  kAdjustToDirection1 = 33794, // 0x00008402
  /// <summary>Orientation of occurrences adjusted to direction 2.</summary>
  kAdjustToDirection2 = 33795, // 0x00008403
}
