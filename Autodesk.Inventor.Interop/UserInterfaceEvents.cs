// Decompiled with JetBrains decompiler
// Type: Inventor.UserInterfaceEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>This object provides notification of environment and command bar reset events.</summary>
[CoClass(typeof (UserInterfaceEventsClass))]
[Guid("4B01DD28-A1AF-4387-9F24-2B87442C1E94")]
[ComImport]
public interface UserInterfaceEvents : UserInterfaceEventsObject, UserInterfaceEventsSink_Event
{
}
