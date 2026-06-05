// Decompiled with JetBrains decompiler
// Type: Inventor.DocumentTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Document Types.</summary>
[Guid("C5198446-8417-11D2-B771-0060B0F159EF")]
public enum DocumentTypeEnum
{
  /// <summary>Unknown Document.</summary>
  kUnknownDocumentObject = 12289, // 0x00003001
  /// <summary>Part Document.</summary>
  kPartDocumentObject = 12290, // 0x00003002
  /// <summary>Assembly Document.</summary>
  kAssemblyDocumentObject = 12291, // 0x00003003
  /// <summary>Drawing Document.</summary>
  kDrawingDocumentObject = 12292, // 0x00003004
  /// <summary>Presentation Document.</summary>
  kPresentationDocumentObject = 12293, // 0x00003005
  /// <summary>Design Element Document.</summary>
  kDesignElementDocumentObject = 12294, // 0x00003006
  /// <summary>Foreign Model Document.</summary>
  kForeignModelDocumentObject = 12295, // 0x00003007
  /// <summary>SAT File Document.</summary>
  kSATFileDocumentObject = 12296, // 0x00003008
  /// <summary>No Document.</summary>
  kNoDocument = 12297, // 0x00003009
  /// <summary>Nesting Document.</summary>
  kNestingDocument = 12298, // 0x0000300A
}
