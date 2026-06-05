// Decompiled with JetBrains decompiler
// Type: Inventor.ButtonDefinitionSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class ButtonDefinitionSink_SinkHelper : ButtonDefinitionSink
{
  public ButtonDefinitionSink_OnExecuteEventHandler m_OnExecuteDelegate;
  public ButtonDefinitionSink_OnHelpEventHandler m_OnHelpDelegate;
  public int m_dwCookie;

  public virtual void OnExecute([In] NameValueMap obj0)
  {
    if (this.m_OnExecuteDelegate == null)
      return;
    this.m_OnExecuteDelegate(obj0);
  }

  public virtual void OnHelp([In] NameValueMap obj0, [In] ref HandlingCodeEnum obj1)
  {
    if (this.m_OnHelpDelegate == null)
      return;
    this.m_OnHelpDelegate(obj0, out obj1);
  }

  internal ButtonDefinitionSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnExecuteDelegate = (ButtonDefinitionSink_OnExecuteEventHandler) null;
    this.m_OnHelpDelegate = (ButtonDefinitionSink_OnHelpEventHandler) null;
  }
}
