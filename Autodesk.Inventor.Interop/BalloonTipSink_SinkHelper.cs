// Decompiled with JetBrains decompiler
// Type: Inventor.BalloonTipSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class BalloonTipSink_SinkHelper : BalloonTipSink
{
  public BalloonTipSink_OnClickEventHandler m_OnClickDelegate;
  public BalloonTipSink_OnDisplayEventHandler m_OnDisplayDelegate;
  public int m_dwCookie;

  public virtual void OnClick([In] NameValueMap obj0)
  {
    if (this.m_OnClickDelegate == null)
      return;
    this.m_OnClickDelegate(obj0);
  }

  public virtual void OnDisplay([In] ref bool obj0)
  {
    if (this.m_OnDisplayDelegate == null)
      return;
    this.m_OnDisplayDelegate(ref obj0);
  }

  internal BalloonTipSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnClickDelegate = (BalloonTipSink_OnClickEventHandler) null;
    this.m_OnDisplayDelegate = (BalloonTipSink_OnDisplayEventHandler) null;
  }
}
