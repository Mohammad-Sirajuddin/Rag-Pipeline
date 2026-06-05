// Decompiled with JetBrains decompiler
// Type: Inventor.PrivateEventTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Semantic description of data on Inventor's Private Event Queue.</summary>
[Guid("C11F3A73-A6F6-11D3-B79A-0060B0F159EF")]
public enum PrivateEventTypeEnum
{
  /// <summary>String event corresponding to a filename.</summary>
  kFileNameEvent = 6657, // 0x00001A01
  /// <summary>String event corresponding to a name.</summary>
  kNameEvent = 6658, // 0x00001A02
  /// <summary>Float event corresponding to a dimensional value.</summary>
  kDimensionEvent = 6659, // 0x00001A03
  /// <summary>String event corresponding to a generic string.</summary>
  kStringEvent = 6660, // 0x00001A04
  /// <summary>String event corresponding to a command name.</summary>
  kCommandNameEvent = 6661, // 0x00001A05
  /// <summary>Boolean event corresponding to a Boolean.</summary>
  kBooleanEvent = 6662, // 0x00001A06
}
