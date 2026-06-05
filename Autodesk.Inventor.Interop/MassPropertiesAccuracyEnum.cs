// Decompiled with JetBrains decompiler
// Type: Inventor.MassPropertiesAccuracyEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants specifying the different computational accuracies of the mass property calculations.</summary>
[Guid("9F5227AC-7A77-494F-A1D5-4D4B91335FA9")]
public enum MassPropertiesAccuracyEnum
{
  /// <summary>Low Accuracy.</summary>
  k_Low = 24577, // 0x00006001
  /// <summary>Medium Accuracy.</summary>
  k_Medium = 24578, // 0x00006002
  /// <summary>High Accuracy.</summary>
  k_High = 24579, // 0x00006003
  /// <summary>VeryHigh Accuracy.</summary>
  k_VeryHigh = 24580, // 0x00006004
  /// <summary>No Mass Properties Available.</summary>
  k_None = 24581, // 0x00006005
}
