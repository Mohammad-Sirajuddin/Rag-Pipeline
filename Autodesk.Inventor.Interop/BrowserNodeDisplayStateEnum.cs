// Decompiled with JetBrains decompiler
// Type: Inventor.BrowserNodeDisplayStateEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Browser node display state.</summary>
[Guid("8C888799-0D07-4A17-BF7E-54FD92B0A1FC")]
public enum BrowserNodeDisplayStateEnum
{
  /// <summary>Default display state of a browser node. Use this to reset a browser node's display state.</summary>
  kDefaultDisplayState = 46849, // 0x0000B701
  /// <summary>Mimics the browser node of an assembly occurrence in in-place-edit state.</summary>
  kActivateDisplayState = 46850, // 0x0000B702
  /// <summary>Mimics the browser node of a feature in rollback state.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kRollbackEditDisplayState = 46851, // 0x0000B703
  /// <summary>Display state indicating that the subject corresponding to this node is sick.</summary>
  kSickDisplayState = 46852, // 0x0000B704
  /// <summary>Display state indicating that the subject corresponding to this node is comatose.</summary>
  kComatoseDisplayState = 46853, // 0x0000B705
  /// <summary>Display state indicating that the subject corresponding to this node is suppressed.</summary>
  kSuppressDisplayState = 46854, // 0x0000B706
  /// <summary>Display state indicating that this node has a checkbox state icon.</summary>
  kCheckBoxDisplayState = 46855, // 0x0000B707
  /// <summary>Display state indicating that this node has a unresolved state icon.</summary>
  kUnresolvedDisplayState = 46856, // 0x0000B708
  /// <summary>Display state indicating that this node has a update required state icon.</summary>
  kUpdateRequiredDisplayState = 46857, // 0x0000B709
  /// <summary>Display state indicating that this node has a adaptive state icon.</summary>
  kAdaptiveDisplayState = 46858, // 0x0000B70A
  /// <summary>Display state indicating that this node has a adaptive warning state icon.</summary>
  kAdaptiveWarningDisplayState = 46859, // 0x0000B70B
  /// <summary>Display state indicating that this node has a adaptive error state icon.</summary>
  kAdaptiveErrorDisplayState = 46860, // 0x0000B70C
  /// <summary>Display state indicating that this node has a contact set state icon.</summary>
  kContactSetDisplayState = 46861, // 0x0000B70D
  /// <summary>Display state indicating that this node has a sick positional variation state icon.</summary>
  kYellowCheckBoxDisplayState = 46862, // 0x0000B70E
  /// <summary>Display state indicating that this node has a independant adaptivity state icon.</summary>
  kIndependantAdaptivityDisplayState = 46863, // 0x0000B70F
  /// <summary>Display state indicating that this node has a  referenced document needs update state icon.</summary>
  kReferencedDocNeedsUpdateDisplayState = 46864, // 0x0000B710
  /// <summary>Display state indicating that this node has a cyclic state icon.</summary>
  kCyclicDisplayState = 46865, // 0x0000B711
  /// <summary>Display state indicating that this node has an exclude state icon.</summary>
  kExcludeDisplayState = 46866, // 0x0000B712
  /// <summary>Display state indicating that this node has an AT Invisible state icon.</summary>
  kGrayCheckBoxDisplayState = 46867, // 0x0000B713
  /// <summary>Display state indicating that this node has a bold browser font.</summary>
  kBoldDisplayState = 46868, // 0x0000B714
  /// <summary>Display state indicating that this node has a green check state icon.</summary>
  kGreenCheckDisplayState = 46869, // 0x0000B715
}
