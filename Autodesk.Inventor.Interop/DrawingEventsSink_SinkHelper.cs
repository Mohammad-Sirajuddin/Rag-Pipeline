// Decompiled with JetBrains decompiler
// Type: Inventor.DrawingEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class DrawingEventsSink_SinkHelper : DrawingEventsSink
{
  public DrawingEventsSink_OnRetrieveDimensionsEventHandler m_OnRetrieveDimensionsDelegate;
  public int m_dwCookie;

  public virtual void OnRetrieveDimensions(
    [In] ObjectsEnumerator obj0,
    [In] GeneralDimensionsEnumerator obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnRetrieveDimensionsDelegate == null)
      return;
    this.m_OnRetrieveDimensionsDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  internal DrawingEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnRetrieveDimensionsDelegate = (DrawingEventsSink_OnRetrieveDimensionsEventHandler) null;
  }
}
