// Decompiled with JetBrains decompiler
// Type: Inventor.OLEVerbEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Actions that can be performed on an OLE attachment.</summary>
[Guid("06143A70-1C40-11D3-B78A-0060B0F159EF")]
public enum OLEVerbEnum
{
  /// <summary>Open the document in a separate window for editing.</summary>
  kEditOpenOLEVerb = 3073, // 0x00000C01
  /// <summary>If the document has been hidden, display it. Else, open for editing (same as kEditOpenOLEVerb).</summary>
  kShowOLEVerb = 3074, // 0x00000C02
  /// <summary>If the document has been opened, hide it. Else, no action.</summary>
  kHideOLEVerb = 3075, // 0x00000C03
  /// <summary>Perform the default action associated with this attachment.</summary>
  kDefaultOLEVerb = 3076, // 0x00000C04
}
