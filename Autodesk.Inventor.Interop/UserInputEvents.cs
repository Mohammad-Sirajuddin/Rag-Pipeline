// Decompiled with JetBrains decompiler
// Type: Inventor.UserInputEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The UserInputEvents object provides input event notification. For example, use of the context menu.</summary>
[CoClass(typeof (UserInputEventsClass))]
[Guid("2772058F-17D8-4969-8D46-51860F09AC9B")]
[ComImport]
public interface UserInputEvents : UserInputEventsObject, UserInputEventsSink_Event
{
}
