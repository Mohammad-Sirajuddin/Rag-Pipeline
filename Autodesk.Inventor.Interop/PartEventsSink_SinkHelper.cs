// Decompiled with JetBrains decompiler
// Type: Inventor.PartEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class PartEventsSink_SinkHelper : PartEventsSink
{
  public PartEventsSink_OnSurfaceBodyChangedEventHandler m_OnSurfaceBodyChangedDelegate;
  public int m_dwCookie;

  public virtual void OnSurfaceBodyChanged(
    [In] NameValueMap obj0,
    [In] EventTimingEnum obj1,
    [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnSurfaceBodyChangedDelegate == null)
      return;
    this.m_OnSurfaceBodyChangedDelegate(obj0, obj1, out obj2);
  }

  internal PartEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnSurfaceBodyChangedDelegate = (PartEventsSink_OnSurfaceBodyChangedEventHandler) null;
  }
}
