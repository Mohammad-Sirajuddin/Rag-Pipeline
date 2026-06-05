// Decompiled with JetBrains decompiler
// Type: Inventor.AssemblyJointOriginDefinitionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum identifying the assembly joint origin definition type.</summary>
[Guid("30F11066-FC13-4E63-9FEA-3B05EC42E0A5")]
public enum AssemblyJointOriginDefinitionTypeEnum
{
  /// <summary>Infer Origin.</summary>
  kInferOriginDefinitionType = 106497, // 0x0001A001
  /// <summary>Offset Origin.</summary>
  kOffsetOriginDefinitionType = 106498, // 0x0001A002
  /// <summary>Origin Between Two Planar Faces.</summary>
  kBetweenTwoFacesOriginDefinitionType = 106499, // 0x0001A003
}
