// Decompiled with JetBrains decompiler
// Type: Inventor.AssemblyEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class AssemblyEventsSink_SinkHelper : AssemblyEventsSink
{
  public AssemblyEventsSink_OnAssemblyChangedEventHandler m_OnAssemblyChangedDelegate;
  public AssemblyEventsSink_OnAssemblySolveEventHandler m_OnAssemblySolveDelegate;
  public AssemblyEventsSink_OnAssemblyChangeEventHandler m_OnAssemblyChangeDelegate;
  public AssemblyEventsSink_OnNewOccurrenceEventHandler m_OnNewOccurrenceDelegate;
  public AssemblyEventsSink_OnOccurrenceChangeEventHandler m_OnOccurrenceChangeDelegate;
  public AssemblyEventsSink_OnNewConstraintEventHandler m_OnNewConstraintDelegate;
  public AssemblyEventsSink_OnNewRelationshipEventHandler m_OnNewRelationshipDelegate;
  public AssemblyEventsSink_OnDeleteEventHandler m_OnDeleteDelegate;
  public AssemblyEventsSink_OnLoadStateChangeEventHandler m_OnLoadStateChangeDelegate;
  public int m_dwCookie;

  public virtual void OnAssemblyChanged(
    [In] NameValueMap obj0,
    [In] EventTimingEnum obj1,
    [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnAssemblyChangedDelegate == null)
      return;
    this.m_OnAssemblyChangedDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnAssemblySolve(
    [In] _AssemblySolver obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2)
  {
    if (this.m_OnAssemblySolveDelegate == null)
      return;
    this.m_OnAssemblySolveDelegate(obj0, obj1, obj2);
  }

  public virtual void OnAssemblyChange(
    [In] _AssemblyDocument obj0,
    [In] NameValueMap obj1,
    [In] EventTimingEnum obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnAssemblyChangeDelegate == null)
      return;
    this.m_OnAssemblyChangeDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnNewOccurrence(
    [In] _AssemblyDocument obj0,
    [In] ComponentOccurrence obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnNewOccurrenceDelegate == null)
      return;
    this.m_OnNewOccurrenceDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnOccurrenceChange(
    [In] _AssemblyDocument obj0,
    [In] ComponentOccurrence obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnOccurrenceChangeDelegate == null)
      return;
    this.m_OnOccurrenceChangeDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnNewConstraint(
    [In] _AssemblyDocument obj0,
    [In] object obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnNewConstraintDelegate == null)
      return;
    this.m_OnNewConstraintDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnNewRelationship(
    [In] _AssemblyDocument obj0,
    [In] object obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnNewRelationshipDelegate == null)
      return;
    this.m_OnNewRelationshipDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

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

  public virtual void OnLoadStateChange(
    [In] _AssemblyDocument obj0,
    [In] DocumentLoadStateEnum obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnLoadStateChangeDelegate == null)
      return;
    this.m_OnLoadStateChangeDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  internal AssemblyEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnAssemblyChangedDelegate = (AssemblyEventsSink_OnAssemblyChangedEventHandler) null;
    this.m_OnAssemblySolveDelegate = (AssemblyEventsSink_OnAssemblySolveEventHandler) null;
    this.m_OnAssemblyChangeDelegate = (AssemblyEventsSink_OnAssemblyChangeEventHandler) null;
    this.m_OnNewOccurrenceDelegate = (AssemblyEventsSink_OnNewOccurrenceEventHandler) null;
    this.m_OnOccurrenceChangeDelegate = (AssemblyEventsSink_OnOccurrenceChangeEventHandler) null;
    this.m_OnNewConstraintDelegate = (AssemblyEventsSink_OnNewConstraintEventHandler) null;
    this.m_OnNewRelationshipDelegate = (AssemblyEventsSink_OnNewRelationshipEventHandler) null;
    this.m_OnDeleteDelegate = (AssemblyEventsSink_OnDeleteEventHandler) null;
    this.m_OnLoadStateChangeDelegate = (AssemblyEventsSink_OnLoadStateChangeEventHandler) null;
  }
}
