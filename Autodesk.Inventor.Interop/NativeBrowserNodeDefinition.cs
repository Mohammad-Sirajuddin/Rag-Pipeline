// Decompiled with JetBrains decompiler
// Type: Inventor.NativeBrowserNodeDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The BrowserNodeDefinition object contains the definition of a node in the browser.</summary>
[Guid("FAD47DA5-3A14-4A2C-9A70-7BCDD992D8A7")]
[CoClass(typeof (NativeBrowserNodeDefinitionClass))]
[ComImport]
public interface NativeBrowserNodeDefinition : 
  NativeBrowserNodeDefinitionObject,
  BrowserNodeDefinitionSink_Event
{
}
