// Decompiled with JetBrains decompiler
// Type: Inventor.SplineFitMethodEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the fit type of a spline.</summary>
[Guid("39CA895D-76F5-11D5-8DF3-0010B541CAA8")]
public enum SplineFitMethodEnum
{
  /// <summary>Use the centripetal method of spline fitting.</summary>
  kSmoothSplineFit = 26369, // 0x00006701
  /// <summary>Use the minimum energy method of spline fitting.</summary>
  kSweetSplineFit = 26370, // 0x00006702
  /// <summary>Use the same method of spline fitting as AutoCAD.</summary>
  kACADSplineFit = 26371, // 0x00006703
}
