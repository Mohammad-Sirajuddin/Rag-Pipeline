// Decompiled with JetBrains decompiler
// Type: Inventor.DisplayQualityEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants specifying the resolution quality to apply to the display of the model.</summary>
[Guid("F4F130CF-AFE3-4731-863E-5F501722AF1D")]
public enum DisplayQualityEnum
{
  /// <summary>Provides a better display quality in terms of resolution but, might result in reduced performance when displaying complex models.</summary>
  kSmoothDisplayQuality = 58881, // 0x0000E601
  /// <summary>Provides an intermediate display quality and provides a reasonably good resolution quality without unduly compromising the performance.</summary>
  kMediumDisplayQuality = 58882, // 0x0000E602
  /// <summary>Provides a rough resolution quality by simplifying the details on complex models but, provides better performance than what would be obtained with the smooth or medium display quality setting.</summary>
  kRoughDisplayQuality = 58883, // 0x0000E603
  /// <summary>Provides the best display quality in terms of resolution but, might result in reduced performance when displaying complex models.</summary>
  kSmootherDisplayQuality = 58884, // 0x0000E604
}
