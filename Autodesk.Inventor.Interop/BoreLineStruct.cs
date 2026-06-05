// Decompiled with JetBrains decompiler
// Type: Inventor.BoreLineStruct
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct BoreLineStruct
{
  [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
  public double[] m_point;
  [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
  public double[] m_direction;
  public double m_front;
  public double m_back;
  public double m_radius;
}
