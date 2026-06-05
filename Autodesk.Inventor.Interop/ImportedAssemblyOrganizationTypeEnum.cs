// Decompiled with JetBrains decompiler
// Type: Inventor.ImportedAssemblyOrganizationTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Specifies the assembly organization type.</summary>
[Guid("F0E5FA97-1901-41A9-BE7C-08438D266DC4")]
public enum ImportedAssemblyOrganizationTypeEnum
{
  /// <summary>Indicates the assembly structure is retained.</summary>
  kImportedAsAssembly = 108545, // 0x0001A801
  /// <summary>Indicates assembly structure is converted to multibody parts.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kAImportedAsMultibodyPart = 108546, // 0x0001A802
  /// <summary>Indicates assembly structure is converted to multibody parts.</summary>
  kImportedAsMultibodyPart = 108546, // 0x0001A802
  /// <summary>Indicates assembly structure is converted to composite features.</summary>
  kImportedAsCompositeFeaturePart = 108547, // 0x0001A803
}
