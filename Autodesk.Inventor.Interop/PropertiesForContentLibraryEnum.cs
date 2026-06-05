// Decompiled with JetBrains decompiler
// Type: Inventor.PropertiesForContentLibraryEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Content Library Component Properties {B9600981-DEE8-4547-8D7C-E525B3A1727A}.</summary>
[Guid("B85720C1-09EF-4E8F-A301-D2DE9128621E")]
public enum PropertiesForContentLibraryEnum
{
  /// <summary>DELETED.</summary>
  kLibraryLocationContentLibrary = 2,
  /// <summary>DELETED.</summary>
  kComponentTypeContentLibrary = 3,
  /// <summary>DELETED.</summary>
  kLibraryContentLibrary = 4,
  /// <summary>DELETED.</summary>
  k_SubLibraryContentLibrary = 5,
  /// <summary>Family: String (VT_BSTR), Read Only, No UI, Display name of this family.</summary>
  kFamilyContentLibrary = 6,
  /// <summary>DELETED.</summary>
  kMemberContentLibrary = 7,
  /// <summary>Member Revision: String (VT_BSTR), Read Only, No UI, Records any revision made to the values of the parameters that drive this particular member (values of the row in the table).</summary>
  kMemberRevisionContentLibrary = 8,
  /// <summary>Family Revision: String (VT_BSTR), Read Only, No UI, Records the revision made to the Family in general.</summary>
  kFamilyRevisionContentLibrary = 9,
  /// <summary>DELETED.</summary>
  kLibraryIdContentLibrary = 10, // 0x0000000A
  /// <summary>DELETED.</summary>
  kAuthoringToolContentLibrary = 11, // 0x0000000B
  /// <summary>DELETED.</summary>
  kSizeDesignationContentLibrary = 12, // 0x0000000C
  /// <summary>DELETED.</summary>
  kDomainCategoriesContentLibrary = 13, // 0x0000000D
  /// <summary>_PropertySet Schema Revision: String (VT_BSTR), Editable, No UI, Records the revision of the schema this property set is based on.</summary>
  k_PropertySetSchemaRevisionContentLibrary = 14, // 0x0000000E
  /// <summary>DELETED.</summary>
  kUserCategoriesContentLibrary = 15, // 0x0000000F
  /// <summary>DISCONTINUED.</summary>
  k_MonikerContentLibrary = 16, // 0x00000010
  /// <summary>FamilyId: String (VT_BSTR), Read Only, No UI, InternalName of the Family that forms its immutable identity.</summary>
  kFamilyIdContentLibrary = 17, // 0x00000011
  /// <summary>Family Revision Time: Date (VT_FILETIME), Read Only, No UI, Time the Family was last modified.</summary>
  kFamilyReviesionTimeContentLibrary = 18, // 0x00000012
  /// <summary>Family Folder: String (VT_BSTR), Read Only, No UI, Formal folder name assigned to this Member's Family by Content Center.</summary>
  kFamilyfolderContentLibrary = 19, // 0x00000013
  /// <summary>MemberId: String (VT_BSTR), Read Only, No UI, Row Id of the Member in the Family Table. Used to uniquely identify this Member in the Family Table.</summary>
  kMemberIdContentLibrary = 20, // 0x00000014
  /// <summary>Member FileName: String (VT_BSTR), Read Only, No UI, Formal filename assigned to this Member by the Content Center.</summary>
  kMemberFileNameContentLibrary = 21, // 0x00000015
}
