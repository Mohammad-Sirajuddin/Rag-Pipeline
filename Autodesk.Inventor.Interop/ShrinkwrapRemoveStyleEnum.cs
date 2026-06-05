// Decompiled with JetBrains decompiler
// Type: Inventor.ShrinkwrapRemoveStyleEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying how holes/chamfers/fillets/pockets are removed.</summary>
[Guid("6D8DA6D4-18E4-40C3-9D2E-58F8D3B8818E")]
public enum ShrinkwrapRemoveStyleEnum
{
  /// <summary>Do not remove any.</summary>
  kShrinkwrapRemoveNone = 114689, // 0x0001C001
  /// <summary>Remove all.</summary>
  kShrinkwrapRemoveAll = 114690, // 0x0001C002
  /// <summary>Remove in range.</summary>
  kShrinkwrapRemoveByRange = 114691, // 0x0001C003
}
