// Decompiled with JetBrains decompiler
// Type: Inventor.DWGEntityEllipticalArcSegmentProxy
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>DWGEntityEllipticalArcSegmentProxy object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("6DEC7317-ECC4-4007-9FAF-E1F7A570A2D2")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface DWGEntityEllipticalArcSegmentProxy
{
  /// <summary>Read-only property that returns the segment geometry.</summary>
  [DispId(84070913)]
  object Geometry { [DispId(84070913), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Get the object in the context of the definition instead of the containing assembly.</summary>
  [DispId(67114033)]
  DWGEntityEllipticalArcSegment NativeObject { [DispId(67114033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Get the component occurrence context through which the native object is being seen through.</summary>
  [DispId(67114035)]
  ComponentOccurrence ContainingOccurrence { [DispId(67114035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
