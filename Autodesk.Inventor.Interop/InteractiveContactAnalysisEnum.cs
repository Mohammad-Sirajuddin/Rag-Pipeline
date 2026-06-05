// Decompiled with JetBrains decompiler
// Type: Inventor.InteractiveContactAnalysisEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of components which are used for interactive contact analysis.</summary>
[Guid("54B00B95-54D7-4726-A07C-ADAD9075BC6D")]
public enum InteractiveContactAnalysisEnum
{
  /// <summary>Components in the contact set are used as input.</summary>
  kContactSetOnlyInteractiveContact = 64769, // 0x0000FD01
  /// <summary>All components are used as input.</summary>
  kAllComponentsInteractiveContact = 64770, // 0x0000FD02
  /// <summary>None components are used as input.</summary>
  kSolverOffInteractiveContact = 64771, // 0x0000FD03
}
