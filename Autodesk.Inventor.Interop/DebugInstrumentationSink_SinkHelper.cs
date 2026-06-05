// Decompiled with JetBrains decompiler
// Type: Inventor.DebugInstrumentationSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class DebugInstrumentationSink_SinkHelper : DebugInstrumentationSink
{
  public DebugInstrumentationSink_ObjectCreatedEventHandler m_ObjectCreatedDelegate;
  public DebugInstrumentationSink_ObjectDestroyedEventHandler m_ObjectDestroyedDelegate;
  public DebugInstrumentationSink_ObjectAddRefdEventHandler m_ObjectAddRefdDelegate;
  public DebugInstrumentationSink_ObjectReleasedEventHandler m_ObjectReleasedDelegate;
  public DebugInstrumentationSink_ObjectQueryInterfacedEventHandler m_ObjectQueryInterfacedDelegate;
  public DebugInstrumentationSink_OnMemberInvokeEventHandler m_OnMemberInvokeDelegate;
  public int m_dwCookie;

  public virtual void ObjectCreated([In] int obj0)
  {
    if (this.m_ObjectCreatedDelegate == null)
      return;
    this.m_ObjectCreatedDelegate(obj0);
  }

  public virtual void ObjectDestroyed([In] int obj0)
  {
    if (this.m_ObjectDestroyedDelegate == null)
      return;
    this.m_ObjectDestroyedDelegate(obj0);
  }

  public virtual void ObjectAddRefd([In] int obj0, [In] int obj1)
  {
    if (this.m_ObjectAddRefdDelegate == null)
      return;
    this.m_ObjectAddRefdDelegate(obj0, obj1);
  }

  public virtual void ObjectReleased([In] int obj0, [In] int obj1)
  {
    if (this.m_ObjectReleasedDelegate == null)
      return;
    this.m_ObjectReleasedDelegate(obj0, obj1);
  }

  public virtual void ObjectQueryInterfaced([In] int obj0, [In] string obj1, [In] bool obj2)
  {
    if (this.m_ObjectQueryInterfacedDelegate == null)
      return;
    this.m_ObjectQueryInterfacedDelegate(obj0, obj1, obj2);
  }

  public virtual void OnMemberInvoke([In] int obj0, [In] string obj1, [In] EventTimingEnum obj2, [In] int obj3)
  {
    if (this.m_OnMemberInvokeDelegate == null)
      return;
    this.m_OnMemberInvokeDelegate(obj0, obj1, obj2, obj3);
  }

  internal DebugInstrumentationSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_ObjectCreatedDelegate = (DebugInstrumentationSink_ObjectCreatedEventHandler) null;
    this.m_ObjectDestroyedDelegate = (DebugInstrumentationSink_ObjectDestroyedEventHandler) null;
    this.m_ObjectAddRefdDelegate = (DebugInstrumentationSink_ObjectAddRefdEventHandler) null;
    this.m_ObjectReleasedDelegate = (DebugInstrumentationSink_ObjectReleasedEventHandler) null;
    this.m_ObjectQueryInterfacedDelegate = (DebugInstrumentationSink_ObjectQueryInterfacedEventHandler) null;
    this.m_OnMemberInvokeDelegate = (DebugInstrumentationSink_OnMemberInvokeEventHandler) null;
  }
}
