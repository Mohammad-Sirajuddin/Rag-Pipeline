// Decompiled with JetBrains decompiler
// Type: Inventor.ModelDiameterFromThreadEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the specific diameter out of the thread definition that is to be used for modeling.</summary>
[Guid("41349401-8370-4FED-AFB7-5965EC34B906")]
public enum ModelDiameterFromThreadEnum
{
  /// <summary>Diameter of cylindrical face in the model is picked as the Major Thread diameter.</summary>
  kThreadMajorDiameter = 21761, // 0x00005501
  /// <summary>Diameter of cylindrical face in the model is picked as the Minor Thread diameter.</summary>
  kThreadMinorDiameter = 21762, // 0x00005502
  /// <summary>Diameter of cylindrical face in the model is picked as the Pitch diameter of the Thread.</summary>
  kThreadPitchDiameter = 21763, // 0x00005503
  /// <summary>Diameter of cylindrical face in the model is picked as the Tap Drill diameter of the Thread.</summary>
  kThreadTapDrillDiameter = 21764, // 0x00005504
}
