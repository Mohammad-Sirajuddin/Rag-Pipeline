// Decompiled with JetBrains decompiler
// Type: Inventor.DerivedAssemblyOccurrence
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The DerivedAssemblyOccurrence object defines the behavior of an occurrence within a derived assembly.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("4DEAC0A5-E998-4958-8344-D866385CECF2")]
[ComImport]
public interface DerivedAssemblyOccurrence
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the in the assembly document. This can be used to perform additional queries to help to determine whether to include this occurrence or not.</summary>
  [DispId(83931137 /*0x0500B001*/)]
  ComponentOccurrence ReferencedOccurrence { [DispId(83931137 /*0x0500B001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the in the top-level of the assembly this DerivedAssemblyOccurrence object represents. This property is only valid in the case where the IsAssembly property is True.</summary>
  [DispId(83931138 /*0x0500B002*/)]
  DerivedAssemblyOccurrences SubOccurrences { [DispId(83931138 /*0x0500B002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that specifies whether this DerivedAssemblyOccurrence object represents a subassembly or a leaf part. This property is True in the case where it represents a subassembly. When it is a subassembly, the SubOccurrences property can be used to access the occurrences within this subassembly.</summary>
  [DispId(83931139 /*0x0500B003*/)]
  bool IsAssembly { [DispId(83931139 /*0x0500B003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that defines if this occurrence is included and if it is how it is used in the derived assembly. Valid values for this property are kDerivedIncludeAll, kDerivedSubtractAll, kDerivedExcludeAll, kDerivedBoundingBox, kDerivedIntersect and kDerivedIndividualDefined.</summary>
  [DispId(83931140 /*0x0500B004*/)]
  DerivedComponentOptionEnum InclusionOption { [DispId(83931140 /*0x0500B004*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(83931140 /*0x0500B004*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the name of the derived occurrence.</summary>
  [DispId(83931141 /*0x0500B005*/)]
  string Name { [DispId(83931141 /*0x0500B005*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Read-only property that returns whether this occurrence failed the Boolean operation resulting in creation of separate, independent bodies. This occurs only if the IndependentSolidsOnFailedBoolean property on DerivedAssemblyDefinition is set to true.</summary>
  [DispId(83931142 /*0x0500B006*/)]
  bool FailedBooleanOperation { [DispId(83931142 /*0x0500B006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
