// Decompiled with JetBrains decompiler
// Type: Inventor.ButtonDefinitionHandlerEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class ButtonDefinitionHandlerEventsSink_SinkHelper : ButtonDefinitionHandlerEventsSink
{
  public ButtonDefinitionHandlerEventsSink_OnClickEventHandler m_OnClickDelegate;
  public int m_dwCookie;

  public virtual void OnClick()
  {
    if (this.m_OnClickDelegate == null)
      return;
    this.m_OnClickDelegate();
  }

  internal ButtonDefinitionHandlerEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnClickDelegate = (ButtonDefinitionHandlerEventsSink_OnClickEventHandler) null;
  }
}
