// Decompiled with JetBrains decompiler
// Type: Inventor.AddInLicenseStatusEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>License Status of AddIn.</summary>
[Guid("80A5C2E4-88A5-42DF-9D98-6B0AADB49B98")]
public enum AddInLicenseStatusEnum
{
  /// <summary>The AddIn has not attempted to license itself therefor it is not possible to tell whether it is Licensed or Unlicensed.</summary>
  kAddInLicenseStatusUnlicensed = 76289, // 0x00012A01
  /// <summary>The AddIn has attempted to license itself and a valid license is available for the AddIn.</summary>
  kAddInLicenseStatusAvailable = 76290, // 0x00012A02
  /// <summary>The AddIn has attempted to license itself however a valid license is not available for the AddIn.</summary>
  kAddInLicenseStatusUnavailable = 76291, // 0x00012A03
}
