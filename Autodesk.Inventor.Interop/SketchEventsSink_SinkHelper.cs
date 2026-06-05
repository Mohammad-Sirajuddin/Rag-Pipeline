// Decompiled with JetBrains decompiler
// Type: Inventor.SketchEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class SketchEventsSink_SinkHelper : SketchEventsSink
{
  public SketchEventsSink_OnNewSketchEventHandler m_OnNewSketchDelegate;
  public SketchEventsSink_OnSketchChangeEventHandler m_OnSketchChangeDelegate;
  public SketchEventsSink_OnNewSketch3DEventHandler m_OnNewSketch3DDelegate;
  public SketchEventsSink_OnSketch3DChangeEventHandler m_OnSketch3DChangeDelegate;
  public SketchEventsSink_OnSketch3DSolveEventHandler m_OnSketch3DSolveDelegate;
  public SketchEventsSink_OnDeleteEventHandler m_OnDeleteDelegate;
  public int m_dwCookie;

  public virtual void OnNewSketch(
    [In] _Document obj0,
    [In] Sketch obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnNewSketchDelegate == null)
      return;
    this.m_OnNewSketchDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnSketchChange(
    [In] _Document obj0,
    [In] Sketch obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnSketchChangeDelegate == null)
      return;
    this.m_OnSketchChangeDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnNewSketch3D(
    [In] _Document obj0,
    [In] Sketch3D obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnNewSketch3DDelegate == null)
      return;
    this.m_OnNewSketch3DDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnSketch3DChange(
    [In] _Document obj0,
    [In] Sketch3D obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnSketch3DChangeDelegate == null)
      return;
    this.m_OnSketch3DChangeDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnSketch3DSolve(
    [In] _Document obj0,
    [In] object obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnSketch3DSolveDelegate == null)
      return;
    this.m_OnSketch3DSolveDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnDelete(
    [In] _Document obj0,
    [In] object obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnDeleteDelegate == null)
      return;
    this.m_OnDeleteDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  internal SketchEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnNewSketchDelegate = (SketchEventsSink_OnNewSketchEventHandler) null;
    this.m_OnSketchChangeDelegate = (SketchEventsSink_OnSketchChangeEventHandler) null;
    this.m_OnNewSketch3DDelegate = (SketchEventsSink_OnNewSketch3DEventHandler) null;
    this.m_OnSketch3DChangeDelegate = (SketchEventsSink_OnSketch3DChangeEventHandler) null;
    this.m_OnSketch3DSolveDelegate = (SketchEventsSink_OnSketch3DSolveEventHandler) null;
    this.m_OnDeleteDelegate = (SketchEventsSink_OnDeleteEventHandler) null;
  }
}
