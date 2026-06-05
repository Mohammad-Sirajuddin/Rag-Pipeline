// Decompiled with JetBrains decompiler
// Type: Inventor.InteractionGraphics
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Inventor supports the creation of preview and overlay graphics.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[DefaultMember("Type")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("691AF5CB-83DC-4AF2-B689-F70AFB0D5020")]
[ComImport]
public interface InteractionGraphics
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>The object that can be used with the preview and overlay graphics properties.</summary>
  [DispId(50387201)]
  GraphicsDataSets GraphicsDataSets { [DispId(50387201), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>The top level object for graphics that are rendered independently from the main scene.</summary>
  [DispId(50387202)]
  ClientGraphics OverlayClientGraphics { [DispId(50387202), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>The top level object for graphics that are rendered with the main scene.</summary>
  [DispId(50387203)]
  ClientGraphics PreviewClientGraphics { [DispId(50387203), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Redraw just the overlay graphics only in a specified view.</summary>
  /// <param name="TheView">
  ///     <summary>View object representing the view to redraw.</summary>
  /// </param>
  /// <returns />
  [DispId(50387204)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void UpdateOverlayGraphics([MarshalAs(UnmanagedType.Interface), In] View TheView);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50387205)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _EraseAll();
}
