// Decompiled with JetBrains decompiler
// Type: Inventor.StaggerTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants that define the stagger types.</summary>
[Guid("B9EFBD71-6136-4772-B66D-EF0A73C762E6")]
public enum StaggerTypeEnum
{
  /// <summary>None weld stagger.</summary>
  kNoWeldStagger = 124673, // 0x0001E701
  /// <summary>Mirror weld stagger.</summary>
  kMirrorWeldStagger = 124674, // 0x0001E702
  /// <summary>ANSI move weld stagger.</summary>
  kANSIMoveWeldStagger = 124675, // 0x0001E703
  /// <summary>ISO move weld stagger.</summary>
  kISOMoveWeldStagger = 124676, // 0x0001E704
}
