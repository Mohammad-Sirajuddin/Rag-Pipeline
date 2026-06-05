// Decompiled with JetBrains decompiler
// Type: Inventor.IRxUserInputEvents_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class IRxUserInputEvents_SinkHelper : IRxUserInputEvents
{
  public IRxUserInputEvents_OnStartCommandEventHandler m_OnStartCommandDelegate;
  public IRxUserInputEvents_OnStopCommandEventHandler m_OnStopCommandDelegate;
  public int m_dwCookie;

  public virtual void OnStartCommand([In] CommandIDEnum obj0)
  {
    if (this.m_OnStartCommandDelegate == null)
      return;
    this.m_OnStartCommandDelegate(obj0);
  }

  public virtual void OnStopCommand([In] CommandIDEnum obj0)
  {
    if (this.m_OnStopCommandDelegate == null)
      return;
    this.m_OnStopCommandDelegate(obj0);
  }

  internal IRxUserInputEvents_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnStartCommandDelegate = (IRxUserInputEvents_OnStartCommandEventHandler) null;
    this.m_OnStopCommandDelegate = (IRxUserInputEvents_OnStopCommandEventHandler) null;
  }
}
