// Decompiled with JetBrains decompiler
// Type: Inventor.FieldFlagDirectionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Drawing weld symbol field flag direction type enum.</summary>
[Guid("3AD17994-BC4D-47A4-8C97-84B119130EC6")]
public enum FieldFlagDirectionTypeEnum
{
  /// <summary>The Field flag changes direction based on the leader direction.</summary>
  kAutomaticDirection = 123137, // 0x0001E101
  /// <summary>The Field flag always points to the left ignoring the direction of the leader.</summary>
  kFixedLeftDirection = 123138, // 0x0001E102
  /// <summary>The Field flag always points to the right ignoring the direction of the leader.</summary>
  kFixedRightDirection = 123139, // 0x0001E103
}
