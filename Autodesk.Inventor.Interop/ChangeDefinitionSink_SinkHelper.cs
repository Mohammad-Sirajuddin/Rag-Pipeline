// Decompiled with JetBrains decompiler
// Type: Inventor.ChangeDefinitionSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class ChangeDefinitionSink_SinkHelper : ChangeDefinitionSink
{
  public ChangeDefinitionSink_OnReplayEventHandler m_OnReplayDelegate;
  public int m_dwCookie;

  public virtual void OnReplay([In] NameValueMap obj0, [In] ref ChangeProcessor obj1)
  {
    if (this.m_OnReplayDelegate == null)
      return;
    this.m_OnReplayDelegate(obj0, out obj1);
  }

  internal ChangeDefinitionSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnReplayDelegate = (ChangeDefinitionSink_OnReplayEventHandler) null;
  }
}
