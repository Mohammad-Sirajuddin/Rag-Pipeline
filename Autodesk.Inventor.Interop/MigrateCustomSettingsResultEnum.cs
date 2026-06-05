// Decompiled with JetBrains decompiler
// Type: Inventor.MigrateCustomSettingsResultEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>MigrateCustomSettings Result.</summary>
[Guid("98C136D7-B173-47DF-9BAF-032CD7895F19")]
public enum MigrateCustomSettingsResultEnum
{
  /// <summary>Migrate Custom Settings Failed.</summary>
  kMigrateCustomSettingsFailed = 116481, // 0x0001C701
  /// <summary>Migrate Custom Settings Success.</summary>
  kMigrateCustomSettingsSuccess = 116482, // 0x0001C702
  /// <summary>Migrate Custom Settings Success Need Restart.</summary>
  kMigrateCustomSettingsSuccessRestart = 116483, // 0x0001C703
}
