// Decompiled with JetBrains decompiler
// Type: Inventor.GeometricConstraintsBreakageEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Geometric Constraints Breakage Enum.</summary>
[Guid("3DF86436-5C03-4B65-8F7E-B5DD14279EB2")]
public enum GeometricConstraintsBreakageEnum
{
  /// <summary>Never Break.</summary>
  kNeverBreakGeometricConstraints = 58369, // 0x0000E401
  /// <summary>Always Break.</summary>
  kAlwaysBreakGeometricConstraints = 58370, // 0x0000E402
  /// <summary>Prompt.</summary>
  kPromptBreakGeometricConstraints = 58371, // 0x0000E403
}
