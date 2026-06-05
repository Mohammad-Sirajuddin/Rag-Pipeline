// Decompiled with JetBrains decompiler
// Type: Inventor.FilletIntermediateRadius
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The FilletIntermediateRadius object represents the information needed to define the radius at a point along an edge for a variable radius fillet.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("3C16D9FD-5F89-4669-B637-B356887583D1")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface FilletIntermediateRadius
{
  /// <summary>Property that returns the parameter that controls the position of the point along the edge. The value defines it's position as a percentage of the entire length. This property will return Nothing if the fillet feature has not been created yet.</summary>
  [DispId(83927554)]
  Parameter PercentLength { [DispId(83927554), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the associated with the PercentLength value. This property is only available when a FilletDefinition object is being defined to use as input for creating a fillet. When the parent FilletDefinition object is obtained from an existing Fillet, the end-of-part marker should be placed above this fillet feature to allow access this property.</summary>
  [DispId(83927555)]
  Edge Edge { [DispId(83927555), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the parameter that controls the radius of the fillet at the defined point. This property will return Nothing if the fillet feature has not been created yet.</summary>
  [DispId(83927553)]
  Parameter Radius { [DispId(83927553), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
