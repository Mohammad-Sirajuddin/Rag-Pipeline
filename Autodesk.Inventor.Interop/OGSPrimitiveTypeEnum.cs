// Decompiled with JetBrains decompiler
// Type: Inventor.OGSPrimitiveTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>types of OGSPrimitive.</summary>
[Guid("EC761D6D-73DD-44A7-A641-07A6A40EC64A")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public enum OGSPrimitiveTypeEnum
{
  /// <summary>None.</summary>
  kNoneOGSPrimitiveType = 99841, // 0x00018601
  /// <summary>Point List.</summary>
  kPointListOGSPrimitiveType = 99842, // 0x00018602
  /// <summary>Line List.</summary>
  kLineListOGSPrimitiveType = 99843, // 0x00018603
  /// <summary>Line Strip.</summary>
  kLineStripOGSPrimitiveType = 99844, // 0x00018604
  /// <summary>Triangle List.</summary>
  kTriangleListOGSPrimitiveType = 99845, // 0x00018605
  /// <summary>Triangle Strip.</summary>
  kTriangleStripOGSPrimitiveType = 99846, // 0x00018606
}
