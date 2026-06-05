// Decompiled with JetBrains decompiler
// Type: Inventor.DesignViewTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the type of the design view.</summary>
[Guid("4545E3EA-632E-42B3-A0EB-DF3978A1DC20")]
public enum DesignViewTypeEnum
{
  /// <summary>The master design view.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kMasterDesignViewType = 57345, // 0x0000E001
  /// <summary>The primary design view.</summary>
  kPrimaryDesignViewType = 57345, // 0x0000E001
  /// <summary>A private design view.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kPrivateDesignViewType = 57346, // 0x0000E002
  /// <summary>A public design view.</summary>
  kPublicDesignViewType = 57347, // 0x0000E003
  /// <summary>A transient design view.</summary>
  kTransientDesignViewType = 57348, // 0x0000E004
  /// <summary>The design view with all components visible.</summary>
  kAllVisibleDesignViewType = 57349, // 0x0000E005
  /// <summary>The design view with all components invisible.</summary>
  kNothingVisibleDesignViewType = 57350, // 0x0000E006
  /// <summary>The last active design view.</summary>
  kLastActiveDesignViewType = 57351, // 0x0000E007
}
