// Decompiled with JetBrains decompiler
// Type: Inventor.RelationshipValueTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum used to define the relationship value type.</summary>
[Guid("B2C44CF5-0EE8-4031-B01E-FF9F70643C2A")]
public enum RelationshipValueTypeEnum
{
  /// <summary>Angle Value.</summary>
  kRelationshipAngleValue = 103169, // 0x00019301
  /// <summary>Gap Value.</summary>
  kRelationshipGapValue = 103170, // 0x00019302
  /// <summary>Linear Position Value.</summary>
  kRelationshipLinearPositionValue = 103171, // 0x00019303
  /// <summary>Offset Value.</summary>
  kRelationshipOffsetValue = 103172, // 0x00019304
  /// <summary>Angular Position Value.</summary>
  kRelationshipAngularPositionValue = 103173, // 0x00019305
}
