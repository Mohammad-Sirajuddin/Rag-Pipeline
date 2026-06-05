// Decompiled with JetBrains decompiler
// Type: Inventor.IRxTransactionEvents_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class IRxTransactionEvents_SinkHelper : IRxTransactionEvents
{
  public IRxTransactionEvents_OnCommitEventHandler m_OnCommitDelegate;
  public IRxTransactionEvents_OnUndoEventHandler m_OnUndoDelegate;
  public IRxTransactionEvents_OnRedoEventHandler m_OnRedoDelegate;
  public IRxTransactionEvents_OnAbortEventHandler m_OnAbortDelegate;
  public IRxTransactionEvents_OnDeleteEventHandler m_OnDeleteDelegate;
  public int m_dwCookie;

  public virtual void OnCommit([In] Transaction obj0, [In] EventTimingEnum obj1, [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnCommitDelegate == null)
      return;
    this.m_OnCommitDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnUndo([In] Transaction obj0, [In] EventTimingEnum obj1, [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnUndoDelegate == null)
      return;
    this.m_OnUndoDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnRedo([In] Transaction obj0, [In] EventTimingEnum obj1, [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnRedoDelegate == null)
      return;
    this.m_OnRedoDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnAbort([In] Transaction obj0, [In] EventTimingEnum obj1)
  {
    if (this.m_OnAbortDelegate == null)
      return;
    this.m_OnAbortDelegate(obj0, obj1);
  }

  public virtual void OnDelete([In] Transaction obj0, [In] EventTimingEnum obj1)
  {
    if (this.m_OnDeleteDelegate == null)
      return;
    this.m_OnDeleteDelegate(obj0, obj1);
  }

  internal IRxTransactionEvents_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnCommitDelegate = (IRxTransactionEvents_OnCommitEventHandler) null;
    this.m_OnUndoDelegate = (IRxTransactionEvents_OnUndoEventHandler) null;
    this.m_OnRedoDelegate = (IRxTransactionEvents_OnRedoEventHandler) null;
    this.m_OnAbortDelegate = (IRxTransactionEvents_OnAbortEventHandler) null;
    this.m_OnDeleteDelegate = (IRxTransactionEvents_OnDeleteEventHandler) null;
  }
}
