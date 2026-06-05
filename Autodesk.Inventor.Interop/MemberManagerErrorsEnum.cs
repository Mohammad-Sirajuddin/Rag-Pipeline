// Decompiled with JetBrains decompiler
// Type: Inventor.MemberManagerErrorsEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Member Manager Error Type.</summary>
[Guid("1554BDD7-289C-4A3D-A57C-612AE5D6F5A7")]
public enum MemberManagerErrorsEnum
{
  /// <summary>No error.</summary>
  kMemberManagerNoError = 50410511, // 0x0301340F
  /// <summary>Unknown error.</summary>
  kMemberManagerUnknown = 50410512, // 0x03013410
  /// <summary>Vault file status method failed.</summary>
  kMemberManagerVaultFileStatusFail = 50410513, // 0x03013411
  /// <summary>Vault checkout method failed.</summary>
  kMemberManagerVaultCheckoutFail = 50410514, // 0x03013412
  /// <summary>Vault checkout method failed.</summary>
  kMemberManagerVaultGetLatestVersionFail = 50410515, // 0x03013413
  /// <summary>File write permission is missing.</summary>
  kMemberManagerMissingFileWritePermission = 50410516, // 0x03013414
  /// <summary>The existing part file is coming from different family.</summary>
  kMemberManagerDifferentFamily = 50410517, // 0x03013415
  /// <summary>The existing part file is coming from different member.</summary>
  kMemberManagerDifferentMember = 50410518, // 0x03013416
  /// <summary>Material is not found by reference key.</summary>
  kMemberManagerMaterialNotFound = 50410519, // 0x03013417
  /// <summary>The part file name exceeds allowed length.</summary>
  kMemberManagerLongFilename = 50410520, // 0x03013418
  /// <summary>Feature can't be suppressed/unsuppressedd.</summary>
  kMemberManagerFeatureSuppressFail = 50410521, // 0x03013419
  /// <summary>Thread/hole feature can't be found by reference key.</summary>
  kMemberManagerThreadFeatureNotFound = 50410522, // 0x0301341A
  /// <summary>Thread/hole feature create method failed.</summary>
  kMemberManagerThreadCreateFail = 50410523, // 0x0301341B
  /// <summary>Invalid member value for column.</summary>
  kMemberManagerInvalidMemberValue = 50410524, // 0x0301341C
  /// <summary>Template model parameters mismatch.</summary>
  kMemberManagerInvalidTemplateModelParameters = 50410526, // 0x0301341E
  /// <summary>Template user pararameters mismatch.</summary>
  kMemberManagerInvalidTemplateUserParameters = 50410527, // 0x0301341F
}
