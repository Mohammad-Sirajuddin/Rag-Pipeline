// Decompiled with JetBrains decompiler
// Type: Inventor.FileManagerEventsSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComVisible(false)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComEventInterface(typeof (FileManagerEventsSink), typeof (FileManagerEventsSink_EventProvider))]
public interface FileManagerEventsSink_Event
{
  event FileManagerEventsSink_OnFileDeleteEventHandler OnFileDelete;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnFileDelete(
    [In] FileManagerEventsSink_OnFileDeleteEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnFileDelete(
    [In] FileManagerEventsSink_OnFileDeleteEventHandler obj0);

  event FileManagerEventsSink_OnFileCopyEventHandler OnFileCopy;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnFileCopy([In] FileManagerEventsSink_OnFileCopyEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnFileCopy([In] FileManagerEventsSink_OnFileCopyEventHandler obj0);
}
