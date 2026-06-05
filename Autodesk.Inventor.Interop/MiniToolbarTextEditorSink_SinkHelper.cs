// Decompiled with JetBrains decompiler
// Type: Inventor.MiniToolbarTextEditorSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class MiniToolbarTextEditorSink_SinkHelper : MiniToolbarTextEditorSink
{
  public MiniToolbarTextEditorSink_OnChangeEventHandler m_OnChangeDelegate;
  public MiniToolbarTextEditorSink_OnEnterEventHandler m_OnEnterDelegate;
  public MiniToolbarTextEditorSink_OnExitEventHandler m_OnExitDelegate;
  public int m_dwCookie;

  public virtual void OnChange()
  {
    if (this.m_OnChangeDelegate == null)
      return;
    this.m_OnChangeDelegate();
  }

  public virtual void OnEnter()
  {
    if (this.m_OnEnterDelegate == null)
      return;
    this.m_OnEnterDelegate();
  }

  public virtual void OnExit()
  {
    if (this.m_OnExitDelegate == null)
      return;
    this.m_OnExitDelegate();
  }

  internal MiniToolbarTextEditorSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnChangeDelegate = (MiniToolbarTextEditorSink_OnChangeEventHandler) null;
    this.m_OnEnterDelegate = (MiniToolbarTextEditorSink_OnEnterEventHandler) null;
    this.m_OnExitDelegate = (MiniToolbarTextEditorSink_OnExitEventHandler) null;
  }
}
