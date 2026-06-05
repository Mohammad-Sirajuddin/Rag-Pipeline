// Decompiled with JetBrains decompiler
// Type: Inventor.LicenseRoleEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enumerator that defines license role type.</summary>
[Guid("50ACFA1C-A278-441C-8692-476B34E802C8")]
public enum LicenseRoleEnum
{
  /// <summary>License role host. The feature/service is for core functionalities of product.</summary>
  kLicenseRoleHost = 121857, // 0x0001DC01
  /// <summary>License role plugin. The feature/service which can be installed seperately from product.</summary>
  kLicenseRolePlugin = 121858, // 0x0001DC02
  /// <summary>License role extension. The feature/service for non-core functionalities of product.</summary>
  kLicenseRoleExtension = 121859, // 0x0001DC03
}
