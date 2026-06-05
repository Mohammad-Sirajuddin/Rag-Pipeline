// Decompiled with JetBrains decompiler
// Type: Inventor.ApplicationAddInTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Application AddIn Types.</summary>
[Guid("E3571294-DB40-11D2-B783-0060B0F159EF")]
public enum ApplicationAddInTypeEnum
{
  /// <summary>Unknown Application AddIn.</summary>
  kUnknownApplicationAddIn = 1793, // 0x00000701
  /// <summary>Standard Application AddIn.</summary>
  kStandardApplicationAddIn = 1794, // 0x00000702
  /// <summary>Translator Application AddIn.</summary>
  kTranslationApplicationAddIn = 1795, // 0x00000703
  /// <summary>PlugIn Application AddIn.</summary>
  kPlugInApplicationAddIn = 1796, // 0x00000704
  /// <summary>SDK Application AddIn.</summary>
  kSdkApplicationAddIn = 1797, // 0x00000705
}
