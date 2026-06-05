// Decompiled with JetBrains decompiler
// Type: Inventor.PartsListLevelEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>PartsListLevel.</summary>
[Guid("AC28C669-4A1F-46E9-88C9-99E2ED080D9B")]
public enum PartsListLevelEnum
{
  /// <summary>First level components.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kFirstLevelComponents = 46593, // 0x0000B601
  /// <summary>Structured first level components.</summary>
  kStructured = 46593, // 0x0000B601
  /// <summary>Parts only.</summary>
  kPartsOnly = 46594, // 0x0000B602
  /// <summary>Structured all components.</summary>
  kStructuredAllLevels = 46595, // 0x0000B603
}
