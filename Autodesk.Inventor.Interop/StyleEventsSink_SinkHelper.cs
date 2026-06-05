// Decompiled with JetBrains decompiler
// Type: Inventor.StyleEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class StyleEventsSink_SinkHelper : StyleEventsSink
{
  public StyleEventsSink_OnDeleteEventHandler m_OnDeleteDelegate;
  public StyleEventsSink_OnNewStyleEventHandler m_OnNewStyleDelegate;
  public StyleEventsSink_OnActivateStyleEventHandler m_OnActivateStyleDelegate;
  public StyleEventsSink_OnStyleChangeEventHandler m_OnStyleChangeDelegate;
  public StyleEventsSink_OnMigrateStyleLibraryEventHandler m_OnMigrateStyleLibraryDelegate;
  public int m_dwCookie;

  public virtual void OnDelete(
    [In] _Document obj0,
    [In] object obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnDeleteDelegate == null)
      return;
    this.m_OnDeleteDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnNewStyle(
    [In] _Document obj0,
    [In] object obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnNewStyleDelegate == null)
      return;
    this.m_OnNewStyleDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnActivateStyle(
    [In] _Document obj0,
    [In] object obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnActivateStyleDelegate == null)
      return;
    this.m_OnActivateStyleDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnStyleChange(
    [In] _Document obj0,
    [In] object obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnStyleChangeDelegate == null)
      return;
    this.m_OnStyleChangeDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnMigrateStyleLibrary(
    [In] string obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnMigrateStyleLibraryDelegate == null)
      return;
    this.m_OnMigrateStyleLibraryDelegate(obj0, obj1, obj2, out obj3);
  }

  internal StyleEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnDeleteDelegate = (StyleEventsSink_OnDeleteEventHandler) null;
    this.m_OnNewStyleDelegate = (StyleEventsSink_OnNewStyleEventHandler) null;
    this.m_OnActivateStyleDelegate = (StyleEventsSink_OnActivateStyleEventHandler) null;
    this.m_OnStyleChangeDelegate = (StyleEventsSink_OnStyleChangeEventHandler) null;
    this.m_OnMigrateStyleLibraryDelegate = (StyleEventsSink_OnMigrateStyleLibraryEventHandler) null;
  }
}
