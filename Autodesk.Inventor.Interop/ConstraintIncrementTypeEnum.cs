// Decompiled with JetBrains decompiler
// Type: Inventor.ConstraintIncrementTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum used to define the increment type for driving constraints.</summary>
[Guid("4AA1FE3E-7847-4D12-8932-390032BC2432")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public enum ConstraintIncrementTypeEnum
{
  /// <summary>Increment as amount of value.</summary>
  kIncrementAsAmountOfValue = 94465, // 0x00017101
  /// <summary>Increment as number of steps.</summary>
  kIncrementAsNumberOfSteps = 94466, // 0x00017102
}
