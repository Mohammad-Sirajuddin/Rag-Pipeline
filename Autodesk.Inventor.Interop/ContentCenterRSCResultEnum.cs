// Decompiled with JetBrains decompiler
// Type: Inventor.ContentCenterRSCResultEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating result of refresh standard components process.</summary>
[Guid("DD2821BD-1BCC-48B8-BF84-700A6E31F8AB")]
public enum ContentCenterRSCResultEnum
{
  /// <summary>Succeeded.</summary>
  kRSCNoError = 80129, // 0x00013901
  /// <summary>Error: Unknown fail. Check the assembly for consistency.</summary>
  kRSCUnknownFailed = 80145, // 0x00013911
  /// <summary>Info: Pipes from Tube&amp;Pipe are excluded from refreshing. Part has been skipped.</summary>
  kRSCPartIsTPPipe = 80161, // 0x00013921
  /// <summary>Info: Part is from Tube&amp;Pipe while Tube&amp;Pipe add-in is not loaded. Part has been skipped.</summary>
  kRSCNoTPAddInLoadedForTPPart = 80162, // 0x00013922
  /// <summary>Warning: Family is sick. Family requires re-author. Part has been skipped.</summary>
  kRSCFamilyHealthRequiresReAuthor = 80177, // 0x00013931
  /// <summary>Warning: Family is sick. Family table updated incompletely. Part has been skipped.</summary>
  kRSCFamilyHealthTableUpdateIncomplete = 80178, // 0x00013932
  /// <summary>Warning: Family is sick. Missing category parameters map in family. Part has been skipped.</summary>
  kRSCFamilyHealthMissingCatParamMap = 80179, // 0x00013933
  /// <summary>Warning: Family is sick. Family requires re-author and family table updated incompletely. Part has been skipped.</summary>
  kRSCFamilyHealthOutOfDateWithTable = 80180, // 0x00013934
  /// <summary>Warning: Family is sick. Family requires re-author and missing parameters map. Part has been skipped.</summary>
  kRSCFamilyHealthOutOfDateWithCategory = 80181, // 0x00013935
  /// <summary>Warning: Family is sick. Family table has been updated incompletely and family is missing category parameters map. Part has been skipped.</summary>
  kRSCFamilyHealthOutOfDateWithTableAndCategory = 80182, // 0x00013936
  /// <summary>Warning: Family is sick. Family is in a bad shape. Part has been skipped.</summary>
  kRSCFamilyHealthOutOfDateWithAuthorTableAndCategory = 80183, // 0x00013937
  /// <summary>Warning: Instancing failed. Unknown instancing error. Part has been skipped.</summary>
  kRSCInstancingUnknownError = 80193, // 0x00013941
  /// <summary>Warning: Instancing failed. Missing file write permission. Part has been skipped.</summary>
  kRSCInstancingMissingFileWritePermission = 80194, // 0x00013942
  /// <summary>Warning: Instancing failed. Part is coming from different family. Part has been skipped.</summary>
  kRSCInstancingDifferentFamily = 80195, // 0x00013943
  /// <summary>Warning: Instancing failed. Part is coming from different member. Part has been skipped.</summary>
  kRSCInstancingDifferentMember = 80196, // 0x00013944
  /// <summary>Warning: Instancing failed. Missing material. Part has been skipped.</summary>
  kRSCInstancingMaterialNotFound = 80197, // 0x00013945
  /// <summary>Warning: Instancing failed. Part file name exceeds allowed length. Part has been skipped.</summary>
  kRSCInstancingLongFilename = 80198, // 0x00013946
  /// <summary>Warning: Instancing failed. Suppress/unsuppress feature failed. Part has been skipped.</summary>
  kRSCInstancingFeatureSuppressFail = 80199, // 0x00013947
  /// <summary>Warning: Instancing failed. Missing thread/hole feature. Part has been skipped.</summary>
  kRSCInstancingThreadFeatureNotFound = 80200, // 0x00013948
  /// <summary>Warning: Instancing failed. Failed to create thread/hole feature. Part has been skipped.</summary>
  kRSCInstancingThreadCreateFail = 80201, // 0x00013949
  /// <summary>Warning: Instancing failed. Invalid member value for column. Part has been skipped.</summary>
  kRSCInstancingInvalidMemberValue = 80202, // 0x0001394A
  /// <summary>Warning: New part has been created, but replacing of part failed. Part has been skipped.</summary>
  kRSCReplaceFailed = 80209, // 0x00013951
}
