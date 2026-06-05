// Decompiled with JetBrains decompiler
// Type: Inventor.KeyboardEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class KeyboardEventsSink_SinkHelper : KeyboardEventsSink
{
  public KeyboardEventsSink_OnKeyDownEventHandler m_OnKeyDownDelegate;
  public KeyboardEventsSink_OnKeyUpEventHandler m_OnKeyUpDelegate;
  public KeyboardEventsSink_OnKeyPressEventHandler m_OnKeyPressDelegate;
  public int m_dwCookie;

  public virtual void OnKeyDown([In] int obj0, [In] ShiftStateEnum obj1)
  {
    if (this.m_OnKeyDownDelegate == null)
      return;
    this.m_OnKeyDownDelegate(obj0, obj1);
  }

  public virtual void OnKeyUp([In] int obj0, [In] ShiftStateEnum obj1)
  {
    if (this.m_OnKeyUpDelegate == null)
      return;
    this.m_OnKeyUpDelegate(obj0, obj1);
  }

  public virtual void OnKeyPress([In] int obj0)
  {
    if (this.m_OnKeyPressDelegate == null)
      return;
    this.m_OnKeyPressDelegate(obj0);
  }

  internal KeyboardEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnKeyDownDelegate = (KeyboardEventsSink_OnKeyDownEventHandler) null;
    this.m_OnKeyUpDelegate = (KeyboardEventsSink_OnKeyUpEventHandler) null;
    this.m_OnKeyPressDelegate = (KeyboardEventsSink_OnKeyPressEventHandler) null;
  }
}
