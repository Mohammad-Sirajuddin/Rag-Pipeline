// Decompiled with JetBrains decompiler
// Type: Inventor.DocumentSubTypeHandler
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Represents a ControlDefinitionHandler Object.</summary>
[Guid("CAEB520A-F52E-4F2B-AE02-CE0BF9944814")]
[CoClass(typeof (DocumentSubTypeHandlerClass))]
[ComImport]
public interface DocumentSubTypeHandler : 
  DocumentSubTypeHandlerObject,
  DocumentSubTypeHandlerEventsSink_Event
{
}
