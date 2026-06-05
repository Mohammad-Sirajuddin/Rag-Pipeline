// Decompiled with JetBrains decompiler
// Type: Inventor._DocPerformanceMonitorSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class _DocPerformanceMonitorSink_SinkHelper : _DocPerformanceMonitorSink
{
  public _DocPerformanceMonitorSink_OnSegmentLoadEventHandler m_OnSegmentLoadDelegate;
  public _DocPerformanceMonitorSink_OnDatabaseCloseEventHandler m_OnDatabaseCloseDelegate;
  public _DocPerformanceMonitorSink_OnIStorageOpenEventHandler m_OnIStorageOpenDelegate;
  public _DocPerformanceMonitorSink_OnIStorageCloseEventHandler m_OnIStorageCloseDelegate;
  public _DocPerformanceMonitorSink_OnViewUpdateEventHandler m_OnViewUpdateDelegate;
  public _DocPerformanceMonitorSink_OnIdleEventHandler m_OnIdleDelegate;
  public int m_dwCookie;

  public virtual void OnSegmentLoad([In] string obj0)
  {
    if (this.m_OnSegmentLoadDelegate == null)
      return;
    this.m_OnSegmentLoadDelegate(obj0);
  }

  public virtual void OnDatabaseClose()
  {
    if (this.m_OnDatabaseCloseDelegate == null)
      return;
    this.m_OnDatabaseCloseDelegate();
  }

  public virtual void OnIStorageOpen([In] int obj0)
  {
    if (this.m_OnIStorageOpenDelegate == null)
      return;
    this.m_OnIStorageOpenDelegate(obj0);
  }

  public virtual void OnIStorageClose()
  {
    if (this.m_OnIStorageCloseDelegate == null)
      return;
    this.m_OnIStorageCloseDelegate();
  }

  public virtual void OnViewUpdate([In] object obj0, [In] int obj1, [In] NameValueMap obj2)
  {
    if (this.m_OnViewUpdateDelegate == null)
      return;
    this.m_OnViewUpdateDelegate(obj0, obj1, obj2);
  }

  public virtual void OnIdle([In] NameValueMap obj0)
  {
    if (this.m_OnIdleDelegate == null)
      return;
    this.m_OnIdleDelegate(obj0);
  }

  internal _DocPerformanceMonitorSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnSegmentLoadDelegate = (_DocPerformanceMonitorSink_OnSegmentLoadEventHandler) null;
    this.m_OnDatabaseCloseDelegate = (_DocPerformanceMonitorSink_OnDatabaseCloseEventHandler) null;
    this.m_OnIStorageOpenDelegate = (_DocPerformanceMonitorSink_OnIStorageOpenEventHandler) null;
    this.m_OnIStorageCloseDelegate = (_DocPerformanceMonitorSink_OnIStorageCloseEventHandler) null;
    this.m_OnViewUpdateDelegate = (_DocPerformanceMonitorSink_OnViewUpdateEventHandler) null;
    this.m_OnIdleDelegate = (_DocPerformanceMonitorSink_OnIdleEventHandler) null;
  }
}
