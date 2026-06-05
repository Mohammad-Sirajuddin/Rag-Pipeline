// Decompiled with JetBrains decompiler
// Type: Inventor.WeldmentStateEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the weldment state of a drawing view.</summary>
[Guid("C8CED1EC-842C-4F4E-9536-E8FDDF695A87")]
public enum WeldmentStateEnum
{
  /// <summary>Assembly.</summary>
  kAssemblyWeldmentState = 80897, // 0x00013C01
  /// <summary>Machining.</summary>
  kMachiningWeldmentState = 80898, // 0x00013C02
  /// <summary>Welds.</summary>
  kWeldsWeldmentState = 80899, // 0x00013C03
  /// <summary>Preparations.</summary>
  kPreparationsWeldmentState = 80900, // 0x00013C04
}
