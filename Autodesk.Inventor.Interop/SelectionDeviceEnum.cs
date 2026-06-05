// Decompiled with JetBrains decompiler
// Type: Inventor.SelectionDeviceEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enumeration of the kind of UI used to select object.</summary>
[Guid("24069BE2-AE5B-4401-97E6-F7D556122D1E")]
public enum SelectionDeviceEnum
{
  /// <summary>Selection made by pick in graphics window.</summary>
  kGraphicsWindowSelection = 15361, // 0x00003C01
  /// <summary>Selection made by pck in a browser.</summary>
  kBrowserSelection = 15362, // 0x00003C02
  /// <summary>Selection made by providing the name of the object.</summary>
  kNameSelection = 15363, // 0x00003C03
  /// <summary>Selection made by some unknown means.</summary>
  kUnknownSelection = 15364, // 0x00003C04
}
