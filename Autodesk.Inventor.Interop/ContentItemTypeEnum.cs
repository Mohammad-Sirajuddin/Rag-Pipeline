// Decompiled with JetBrains decompiler
// Type: Inventor.ContentItemTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the type of content item.</summary>
[Guid("DF502C3B-A38C-4640-9058-E2F9A72B2DC2")]
public enum ContentItemTypeEnum
{
  /// <summary>Using a category as the type of content item.</summary>
  kContentCategoryType = 57089, // 0x0000DF01
  /// <summary>Using a family as the type of content item.</summary>
  kContentFamilyType = 57090, // 0x0000DF02
  /// <summary>Using a member as the type of content item.</summary>
  kContentMemberType = 57091, // 0x0000DF03
}
