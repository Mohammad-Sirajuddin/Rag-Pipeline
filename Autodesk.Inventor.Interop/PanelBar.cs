// Decompiled with JetBrains decompiler
// Type: Inventor.PanelBar
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The PanelBar object represents the panel window in an environment. See the article in the overviews section.</summary>
[CoClass(typeof (PanelBarClass))]
[Guid("C2FEB1BC-115B-443B-A18C-F88B2FCBB7BA")]
[ComImport]
public interface PanelBar : PanelBarObject, PanelBarEventsSink_Event
{
}
