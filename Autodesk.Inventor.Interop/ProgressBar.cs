// Decompiled with JetBrains decompiler
// Type: Inventor.ProgressBar
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The ProgressBar object represents an Inventor dialog to show the progress of a certain operation or a series of operations.</summary>
[Guid("3D157428-294A-4446-A33D-6BEA664F61D7")]
[CoClass(typeof (ProgressBarClass))]
[ComImport]
public interface ProgressBar : ProgressBarObject, ProgressBarSink_Event
{
}
