// Decompiled with JetBrains decompiler
// Type: Inventor._AssemblySolverNodeSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class _AssemblySolverNodeSink_SinkHelper : _AssemblySolverNodeSink
{
  public _AssemblySolverNodeSink_OnSolveEventHandler m_OnSolveDelegate;
  public int m_dwCookie;

  public virtual void OnSolve([In] NameValueMap obj0, [In] EventTimingEnum obj1)
  {
    if (this.m_OnSolveDelegate == null)
      return;
    this.m_OnSolveDelegate(obj0, obj1);
  }

  internal _AssemblySolverNodeSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnSolveDelegate = (_AssemblySolverNodeSink_OnSolveEventHandler) null;
  }
}
