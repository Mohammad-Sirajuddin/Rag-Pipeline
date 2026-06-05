// Decompiled with JetBrains decompiler
// Type: Inventor.ComboBoxDefinitionSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class ComboBoxDefinitionSink_SinkHelper : ComboBoxDefinitionSink
{
  public ComboBoxDefinitionSink_OnSelectEventHandler m_OnSelectDelegate;
  public ComboBoxDefinitionSink_OnHelpEventHandler m_OnHelpDelegate;
  public int m_dwCookie;

  public virtual void OnSelect([In] NameValueMap obj0)
  {
    if (this.m_OnSelectDelegate == null)
      return;
    this.m_OnSelectDelegate(obj0);
  }

  public virtual void OnHelp([In] NameValueMap obj0, [In] ref HandlingCodeEnum obj1)
  {
    if (this.m_OnHelpDelegate == null)
      return;
    this.m_OnHelpDelegate(obj0, out obj1);
  }

  internal ComboBoxDefinitionSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnSelectDelegate = (ComboBoxDefinitionSink_OnSelectEventHandler) null;
    this.m_OnHelpDelegate = (ComboBoxDefinitionSink_OnHelpEventHandler) null;
  }
}
