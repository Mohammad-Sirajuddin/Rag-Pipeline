// Decompiled with JetBrains decompiler
// Type: Inventor.ButtonDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The ButtonDefinition object represents any command whose user interface is a button.</summary>
[CoClass(typeof (ButtonDefinitionClass))]
[Guid("DBADC913-8652-4B4E-B13E-B356CC4E9BEE")]
[ComImport]
public interface ButtonDefinition : ButtonDefinitionObject, ButtonDefinitionSink_Event
{
}
