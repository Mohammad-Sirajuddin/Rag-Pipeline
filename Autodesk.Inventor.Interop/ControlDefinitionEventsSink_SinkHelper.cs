// Decompiled with JetBrains decompiler
// Type: Inventor.ControlDefinitionEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class ControlDefinitionEventsSink_SinkHelper : ControlDefinitionEventsSink
{
  public ControlDefinitionEventsSink_OnCommandInputsEventHandler m_OnCommandInputsDelegate;
  public int m_dwCookie;

  public virtual void OnCommandInputs(
    [In] EventTimingEnum obj0,
    [In] NameValueMap obj1,
    [In] ref NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnCommandInputsDelegate == null)
      return;
    this.m_OnCommandInputsDelegate(obj0, obj1, out obj2, out obj3);
  }

  internal ControlDefinitionEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnCommandInputsDelegate = (ControlDefinitionEventsSink_OnCommandInputsEventHandler) null;
  }
}
