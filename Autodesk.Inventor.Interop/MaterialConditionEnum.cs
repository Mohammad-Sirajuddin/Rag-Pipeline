// Decompiled with JetBrains decompiler
// Type: Inventor.MaterialConditionEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating material condition types.</summary>
[Guid("9EEAD130-E491-40EF-9407-646D3314F069")]
public enum MaterialConditionEnum
{
  /// <summary>Material condition not specified.</summary>
  kMaterialConditionNotSpecified = 114177, // 0x0001BE01
  /// <summary>Regardless Of Feature Size Material Condition.</summary>
  kRegardlessOfFeatureSizeMaterialCondition = 114178, // 0x0001BE02
  /// <summary>Maximum Material Condition.</summary>
  kMaximumMaterialCondition = 114179, // 0x0001BE03
  /// <summary>Least Material Condition.</summary>
  kLeastMaterialCondition = 114180, // 0x0001BE04
}
