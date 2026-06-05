// Decompiled with JetBrains decompiler
// Type: Inventor.BooleanTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Beoolean Operation Types.</summary>
[Guid("9680B4C4-1205-4000-B42D-2007545865DA")]
public enum BooleanTypeEnum
{
  /// <summary>Difference.</summary>
  kBooleanTypeDifference = 74241, // 0x00012201
  /// <summary>Union.</summary>
  kBooleanTypeUnion = 74242, // 0x00012202
  /// <summary>Intersection.</summary>
  kBooleanTypeIntersect = 74243, // 0x00012203
}
