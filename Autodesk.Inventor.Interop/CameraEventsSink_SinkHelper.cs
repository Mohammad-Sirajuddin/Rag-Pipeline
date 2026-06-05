// Decompiled with JetBrains decompiler
// Type: Inventor.CameraEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class CameraEventsSink_SinkHelper : CameraEventsSink
{
  public CameraEventsSink_OnCameraChangeEventHandler m_OnCameraChangeDelegate;
  public int m_dwCookie;

  public virtual void OnCameraChange([In] View obj0, [In] EventTimingEnum obj1, [In] NameValueMap obj2)
  {
    if (this.m_OnCameraChangeDelegate == null)
      return;
    this.m_OnCameraChangeDelegate(obj0, obj1, obj2);
  }

  internal CameraEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnCameraChangeDelegate = (CameraEventsSink_OnCameraChangeEventHandler) null;
  }
}
