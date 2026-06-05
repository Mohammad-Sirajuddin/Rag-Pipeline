// Decompiled with JetBrains decompiler
// Type: Inventor.InferredTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants that define the types of geometry that can be inferred from different faces.</summary>
[Guid("3CBE8AAF-3D92-11D5-8DEE-0010B541CAA8")]
public enum InferredTypeEnum
{
  /// <summary>No inference inference type.</summary>
  kNoInference = 24833, // 0x00006101
  /// <summary>Inferenced line inference type.</summary>
  kInferredLine = 24834, // 0x00006102
  /// <summary>Inferenced point inference type.</summary>
  kInferredPoint = 24835, // 0x00006103
}
