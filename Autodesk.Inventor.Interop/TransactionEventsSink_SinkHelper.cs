// Decompiled with JetBrains decompiler
// Type: Inventor.TransactionEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class TransactionEventsSink_SinkHelper : TransactionEventsSink
{
  public TransactionEventsSink_OnCommitEventHandler m_OnCommitDelegate;
  public TransactionEventsSink_OnUndoEventHandler m_OnUndoDelegate;
  public TransactionEventsSink_OnRedoEventHandler m_OnRedoDelegate;
  public TransactionEventsSink_OnAbortEventHandler m_OnAbortDelegate;
  public TransactionEventsSink_OnDeleteEventHandler m_OnDeleteDelegate;
  public int m_dwCookie;

  public virtual void OnCommit(
    [In] Transaction obj0,
    [In] NameValueMap obj1,
    [In] EventTimingEnum obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnCommitDelegate == null)
      return;
    this.m_OnCommitDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnUndo(
    [In] Transaction obj0,
    [In] NameValueMap obj1,
    [In] EventTimingEnum obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnUndoDelegate == null)
      return;
    this.m_OnUndoDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnRedo(
    [In] Transaction obj0,
    [In] NameValueMap obj1,
    [In] EventTimingEnum obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnRedoDelegate == null)
      return;
    this.m_OnRedoDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnAbort([In] Transaction obj0, [In] NameValueMap obj1, [In] EventTimingEnum obj2)
  {
    if (this.m_OnAbortDelegate == null)
      return;
    this.m_OnAbortDelegate(obj0, obj1, obj2);
  }

  public virtual void OnDelete([In] Transaction obj0, [In] NameValueMap obj1, [In] EventTimingEnum obj2)
  {
    if (this.m_OnDeleteDelegate == null)
      return;
    this.m_OnDeleteDelegate(obj0, obj1, obj2);
  }

  internal TransactionEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnCommitDelegate = (TransactionEventsSink_OnCommitEventHandler) null;
    this.m_OnUndoDelegate = (TransactionEventsSink_OnUndoEventHandler) null;
    this.m_OnRedoDelegate = (TransactionEventsSink_OnRedoEventHandler) null;
    this.m_OnAbortDelegate = (TransactionEventsSink_OnAbortEventHandler) null;
    this.m_OnDeleteDelegate = (TransactionEventsSink_OnDeleteEventHandler) null;
  }
}
