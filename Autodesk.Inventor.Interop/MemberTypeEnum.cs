// Decompiled with JetBrains decompiler
// Type: Inventor.MemberTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Inventor's VBA Member Type.</summary>
[Guid("06906ECA-19CE-4A3E-9380-44965B9D4DC0")]
public enum MemberTypeEnum
{
  /// <summary>Event Member.</summary>
  kEventMember = 30721, // 0x00007801
  /// <summary>Sub-routine member.</summary>
  kSubMember = 30722, // 0x00007802
  /// <summary>Function member.</summary>
  kFunctionMember = 30723, // 0x00007803
  /// <summary>Property member.</summary>
  kPropertyMember = 30724, // 0x00007804
}
