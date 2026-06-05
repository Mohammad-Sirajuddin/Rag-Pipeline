// Decompiled with JetBrains decompiler
// Type: Inventor.ChangeDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The ChangeDefinition object is obtained from the ChangeManager object. It's purpose is to provide a ChangeProcessor object via the CreateChangeProcessor method, according to the settings of the ChangeDefinition object.</summary>
[CoClass(typeof (ChangeDefinitionClass))]
[Guid("4F8D5D47-63F7-4690-A06D-54D7311A2566")]
[ComImport]
public interface ChangeDefinition : ChangeDefinitionObject, ChangeDefinitionSink_Event
{
}
