// Decompiled with JetBrains decompiler
// Type: Inventor.PluginLicenseManagerEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>PluginLicenseManager Events Object.</summary>
[CoClass(typeof (PluginLicenseManagerEventsClass))]
[Guid("FA98595D-E7A6-4C19-810D-AC891DA24402")]
[ComImport]
public interface PluginLicenseManagerEvents : 
  PluginLicenseManagerEventsObject,
  PluginLicenseManagerEventsSink_Event
{
}
