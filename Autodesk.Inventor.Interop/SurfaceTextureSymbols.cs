// Decompiled with JetBrains decompiler
// Type: Inventor.SurfaceTextureSymbols
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.CustomMarshalers;

#nullable disable
namespace Inventor;

/// <summary>The SurfaceTextureSymbols collection object provides access to all the surface texture symbols on a sheet and provides methods to create additional ones.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("F828B7C4-4B02-4B69-8D22-8BC7BA9D6243")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface SurfaceTextureSymbols : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  SurfaceTextureSymbol this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(117483777)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SurfaceTextureSymbol Add(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection LeaderPoints,
    [In] SurfaceTextureTypeEnum SurfaceTextureType = SurfaceTextureTypeEnum.kBasicSurfaceType,
    [In] bool ForceTail = false,
    [In] bool Majority = false,
    [In] bool AllAroundSymbol = false,
    [MarshalAs(UnmanagedType.BStr), In] string MaximumRoughness = "",
    [MarshalAs(UnmanagedType.BStr), In] string MinimumRoughness = "",
    [MarshalAs(UnmanagedType.BStr), In] string ProductionMethod = "",
    [MarshalAs(UnmanagedType.BStr), In] string AdditionalProductionMethod = "",
    [MarshalAs(UnmanagedType.BStr), In] string SamplingLength = "",
    [MarshalAs(UnmanagedType.BStr), In] string AdditionalSamplingLength = "",
    [In] LayDirectionTypeEnum LayDirection = (LayDirectionTypeEnum) 0,
    [MarshalAs(UnmanagedType.BStr), In] string MachiningAllowance = "",
    [MarshalAs(UnmanagedType.BStr), In] string AdditionalRoughness = "",
    [MarshalAs(UnmanagedType.BStr), In] string SurfaceWaviness = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object SurfaceTextureStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);

  /// <summary>Method that creates a surface texture symbol.</summary>
  /// <param name="LeaderPoints">
  ///     <summary>Input ObjectCollection containing a series of Point2d objects representing the leader originating at the symbol.  The last item in the collection (even if it is the only item) can be a GeometryIntent object indicating a geometry to attach the leader to.  A GeometryIntent object can be created using the Sheet.CreateGeometryIntent method.  The ObjectCollection must contain at least one item, else the method will fail.</summary>
  /// </param>
  /// <param name="SurfaceTextureSymbolDefinition">
  ///     <summary>Input SurfaceTextureSymbolDefinition object that defines the input for the SurfaceTextureSymbol. A SurfaceTextureSymbolDefinition  object can be created using the SurfaceTextureSymbols.CreateDefinition method. It can also be obtained from an existing SurfaceTextureSymbol object.</summary>
  /// </param>
  /// <returns />
  [DispId(117483778)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SurfaceTextureSymbol AddByDefinition(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection LeaderPoints,
    [MarshalAs(UnmanagedType.Interface), In] SurfaceTextureSymbolDefinition SurfaceTextureSymbolDefinition);

  /// <summary>Method that creates a surface texture definition.</summary>
  /// <param name="SurfaceTextureStyle">
  ///     <summary>Optional input SurfaceTextureStyle object to determine which standard reference will be used to define the requirements in the SurfaceTextureSymbol. If not specified, the style defined by the active standard is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117483779)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SurfaceTextureSymbolDefinition CreateDefinition([MarshalAs(UnmanagedType.Struct), In, Optional] object SurfaceTextureStyle);
}
