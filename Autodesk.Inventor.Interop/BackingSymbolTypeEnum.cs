// Decompiled with JetBrains decompiler
// Type: Inventor.BackingSymbolTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants that define the backing symbol types.</summary>
[Guid("93EA298D-4D2A-45AC-B5B4-8DE7B7848E58")]
public enum BackingSymbolTypeEnum
{
  /// <summary>Removable backing strip (ANSI).</summary>
  kRemovableBackingStripANSI = 123393, // 0x0001E201
  /// <summary>Removable backing strip (ISO/BSI/DIN/GB).</summary>
  kRemovableBackingStripISOBSIDINGB = 123394, // 0x0001E202
  /// <summary>Permanent backing strip (ISO/BSI/DIN/GB).</summary>
  kPermanentBackingStripISOBSIDINGB = 123395, // 0x0001E203
  /// <summary>Melt through (ANSI, ISO/BSI/DIN/GB).</summary>
  kMeltThroughANSIISOBSIDINGB = 123396, // 0x0001E204
  /// <summary>Consumable insert (ANSI).</summary>
  kConsumableInsertANSI = 123397, // 0x0001E205
  /// <summary>Backing (GB).</summary>
  kBackingGB = 123398, // 0x0001E206
}
