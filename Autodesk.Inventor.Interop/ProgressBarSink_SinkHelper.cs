// Decompiled with JetBrains decompiler
// Type: Inventor.ProgressBarSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class ProgressBarSink_SinkHelper : ProgressBarSink
{
  public ProgressBarSink_OnCancelEventHandler m_OnCancelDelegate;
  public int m_dwCookie;

  public virtual void OnCancel()
  {
    if (this.m_OnCancelDelegate == null)
      return;
    this.m_OnCancelDelegate();
  }

  internal ProgressBarSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnCancelDelegate = (ProgressBarSink_OnCancelEventHandler) null;
  }
}
