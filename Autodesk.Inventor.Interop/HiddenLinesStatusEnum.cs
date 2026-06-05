// Decompiled with JetBrains decompiler
// Type: Inventor.HiddenLinesStatusEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the visible status of hidden lines.</summary>
[Guid("722380A6-EF10-4C81-A36D-214B13A61DC8")]
public enum HiddenLinesStatusEnum
{
  /// <summary>All hidden lines are visible.</summary>
  kAllHiddenLinesVisible = 118273, // 0x0001CE01
  /// <summary>Some hidden lines are visible.</summary>
  kSomeHiddenLinesVisible = 118274, // 0x0001CE02
  /// <summary>All hidden lines are invisible.</summary>
  kAllHiddenLinesInvisible = 118275, // 0x0001CE03
}
