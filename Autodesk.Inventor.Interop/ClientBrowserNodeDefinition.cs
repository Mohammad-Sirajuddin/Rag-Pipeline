// Decompiled with JetBrains decompiler
// Type: Inventor.ClientBrowserNodeDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The ClientBrowserNodeDefinition object derives from the BrowserNodeDefinition and contains the definition for a client-created node in the browser.</summary>
[Guid("CABA7470-1B47-492D-A62E-EE7213257C05")]
[CoClass(typeof (ClientBrowserNodeDefinitionClass))]
[ComImport]
public interface ClientBrowserNodeDefinition : 
  ClientBrowserNodeDefinitionObject,
  ClientBrowserNodeDefinitionSink_Event
{
}
