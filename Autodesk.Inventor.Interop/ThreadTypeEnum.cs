// Decompiled with JetBrains decompiler
// Type: Inventor.ThreadTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the kind of thread.</summary>
[Guid("57915218-6D98-4B7B-BAF6-9E9D4E32DD73")]
public enum ThreadTypeEnum
{
  /// <summary>Standard thread definition used.</summary>
  kStandardThread = 22017, // 0x00005601
  /// <summary>Tapered thread definition used.</summary>
  kTaperedThread = 22018, // 0x00005602
}
