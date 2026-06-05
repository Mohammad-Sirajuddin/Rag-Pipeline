// Decompiled with JetBrains decompiler
// Type: Inventor.ReferenceKeyEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class ReferenceKeyEventsSink_SinkHelper : ReferenceKeyEventsSink
{
  public ReferenceKeyEventsSink_OnBindKeyToObjectEventHandler m_OnBindKeyToObjectDelegate;
  public int m_dwCookie;

  public virtual void OnBindKeyToObject(
    [In] ref byte[] obj0,
    [In] object obj1,
    [In] ref object obj2,
    [In] ref SolutionNatureEnum obj3,
    [In] NameValueMap obj4,
    [In] ref HandlingCodeEnum obj5)
  {
    if (this.m_OnBindKeyToObjectDelegate == null)
      return;
    this.m_OnBindKeyToObjectDelegate(ref obj0, obj1, ref obj2, out obj3, obj4, ref obj5);
  }

  internal ReferenceKeyEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnBindKeyToObjectDelegate = (ReferenceKeyEventsSink_OnBindKeyToObjectEventHandler) null;
  }
}
