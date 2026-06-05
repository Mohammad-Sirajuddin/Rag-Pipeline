// Decompiled with JetBrains decompiler
// Type: Inventor.PartFeatureExtentDirectionEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the direction in which a feature extension needs to take place.</summary>
[Guid("D56C4513-7B52-4020-8FFB-E531EF8C69BF")]
public enum PartFeatureExtentDirectionEnum
{
  /// <summary>Extension in the positive direction.</summary>
  kPositiveExtentDirection = 20993, // 0x00005201
  /// <summary>Extension in the negative direction.</summary>
  kNegativeExtentDirection = 20994, // 0x00005202
  /// <summary>Extension in positive AND negative direction.</summary>
  kSymmetricExtentDirection = 20995, // 0x00005203
}
