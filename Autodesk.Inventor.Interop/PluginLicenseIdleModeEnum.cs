// Decompiled with JetBrains decompiler
// Type: Inventor.PluginLicenseIdleModeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants that define the plugin license idle mode.</summary>
[Guid("400C5F46-2A36-47A6-8B35-1DA9E9774814")]
public enum PluginLicenseIdleModeEnum
{
  /// <summary>Enter idle mode.</summary>
  kEnterIdleMode = 121089, // 0x0001D901
  /// <summary>Defer to enter idle mode.</summary>
  kDeferToIdleMode = 121090, // 0x0001D902
  /// <summary>Exit idle mode.</summary>
  kExitIdleMode = 121091, // 0x0001D903
}
