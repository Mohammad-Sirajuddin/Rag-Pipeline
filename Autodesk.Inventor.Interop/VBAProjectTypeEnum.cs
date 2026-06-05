// Decompiled with JetBrains decompiler
// Type: Inventor.VBAProjectTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Inventor's VBA Project Type.</summary>
[Guid("5E640188-6FBE-43D8-AF68-3350E80C0828")]
public enum VBAProjectTypeEnum
{
  /// <summary>Application VBA Project.</summary>
  kApplicationVBAProject = 30465, // 0x00007701
  /// <summary>Document VBA Project.</summary>
  kDocumentVBAProject = 30466, // 0x00007702
  /// <summary>User VBA Project.</summary>
  kUserVBAProject = 30467, // 0x00007703
}
