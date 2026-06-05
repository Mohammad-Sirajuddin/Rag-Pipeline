// Decompiled with JetBrains decompiler
// Type: Inventor.iFeatureParamLimitTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the parameter limit type.</summary>
[Guid("A5E8D335-87FC-4074-A512-9379B1B5CB33")]
public enum iFeatureParamLimitTypeEnum
{
  /// <summary>No Limit type specified.</summary>
  kParamLimitNone = 33281, // 0x00008201
  /// <summary>Range of values.</summary>
  kParamLimitRange = 33282, // 0x00008202
  /// <summary>List of values.</summary>
  kParamLimitList = 33283, // 0x00008203
}
