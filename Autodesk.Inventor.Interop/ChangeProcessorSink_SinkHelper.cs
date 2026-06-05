// Decompiled with JetBrains decompiler
// Type: Inventor.ChangeProcessorSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class ChangeProcessorSink_SinkHelper : ChangeProcessorSink
{
  public ChangeProcessorSink_OnExecuteEventHandler m_OnExecuteDelegate;
  public ChangeProcessorSink_OnReadFromScriptEventHandler m_OnReadFromScriptDelegate;
  public ChangeProcessorSink_OnWriteToScriptEventHandler m_OnWriteToScriptDelegate;
  public ChangeProcessorSink_OnTerminateEventHandler m_OnTerminateDelegate;
  public int m_dwCookie;

  public virtual void OnExecute([In] _Document obj0, [In] NameValueMap obj1, [In] ref bool obj2)
  {
    if (this.m_OnExecuteDelegate == null)
      return;
    this.m_OnExecuteDelegate(obj0, obj1, ref obj2);
  }

  public virtual void OnReadFromScript([In] _Document obj0, [In] string obj1, [In] NameValueMap obj2)
  {
    if (this.m_OnReadFromScriptDelegate == null)
      return;
    this.m_OnReadFromScriptDelegate(obj0, obj1, obj2);
  }

  public virtual void OnWriteToScript([In] _Document obj0, [In] NameValueMap obj1, [In] ref string obj2)
  {
    if (this.m_OnWriteToScriptDelegate == null)
      return;
    this.m_OnWriteToScriptDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnTerminate()
  {
    if (this.m_OnTerminateDelegate == null)
      return;
    this.m_OnTerminateDelegate();
  }

  internal ChangeProcessorSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnExecuteDelegate = (ChangeProcessorSink_OnExecuteEventHandler) null;
    this.m_OnReadFromScriptDelegate = (ChangeProcessorSink_OnReadFromScriptEventHandler) null;
    this.m_OnWriteToScriptDelegate = (ChangeProcessorSink_OnWriteToScriptEventHandler) null;
    this.m_OnTerminateDelegate = (ChangeProcessorSink_OnTerminateEventHandler) null;
  }
}
