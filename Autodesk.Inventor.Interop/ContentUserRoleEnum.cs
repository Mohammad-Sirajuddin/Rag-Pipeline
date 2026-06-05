// Decompiled with JetBrains decompiler
// Type: Inventor.ContentUserRoleEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants enumerating the various types of user roles relative to Content Center.</summary>
[Guid("5471E2FE-BE8B-4CA5-AABB-E618331E032D")]
public enum ContentUserRoleEnum
{
  /// <summary>User can query and consume Content.</summary>
  kContentConsumer,
  /// <summary>User can edit Content.</summary>
  kContentEditor,
  /// <summary>User can Publish new Content.</summary>
  kContentPublisher,
}
