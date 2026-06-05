// Decompiled with JetBrains decompiler
// Type: Inventor.AddInAutomation
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>IUnknown of its Automation interface that an AddIn may return. Enables other applications to get at it.</summary>
[Guid("00000000-0000-0000-C000-000000000046")]
[CoClass(typeof (AddInAutomationClass))]
[ComImport]
public interface AddInAutomation
{
}
