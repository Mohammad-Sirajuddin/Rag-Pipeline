// Decompiled with JetBrains decompiler
// Type: Inventor.PartsListFileFormatEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>PartsList File Format Enum.</summary>
[Guid("F17B5DAD-0EC9-45AF-AFDF-4E6CE7056EE9")]
public enum PartsListFileFormatEnum
{
  /// <summary>Microsoft Excel.</summary>
  kMicrosoftExcel = 48642, // 0x0000BE02
  /// <summary>Text File Tab Delimited.</summary>
  kTextFileTabDelimited = 48646, // 0x0000BE06
  /// <summary>Text File Comma Delimited.</summary>
  kTextFileCommaDelimited = 48647, // 0x0000BE07
  /// <summary>Unicode Text File Tab Delimited.</summary>
  kUnicodeTextFileTabDelimited = 48648, // 0x0000BE08
  /// <summary>Unicode Text File Comma Delimited.</summary>
  kUnicodeTextFileCommaDelimited = 48649, // 0x0000BE09
}
