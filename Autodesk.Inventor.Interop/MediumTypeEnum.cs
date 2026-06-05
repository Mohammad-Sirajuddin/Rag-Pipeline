// Decompiled with JetBrains decompiler
// Type: Inventor.MediumTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the type of medium data.</summary>
[Guid("07DE33DB-45CF-4851-83AD-FF2E95FEA794")]
public enum MediumTypeEnum
{
  /// <summary>Using file name as the type of medium data.</summary>
  kFileNameMedium = 56577, // 0x0000DD01
  /// <summary>Using DataObject as the type of medium data.</summary>
  kDataObjectMedium = 56578, // 0x0000DD02
  /// <summary>Using stream as the type of medium data.</summary>
  kStreamMedium = 56579, // 0x0000DD03
  /// <summary>Using string as the type of medium data.</summary>
  kStringMedium = 56580, // 0x0000DD04
}
