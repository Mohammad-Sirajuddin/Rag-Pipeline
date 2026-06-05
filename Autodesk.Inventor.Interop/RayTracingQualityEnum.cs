// Decompiled with JetBrains decompiler
// Type: Inventor.RayTracingQualityEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants that specifies TextureCoordinateSet's dimension type.</summary>
[Guid("0D57BA07-5882-4DB6-BA66-B1A70248C5B0")]
public enum RayTracingQualityEnum
{
  /// <summary>Interactive Ray Tracing.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kInteractiveRayTracingQuality = 95745, // 0x00017601
  /// <summary>Good Ray Tracing.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kGoodRayTracingQuality = 95746, // 0x00017602
  /// <summary>Best Ray Tracing.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kBestRayTracingQuality = 95747, // 0x00017603
  /// <summary>Low Ray Tracing.</summary>
  kLowRayTracingQuality = 95748, // 0x00017604
  /// <summary>Draft Ray Tracing.</summary>
  kDraftRayTracingQuality = 95749, // 0x00017605
  /// <summary>High Ray Tracing.</summary>
  kHighRayTracingQuality = 95750, // 0x00017606
}
