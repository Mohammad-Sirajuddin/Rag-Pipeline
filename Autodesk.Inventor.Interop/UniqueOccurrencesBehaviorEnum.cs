// Decompiled with JetBrains decompiler
// Type: Inventor.UniqueOccurrencesBehaviorEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants that define the special behaviors to assign to the occurrences provided by the UniqueOccurrences argument.</summary>
[Guid("D855DB13-E64D-474F-9BA5-E5BDFA44B44F")]
public enum UniqueOccurrencesBehaviorEnum
{
  /// <summary>Single Part Rigid Body.</summary>
  kSinglePartRigidBody = 1,
  /// <summary>Retain DOF.</summary>
  kRetainDOF = 2,
  /// <summary>Lock DOF.</summary>
  kLockDOF = 4,
}
