// Decompiled with JetBrains decompiler
// Type: Inventor.DSLoadTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Type to indicate the type of load.</summary>
[Guid("8A62BA94-FB0D-40EF-BE50-DFF0ABC4DF6B")]
public enum DSLoadTypeEnum
{
  /// <summary>torque.</summary>
  kTorqueLoadType = 96001, // 0x00017701
  /// <summary>force.</summary>
  kForceLoadType = 96002, // 0x00017702
}
