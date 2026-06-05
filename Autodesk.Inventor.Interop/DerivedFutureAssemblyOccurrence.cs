// Decompiled with JetBrains decompiler
// Type: Inventor.DerivedFutureAssemblyOccurrence
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The DerivedFutureAssemblyOccurrence object defines the behavior of an occurrence within a derived future assembly. This object is derived from the ReferenceComponent object.</summary>
[Guid("8A641557-B2B8-4D91-9106-177EEC2B9F2E")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface DerivedFutureAssemblyOccurrence
{
  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the occurrences in the top-level of the assembly this DerivedFutureAssemblyOccurrence object represents.&amp;nbsp;This property is only valid in the case where the IsAssembly property is True.
  /// .</summary>
  [DispId(84065537)]
  DerivedFutureAssemblyOccurrences SubOccurrences { [DispId(84065537), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that specifies whether this DerivedFutureAssemblyOccurrence object represents a subassembly or a leaf part.&amp;nbsp;This property is True in the case where it represents a subassembly.&amp;nbsp;When it is a subassembly, the SubOccurrences property can be used to access the occurrences within this subassembly.</summary>
  [DispId(84065538)]
  bool IsAssembly { [DispId(84065538), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that defines if this occurrence is included and if it is how it is used in the derived assembly.&amp;nbsp;Valid values for this property are kDerivedIncludeAll, kDerivedExcludeAll and kDerivedIndividualDefined.
  /// &amp;nbsp;
  /// If this occurrence represents a subassembly, setting to kDerivedIncludeAll will cause all sub occurrences to add material to the solid body.&amp;nbsp;If setting to kDerivedIndividualDefined, the sub occurrence’s define their behavior.&amp;nbsp;An important distinction between “All” and “IndividualDefined” switches is that as occurrences are added to the subassembly they will automatically be included if any of the “All” switches are used.&amp;nbsp;If the “InidividualDefined” switch is used, new components added to the assembly will be set to kDerivedExludeAll.
  /// 
  /// If this occurrence represents a leaf part, then valid options are kDerivedIncludeAll or kDerivedExcludeAll.</summary>
  [DispId(84065539)]
  DerivedComponentOptionEnum InclusionOption { [DispId(84065539), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(84065539), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the name of this DerivedFutureAssemblyOccurrence within the scope of this Document.</summary>
  [DispId(84065540)]
  string Name { [DispId(84065540), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }
}
