// Decompiled with JetBrains decompiler
// Type: Inventor.GraphicsOptimizationEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants specifying the graphics card optimization setting.</summary>
[Guid("C0868C3F-0482-4FFB-BD93-5EF710D1F501")]
public enum GraphicsOptimizationEnum
{
  /// <summary>Using recommended optimization setting.</summary>
  kRecommendedGraphicsOptimization = 55297, // 0x0000D801
  /// <summary>Using full optimization setting.</summary>
  kFullGraphicsOptimization = 55298, // 0x0000D802
  /// <summary>Using conservative optimization setting.</summary>
  kConservativeGraphicsOptimization = 55299, // 0x0000D803
  /// <summary>Using Microsoft GDI generic OpenGL driver or Direct3D Software Renderer.</summary>
  kDriverGraphicsOptimization = 55300, // 0x0000D804
}
