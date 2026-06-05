// Decompiled with JetBrains decompiler
// Type: Inventor.ContentCenterDecimalMarkerOptionEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum specifies decimal marker for number within filenames of parts instantiated from Content Center.</summary>
[Guid("A1A2D4D1-8A0C-4F41-94D1-047EDD50F98C")]
public enum ContentCenterDecimalMarkerOptionEnum
{
  /// <summary>Local system settings will be used to obtain decimal markers as they appear in content center filenames.</summary>
  kCCDecimalMarkerOptionDefault = 82433, // 0x00014201
  /// <summary>Period will be used as a decimal marker for content center filenames.</summary>
  kCCDecimalMarkerOptionPeriod = 82434, // 0x00014202
  /// <summary>Comma will be used as a decimal marker for content center filenames.</summary>
  kCCDecimalMarkerOptionComma = 82435, // 0x00014203
}
