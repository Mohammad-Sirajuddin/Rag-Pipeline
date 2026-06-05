// Decompiled with JetBrains decompiler
// Type: Inventor.DimensionTextAlignmentEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the dimension text update option in drawing document.</summary>
[Guid("9199A7D5-10ED-40F1-9AD9-0A27E8CB19CC")]
public enum DimensionTextAlignmentEnum
{
  /// <summary>Dimension text is fixed relative to the first anchor point.</summary>
  kMaintainViewPositionAlignment = 55553, // 0x0000D901
  /// <summary>Dimension text is updated to stay centered.</summary>
  kMaintainCenteredTextAlignment = 55554, // 0x0000D902
  /// <summary>All dimension text is updated to maintain relative position.</summary>
  kMaintainAllTextAlignment = 55555, // 0x0000D903
}
