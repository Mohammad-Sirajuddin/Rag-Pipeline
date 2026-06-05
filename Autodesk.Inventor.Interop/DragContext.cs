// Decompiled with JetBrains decompiler
// Type: Inventor.DragContext
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The DragContext object provides methods that allow a user to move an object similar to the standard Inventor Assembly Drag.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("FA403DAE-32E0-4C17-BB7C-CD3626A9BFA9")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface DragContext
{
  /// <summary>Method called to drag a part to the given position. The Point parameter is the current position of the mouse in model space. This is the same as ModelPosition in OnDrag.</summary>
  /// <param name="ModelPosition">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50440705)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Drag([MarshalAs(UnmanagedType.Interface), In] Point ModelPosition);

  /// <summary>Method called at the beginning of the drag to initialize drag environment. This method must be called before any Drag or TryMove call.</summary>
  /// <param name="ModelPosition">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50440706)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void StartDrag([MarshalAs(UnmanagedType.Interface), In] Point ModelPosition);

  /// <summary>Method called when the drag is finished. Use this call to commit the drag changes.</summary>
  /// <returns />
  [DispId(50440707)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void EndDrag();

  /// <summary>Method that tries to&amp;nbsp;position the object at the exact location given. Returns false if object could not be placed at the exact transform given.</summary>
  /// <param name="NewPosition">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50440708)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool TryMove([MarshalAs(UnmanagedType.Interface), In] Matrix NewPosition);

  /// <summary>Method called when the user wants to cancel the drag operation.</summary>
  /// <returns />
  [DispId(50440709)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CancelDrag();
}
