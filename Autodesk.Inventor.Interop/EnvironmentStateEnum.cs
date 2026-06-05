// Decompiled with JetBrains decompiler
// Type: Inventor.EnvironmentStateEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum to indicate the state of the environment.</summary>
[Guid("A2C3ED67-66CC-40C3-A97C-BD07BE5A508E")]
public enum EnvironmentStateEnum
{
  /// <summary>Implies the Environment has been activated.</summary>
  kActivateEnvironmentState = 50945, // 0x0000C701
  /// <summary>Implies the Environment has been suspended.</summary>
  kSuspendEnvironmentState = 50946, // 0x0000C702
  /// <summary>Implies the Environment has been resumed.</summary>
  kResumeEnvironmentState = 50947, // 0x0000C703
  /// <summary>Implies the Environment has been terminated.</summary>
  kTerminateEnvironmentState = 50948, // 0x0000C704
  /// <summary>Implies a request to switch environments has been made.</summary>
  kRequestActivateEnvironmentState = 50949, // 0x0000C705
}
