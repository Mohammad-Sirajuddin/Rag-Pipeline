// Decompiled with JetBrains decompiler
// Type: Inventor.BendOrderSourceTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Defines how the bend order value has been defined.</summary>
[Guid("B24D8A4B-28F5-450D-B4AC-B84C759C6798")]
public enum BendOrderSourceTypeEnum
{
  /// <summary>The original bend order as determined by Inventor.</summary>
  kDefaultBendOrder = 151021569, // 0x09006801
  /// <summary>The bend order has been assigned by the end-user and has overridden the default value.</summary>
  kOverrideBendOrder = 151021570, // 0x09006802
  /// <summary>The bend order has been assigned by the end-user and has overridden the default value, It is also has a duplicate value as another bend.</summary>
  kDuplicateOverrideBendOrder = 151021571, // 0x09006803
}
