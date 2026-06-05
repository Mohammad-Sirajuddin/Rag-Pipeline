// Decompiled with JetBrains decompiler
// Type: Inventor.BIMConduitConnectionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Conduit Connection Types.</summary>
[Guid("468A79CC-67B6-4F22-BDEC-716705F8D4CC")]
public enum BIMConduitConnectionTypeEnum
{
  /// <summary>Compression Conduit Connection Type.</summary>
  kCompressionConduitConnectionType = 93153, // 0x00016BE1
  /// <summary>Glued Conduit Connection Type.</summary>
  kGluedConduitConnectionType = 93154, // 0x00016BE2
  /// <summary>Set Screw Conduit Connection Type.</summary>
  kSetScrewConduitConnectionType = 93155, // 0x00016BE3
  /// <summary>Threaded Conduit Connection Type.</summary>
  kThreadedConduitConnectionType = 93156, // 0x00016BE4
  /// <summary>Undefined Conduit Connection Type.</summary>
  kUndefinedConduitConnectionType = 93157, // 0x00016BE5
}
