// Decompiled with JetBrains decompiler
// Type: Inventor.DraftAngleConstraintTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum describes the draft angle constraint type.</summary>
[Guid("C132A775-1043-4096-98B9-0EF816F0D061")]
public enum DraftAngleConstraintTypeEnum
{
  /// <summary>The draft angle for one way face draft.</summary>
  kOneWayDraftAngle = 108289, // 0x0001A701
  /// <summary>The draft angles are symmetric on both sides of the parting tool.</summary>
  kSymmetricDraftAngles = 108290, // 0x0001A702
  /// <summary>The draft angles are asymmetric on two sides of the parting tool.</summary>
  kAsymmetricDraftAngles = 108291, // 0x0001A703
  /// <summary>The minimum draft angle that will be applied to the one side of the parting tool.</summary>
  kSideOneMinDraftAngle = 108292, // 0x0001A704
  /// <summary>The minimum draft angle that will be applied to the other side of the parting tool.</summary>
  kSideTwoMinDraftAngle = 108293, // 0x0001A705
  /// <summary>The minimum draft angle that will be applied to both sides of the parting tool.</summary>
  kBothSidesMinDraftAngle = 108294, // 0x0001A706
}
