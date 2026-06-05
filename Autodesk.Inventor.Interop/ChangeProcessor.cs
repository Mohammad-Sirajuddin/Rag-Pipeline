// Decompiled with JetBrains decompiler
// Type: Inventor.ChangeProcessor
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The ChangeProcessor object is at the heart of Inventor's transaction and transcripting mechanism, exposed via its public API.</summary>
[Guid("62246192-FF8D-4715-997D-09E760061B5C")]
[CoClass(typeof (ChangeProcessorClass))]
[ComImport]
public interface ChangeProcessor : ChangeProcessorObject, ChangeProcessorSink_Event
{
}
