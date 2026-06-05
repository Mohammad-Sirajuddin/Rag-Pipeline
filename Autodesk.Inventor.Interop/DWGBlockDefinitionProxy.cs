// Decompiled with JetBrains decompiler
// Type: Inventor.DWGBlockDefinitionProxy
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>DWGBlockDefinitionProxy Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("518CD473-78CC-4B12-A831-AE93812A2774")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface DWGBlockDefinitionProxy
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Read-only property that returns the DWGArcsEnumerator collection object.</summary>
  [DispId(84040705)]
  DWGArcsEnumerator Arcs { [DispId(84040705), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the DWGBlockReferencesEnumerator collection object.</summary>
  [DispId(84040706)]
  DWGBlockReferencesEnumerator BlockReferences { [DispId(84040706), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the DWGEllipticalArcsEnumerator collection object.</summary>
  [DispId(84040707)]
  DWGEllipticalArcsEnumerator EllipticalArcs { [DispId(84040707), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the DWGEntitiesEnumerator collection object.</summary>
  [DispId(84040708)]
  DWGEntitiesEnumerator Entities { [DispId(84040708), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns whether this DWGBlockDefinition is indicating the model space definition.</summary>
  [DispId(84040709)]
  bool IsModelSpaceDefinition { [DispId(84040709), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the DWGLinesEnumerator collection object.</summary>
  [DispId(84040710)]
  DWGLinesEnumerator Lines { [DispId(84040710), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ImportedDWGComponent Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the DWGPointsEnumerator collection object.</summary>
  [DispId(84040711)]
  DWGPointsEnumerator Points { [DispId(84040711), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the DWGPolylinesEnumerator collection object.</summary>
  [DispId(84040712)]
  DWGPolylinesEnumerator Polylines { [DispId(84040712), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the DWGPolylines2DEnumerator collection object.</summary>
  [DispId(84040713)]
  DWGPolylines2DEnumerator Polylines2D { [DispId(84040713), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the DWGPolylines3DEnumerator collection object.</summary>
  [DispId(84040714)]
  DWGPolylines3DEnumerator Polylines3D { [DispId(84040714), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the DWGSplinesEnumerator collection object.</summary>
  [DispId(84040715)]
  DWGSplinesEnumerator Splines { [DispId(84040715), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(84040716)]
  DWGACMStandardPartsEnumerator ACMStandardParts { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(84040716), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the DWGAcadSupportedProxiesEnumerator collection object.</summary>
  [DispId(84040717)]
  DWGAcadSupportedProxiesEnumerator AcadSupportedProxies { [DispId(84040717), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Get the object in the context of the definition instead of the containing assembly.</summary>
  [DispId(67114033)]
  DWGBlockDefinition NativeObject { [DispId(67114033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Get the component occurrence context through which the native object is being seen through.</summary>
  [DispId(67114035)]
  ComponentOccurrence ContainingOccurrence { [DispId(67114035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
