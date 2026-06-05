// Decompiled with JetBrains decompiler
// Type: Inventor.PartFeatureOperationEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the type of Boolean operation to be performed during this feature placement.</summary>
[Guid("5E441A99-F1EE-472B-A356-383075A9303D")]
public enum PartFeatureOperationEnum
{
  /// <summary>Join operation.</summary>
  kJoinOperation = 20481, // 0x00005001
  /// <summary>Cut operation.</summary>
  kCutOperation = 20482, // 0x00005002
  /// <summary>Intersect operation.</summary>
  kIntersectOperation = 20483, // 0x00005003
  /// <summary>Surface operation.</summary>
  kSurfaceOperation = 20484, // 0x00005004
  /// <summary>New Body operation.</summary>
  kNewBodyOperation = 20485, // 0x00005005
}
