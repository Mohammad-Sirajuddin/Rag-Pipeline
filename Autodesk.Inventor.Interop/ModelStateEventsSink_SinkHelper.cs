// Decompiled with JetBrains decompiler
// Type: Inventor.ModelStateEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class ModelStateEventsSink_SinkHelper : ModelStateEventsSink
{
  public ModelStateEventsSink_OnDeleteModelStateEventHandler m_OnDeleteModelStateDelegate;
  public ModelStateEventsSink_OnNewModelStateEventHandler m_OnNewModelStateDelegate;
  public ModelStateEventsSink_OnActivateModelStateEventHandler m_OnActivateModelStateDelegate;
  public int m_dwCookie;

  public virtual void OnDeleteModelState(
    [In] _Document obj0,
    [In] object obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnDeleteModelStateDelegate == null)
      return;
    this.m_OnDeleteModelStateDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnNewModelState(
    [In] _Document obj0,
    [In] ModelState obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnNewModelStateDelegate == null)
      return;
    this.m_OnNewModelStateDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnActivateModelState(
    [In] _Document obj0,
    [In] ModelState obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnActivateModelStateDelegate == null)
      return;
    this.m_OnActivateModelStateDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  internal ModelStateEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnDeleteModelStateDelegate = (ModelStateEventsSink_OnDeleteModelStateEventHandler) null;
    this.m_OnNewModelStateDelegate = (ModelStateEventsSink_OnNewModelStateEventHandler) null;
    this.m_OnActivateModelStateDelegate = (ModelStateEventsSink_OnActivateModelStateEventHandler) null;
  }
}
