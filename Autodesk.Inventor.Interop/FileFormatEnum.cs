// Decompiled with JetBrains decompiler
// Type: Inventor.FileFormatEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>File Format Enum.</summary>
[Guid("57016F38-68B4-4C0C-8F12-D121F3232EE6")]
public enum FileFormatEnum
{
  /// <summary>Microsoft Excel.</summary>
  kMicrosoftExcelFormat = 74498, // 0x00012302
  /// <summary>Text File Tab Delimited.</summary>
  kTextFileTabDelimitedFormat = 74501, // 0x00012305
  /// <summary>Text File Comma Delimited.</summary>
  kTextFileCommaDelimitedFormat = 74502, // 0x00012306
  /// <summary>Unicode Text File Tab Delimited.</summary>
  kUnicodeTextFileTabDelimitedFormat = 74503, // 0x00012307
  /// <summary>Unicode Text File Comma Delimited.</summary>
  kUnicodeTextFileCommaDelimitedFormat = 74504, // 0x00012308
}
