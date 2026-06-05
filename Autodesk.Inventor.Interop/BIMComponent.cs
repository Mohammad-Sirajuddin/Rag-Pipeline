// Decompiled with JetBrains decompiler
// Type: Inventor.BIMComponent
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>BIMComponent object.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("47005682-42D1-4831-A4BC-63AD38B98D6E")]
[ComImport]
public interface BIMComponent
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Read-only property that returns the BIMComponentDescription object associated this document.</summary>
  [DispId(50436865)]
  BIMComponentDescription ComponentDescription { [DispId(50436865), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the collection of connectors for this document. Through the returned object you can access all existing connectors and create new connectors.</summary>
  [DispId(50436866)]
  BIMConnectors Connectors { [DispId(50436866), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the collection of connector links for this document. Through the returned object you can access all existing links between connectors and create new links between connectors.</summary>
  [DispId(50436867)]
  BIMConnectorLinks ConnectorLinks { [DispId(50436867), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that exports the BIM component as an adsk, ifc or rfa file.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String that defines the full filename to write the building component to.  The filename should have an adsk, ifc or rfa extension.</summary>
  /// </param>
  /// <returns />
  [DispId(50436868)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExportBuildingComponent([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Read-only property that returns the Inventor PartComponentDefinition or AssemblyComponentDefinition that this BIMComponent object is associated with.</summary>
  [DispId(50436869)]
  ComponentDefinition ComponentDefinition { [DispId(50436869), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50436870)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExportBuildingComponentWithOptions([MarshalAs(UnmanagedType.BStr), In] string FullFileName, [MarshalAs(UnmanagedType.Interface), In] NameValueMap pOptions);

  [DispId(50436871)]
  bool LiveUpdate { [DispId(50436871), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50436871), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
