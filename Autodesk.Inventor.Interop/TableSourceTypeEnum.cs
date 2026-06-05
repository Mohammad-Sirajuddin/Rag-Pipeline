// Decompiled with JetBrains decompiler
// Type: Inventor.TableSourceTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the source types for the tables.</summary>
[Guid("BBDF37AB-6399-44C9-B725-34EA80F47292")]
public enum TableSourceTypeEnum
{
  /// <summary>Constants identifying no table source.</summary>
  kNoTableSource = 77057, // 0x00012D01
  /// <summary>Constants identifying bend table source.</summary>
  kBendTableSource = 77058, // 0x00012D02
  /// <summary>Constants identifying configuration table source.</summary>
  kConfigurationTableSource = 77059, // 0x00012D03
  /// <summary>Constants identifying excel table source.</summary>
  kExcelTableSource = 77060, // 0x00012D04
  /// <summary>Constants identifying CSV table source.</summary>
  kCSVTableSource = 77061, // 0x00012D05
}
