// Decompiled with JetBrains decompiler
// Type: Inventor.StartupActionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of startup action to perform each time Autodesk Inventor is opened.</summary>
[Guid("93A27AA8-AB25-4DA2-A21E-B4D35F676699")]
public enum StartupActionTypeEnum
{
  /// <summary>Cause the File New dialog box to be displayed each time Autodesk Inventor is opened.</summary>
  kFileNewDialogStartupAction = 70913, // 0x00011501
  /// <summary>Cause the File Open dialog box to be displayed each time Autodesk Inventor is opened.</summary>
  kFileOpenDialogStartupAction = 70914, // 0x00011502
  /// <summary>Cause a new file to be automatically created each time Autodesk Inventor is opened.</summary>
  kNewFileFromTemplateStartupAction = 70915, // 0x00011503
  /// <summary>Cause no startup action to be performed.</summary>
  kNoStartupAction = 70916, // 0x00011504
}
