// Decompiled with JetBrains decompiler
// Type: Inventor.EnvironmentBaseHandlerEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class EnvironmentBaseHandlerEventsSink_SinkHelper : EnvironmentBaseHandlerEventsSink
{
  public EnvironmentBaseHandlerEventsSink_OnActivateEventHandler m_OnActivateDelegate;
  public EnvironmentBaseHandlerEventsSink_OnDeactivateEventHandler m_OnDeactivateDelegate;
  public int m_dwCookie;

  public virtual void OnActivate()
  {
    if (this.m_OnActivateDelegate == null)
      return;
    this.m_OnActivateDelegate();
  }

  public virtual void OnDeactivate()
  {
    if (this.m_OnDeactivateDelegate == null)
      return;
    this.m_OnDeactivateDelegate();
  }

  internal EnvironmentBaseHandlerEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnActivateDelegate = (EnvironmentBaseHandlerEventsSink_OnActivateEventHandler) null;
    this.m_OnDeactivateDelegate = (EnvironmentBaseHandlerEventsSink_OnDeactivateEventHandler) null;
  }
}
