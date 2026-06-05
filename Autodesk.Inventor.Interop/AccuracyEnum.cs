// Decompiled with JetBrains decompiler
// Type: Inventor.AccuracyEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants specifying the different computational accuracies of property calculations.</summary>
[Guid("44DFACF2-5DB1-4BE6-8C08-10B27F13F2B2")]
public enum AccuracyEnum
{
  /// <summary>Low Accuracy.</summary>
  kLow = 69377, // 0x00010F01
  /// <summary>Medium Accuracy.</summary>
  kMedium = 69378, // 0x00010F02
  /// <summary>High Accuracy.</summary>
  kHigh = 69379, // 0x00010F03
  /// <summary>VeryHigh Accuracy.</summary>
  kVeryHigh = 69380, // 0x00010F04
}
