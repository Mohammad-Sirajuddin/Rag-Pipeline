// Decompiled with JetBrains decompiler
// Type: Inventor.MeasureEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class MeasureEventsSink_SinkHelper : MeasureEventsSink
{
  public MeasureEventsSink_OnSelectParameterEventHandler m_OnSelectParameterDelegate;
  public MeasureEventsSink_OnMeasureEventHandler m_OnMeasureDelegate;
  public int m_dwCookie;

  public virtual void OnSelectParameter([In] Parameter obj0, [In] NameValueMap obj1)
  {
    if (this.m_OnSelectParameterDelegate == null)
      return;
    this.m_OnSelectParameterDelegate(obj0, obj1);
  }

  public virtual void OnMeasure([In] MeasureTypeEnum obj0, [In] double obj1, [In] NameValueMap obj2)
  {
    if (this.m_OnMeasureDelegate == null)
      return;
    this.m_OnMeasureDelegate(obj0, obj1, obj2);
  }

  internal MeasureEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnSelectParameterDelegate = (MeasureEventsSink_OnSelectParameterEventHandler) null;
    this.m_OnMeasureDelegate = (MeasureEventsSink_OnMeasureEventHandler) null;
  }
}
