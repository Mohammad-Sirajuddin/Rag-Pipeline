// Decompiled with JetBrains decompiler
// Type: Inventor.StatusEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Bit field describing the various action types.</summary>
[TypeLibType(TypeLibTypeFlags.FHidden)]
[Guid("49EADF43-58BD-4820-97F6-5AE87D4EF0BF")]
public enum StatusEnum
{
  /// <summary>Status of Yes.</summary>
  kStatusYes = 96001, // 0x00017701
  /// <summary>Status of No.</summary>
  kStatusNo = 96002, // 0x00017702
  /// <summary>Unknown status.</summary>
  kStatusUnknown = 96003, // 0x00017703
  /// <summary>Error occurred determining the status.</summary>
  kStatusError = 96004, // 0x00017704
}
