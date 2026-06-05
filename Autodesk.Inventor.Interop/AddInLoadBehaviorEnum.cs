// Decompiled with JetBrains decompiler
// Type: Inventor.AddInLoadBehaviorEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>AddIn Load Behavior.</summary>
[Guid("5363A2A6-7D80-47B5-A27E-80BA79F51DC3")]
public enum AddInLoadBehaviorEnum
{
  /// <summary>The AddIn will be loaded when Inventor starts up.</summary>
  kLoadImmediately = 94721, // 0x00017201
  /// <summary>The AddIn will be loaded when the Part applet loads.</summary>
  kLoadWithParts = 94722, // 0x00017202
  /// <summary>The AddIn will be loaded when the Assembly applet loads.</summary>
  kLoadWithAssemblies = 94723, // 0x00017203
  /// <summary>The AddIn will be loaded when the Drawing applet loads.</summary>
  kLoadWithPresentations = 94724, // 0x00017204
  /// <summary>The AddIn will be loaded when the Presentation applet loads.</summary>
  kLoadWithDrawings = 94725, // 0x00017205
  /// <summary>The AddIn will be loaded on demand - the user has no control over load behavior.</summary>
  kLoadOnDemand = 94726, // 0x00017206
  /// <summary>The AddIn's load status unknown.</summary>
  kLoadBehaviorUnknown = 94727, // 0x00017207
}
