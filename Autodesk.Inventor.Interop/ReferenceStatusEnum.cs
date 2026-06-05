// Decompiled with JetBrains decompiler
// Type: Inventor.ReferenceStatusEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants signifying the state of the File Reference.</summary>
[Guid("5899FDCD-113A-4643-9A86-CA8D12E232AF")]
public enum ReferenceStatusEnum
{
  /// <summary>File's status is not known.</summary>
  kUnknownReference = 49665, // 0x0000C201
  /// <summary>File reference is up to date.</summary>
  kUpToDateReference = 49666, // 0x0000C202
  /// <summary>File reference is out of date as the referenced file has changed.</summary>
  kOutOfDateReference = 49667, // 0x0000C203
  /// <summary>File is either missing or can not be found at its location.</summary>
  kMissingReference = 49668, // 0x0000C204
  /// <summary>File reference has been replaced with another file.</summary>
  kReplacedReference = 49669, // 0x0000C205
}
