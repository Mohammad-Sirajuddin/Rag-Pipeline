// Decompiled with JetBrains decompiler
// Type: Inventor.CustomDataEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class CustomDataEventsSink_SinkHelper : CustomDataEventsSink
{
  public CustomDataEventsSink_OnRequestCustomDataEventHandler m_OnRequestCustomDataDelegate;
  public CustomDataEventsSink_OnExecuteCustomActionEventHandler m_OnExecuteCustomActionDelegate;
  public int m_dwCookie;

  public virtual void OnRequestCustomData([In] NameValueMap obj0, [In] ref NameValueMap obj1)
  {
    if (this.m_OnRequestCustomDataDelegate == null)
      return;
    this.m_OnRequestCustomDataDelegate(obj0, out obj1);
  }

  public virtual void OnExecuteCustomAction([In] NameValueMap obj0, [In] NameValueMap obj1)
  {
    if (this.m_OnExecuteCustomActionDelegate == null)
      return;
    this.m_OnExecuteCustomActionDelegate(obj0, obj1);
  }

  internal CustomDataEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnRequestCustomDataDelegate = (CustomDataEventsSink_OnRequestCustomDataEventHandler) null;
    this.m_OnExecuteCustomActionDelegate = (CustomDataEventsSink_OnExecuteCustomActionEventHandler) null;
  }
}
