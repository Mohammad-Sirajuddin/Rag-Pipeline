// Decompiled with JetBrains decompiler
// Type: Inventor.BIMPipeLossMethodEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Pipe Loss Method Types.</summary>
[Guid("7928E54A-5C6B-430C-A95C-F25242A924D4")]
public enum BIMPipeLossMethodEnum
{
  /// <summary>None Pipe Loss Method Type.</summary>
  kNonePipeLossMethodType = 92977, // 0x00016B31
  /// <summary>K Coefficient Pipe Loss Method Type.</summary>
  kKCoefficientPipeLossMethodType = 92978, // 0x00016B32
  /// <summary>Specific Loss Pipe Loss Method Type.</summary>
  kSpecificLossPipeLossMethodType = 92979, // 0x00016B33
}
