// Decompiled with JetBrains decompiler
// Type: Inventor.PublicationEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class PublicationEventsSink_SinkHelper : PublicationEventsSink
{
  public PublicationEventsSink_OnModelingDataUpdateEventHandler m_OnModelingDataUpdateDelegate;
  public int m_dwCookie;

  public virtual void OnModelingDataUpdate(
    [In] _PresentationDocument obj0,
    [In] Publication obj1,
    [In] EventTimingEnum obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnModelingDataUpdateDelegate == null)
      return;
    this.m_OnModelingDataUpdateDelegate(obj0, obj1, obj2, out obj3);
  }

  internal PublicationEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnModelingDataUpdateDelegate = (PublicationEventsSink_OnModelingDataUpdateEventHandler) null;
  }
}
