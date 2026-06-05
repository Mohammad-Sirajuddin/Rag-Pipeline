// Decompiled with JetBrains decompiler
// Type: Inventor.SelectPrismStruct
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComConversionLoss]
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct SelectPrismStruct
{
  [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
  public double[] m_point;
  [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
  public double[] m_direction;
  public double m_front;
  public double m_back;
  public uint m_nPoints;
  [ComConversionLoss]
  public IntPtr m_pPoints;
  public uint m_type;
}
