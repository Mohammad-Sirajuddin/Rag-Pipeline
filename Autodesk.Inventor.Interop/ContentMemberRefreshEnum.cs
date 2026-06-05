// Decompiled with JetBrains decompiler
// Type: Inventor.ContentMemberRefreshEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating refresh out-of-date part of not.</summary>
[Guid("74FAF7A8-6339-4815-B3DF-9213E37D5637")]
public enum ContentMemberRefreshEnum
{
  /// <summary>User Default Content Center Setting of Application options dialog.</summary>
  kUseDefaultRefreshSetting = 1,
  /// <summary>Always refresh out-of-date parts if cache parts are out-of-date.</summary>
  kRefreshOutOfDateParts = 2,
  /// <summary>Do not refresh out-of-date parts if cache parts exist.</summary>
  kDoNotRefreshOutOfDateParts = 3,
}
