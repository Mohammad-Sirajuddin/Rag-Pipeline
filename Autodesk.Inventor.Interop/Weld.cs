// Decompiled with JetBrains decompiler
// Type: Inventor.Weld
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The Weld object represents a weld within an assembly. The Weld object is a base class of the CosmeticWeld and WeldBead objects.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("FFC0E573-23C5-4DB1-A1DC-F6B12EA2907B")]
[ComImport]
public interface Weld
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the name of the Weld.</summary>
  [DispId(100672513)]
  string Name { [DispId(100672513), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(100672513), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Method that deletes the weld. The arguments allow control over which dependent objects are also deleted.</summary>
  /// <param name="RetainConsumedSketches">
  ///     <summary>Optional input Boolean indicating if consumed sketches within the feature should be deleted. If the feature being deleted is not a sketch based feature this argument is ignored.</summary>
  /// </param>
  /// <param name="RetainDependentFeaturesAndSketches">
  ///     <summary>Optional input Boolean that specifies if dependent features should be deleted. If there are no dependent features this argument is ignored.</summary>
  /// </param>
  /// <param name="RetainDependentWorkFeatures">
  ///     <summary>Optional input Boolean that specifies if dependent work features should be deleted. If there are no dependent work features this argument is ignored.</summary>
  /// </param>
  /// <returns />
  [DispId(100672514)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete(
    [In] bool RetainConsumedSketches = false,
    [In] bool RetainDependentFeaturesAndSketches = false,
    [In] bool RetainDependentWorkFeatures = false);

  /// <summary>Property that returns the coordinate where the weld symbol attached to the weld geometry.</summary>
  [DispId(100672515)]
  Point SymbolAttachPoint { [DispId(100672515), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the coordinate where the weld symbol leader line break point is.</summary>
  [DispId(100672516)]
  Point SymbolBreakPoint { [DispId(100672516), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the weld description information as a String containing XML formatted data. For more information on XML formatting see More XML Weld Info...</summary>
  [DispId(100672517)]
  string WeldInfo { [DispId(100672517), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
