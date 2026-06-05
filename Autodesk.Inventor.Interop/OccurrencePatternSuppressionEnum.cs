// Decompiled with JetBrains decompiler
// Type: Inventor.OccurrencePatternSuppressionEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The type of occurrence pattern suppression.</summary>
[Guid("CCA028F5-03F2-430F-BAF4-38428718D84D")]
public enum OccurrencePatternSuppressionEnum
{
  /// <summary>All occurrences are suppressed.</summary>
  kAllSuppressed = 118529, // 0x0001CF01
  /// <summary>None occurrence is suppressed.</summary>
  kNoneSuppressed = 118530, // 0x0001CF02
  /// <summary>Some occurrences are suppressed.</summary>
  kSomeSuppressed = 118531, // 0x0001CF03
}
