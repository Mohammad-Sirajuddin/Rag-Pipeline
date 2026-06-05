// Decompiled with JetBrains decompiler
// Type: Inventor.PromptMessageRestrictionsEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants enumerating the restrictions for the PromptMessage method.</summary>
[Guid("FC30104D-6D4D-4C05-9760-CBBEF00F9701")]
public enum PromptMessageRestrictionsEnum
{
  /// <summary>Allow all options.</summary>
  kNoRestrictions = 0,
  /// <summary>Disable 'Never prompt again'.</summary>
  kDontAllowNeverAgain = 1,
  /// <summary>Disable 'Don't prompt again this session'.</summary>
  kDontAllowNoMoreThisSession = 2,
  /// <summary>Disable 'Never prompt again' on Button 1.</summary>
  kDontAllowButton1NeverAgain = 8,
  /// <summary>Disable 'Don't prompt again this session' on Button 1.</summary>
  kDontAllowButton1NoMoreThisSession = 16, // 0x00000010
  /// <summary>Disable 'Never prompt again' on Button 2.</summary>
  kDontAllowButton2NeverAgain = 64, // 0x00000040
  /// <summary>Disable 'Don't prompt again this session' on Button 2.</summary>
  kDontAllowButton2NoMoreThisSession = 128, // 0x00000080
  /// <summary>Disable 'Never prompt again' on Button 3.</summary>
  kDontAllowButton3NeverAgain = 512, // 0x00000200
  /// <summary>Disable 'Don't prompt again this session' on Button 3.</summary>
  kDontAllowButton3NoMoreThisSession = 1024, // 0x00000400
}
