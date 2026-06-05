// Decompiled with JetBrains decompiler
// Type: Inventor.EnvelopesReplaceStyleEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying what eveloping style is used.</summary>
[Guid("A5BB0AE8-D2B1-4EA2-BD96-E67EB86D07F1")]
public enum EnvelopesReplaceStyleEnum
{
  /// <summary>No enveloping.</summary>
  kNoneReplaceStyle = 118785, // 0x0001D001
  /// <summary>Replace entire assembly with an envelope.</summary>
  kAllInOneEnvelopeReplaceStyle = 118786, // 0x0001D002
  /// <summary>Replace each top level components with an envelope.</summary>
  kEachTopLevelComponentReplaceStyle = 118787, // 0x0001D003
  /// <summary>Replace each part with an envelope.</summary>
  kEachPartReplaceStyle = 118788, // 0x0001D004
}
