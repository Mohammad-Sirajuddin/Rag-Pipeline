// Decompiled with JetBrains decompiler
// Type: Inventor.BOMQuantity
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>This object provides methods and properties allowing the BOM row unit quantity to be computed.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("07F8CD55-9194-4CDB-8403-6BFC4F99D1EE")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface BOMQuantity
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent ComponentDefinition object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ComponentDefinition Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that retrieves the base quantity for the component.</summary>
  /// <param name="QuantityType">
  ///     <summary>Output BOMQuantityTypeEnum indicating the quantity type. If kParameterBOMQuantity is returned, the Quantity argument returns the corresponding parameter object.</summary>
  /// </param>
  /// <param name="Quantity">
  ///     <summary>Output Variant returning the quantity. This argument returns a Parameter object if the QuantityType returned is kParameterBOMQuantity.</summary>
  /// </param>
  /// <returns />
  [DispId(67131137)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetBaseQuantity(out BOMQuantityTypeEnum QuantityType, [MarshalAs(UnmanagedType.Struct), Optional] out object Quantity);

  /// <summary>Method that sets the base quantity for the component.</summary>
  /// <param name="QuantityType">
  ///     <summary>Input BOMQuantityTypeEnum indicating the quantity type. If kParameterBOMQuantity is set, a Parameter needs to be specified as the second argument.</summary>
  /// </param>
  /// <param name="Quantity">
  ///     <summary>Input Variant specifying the quantity. If QuantityType is kParameterBOMQuantity, this argument expects a Parameter input, else this argument can be left unspecified. Only such parameters whose units resolve to being a linear length, a volume, or a mass are valid.</summary>
  /// </param>
  /// <returns />
  [DispId(67131138)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetBaseQuantity([In] BOMQuantityTypeEnum QuantityType, [MarshalAs(UnmanagedType.Struct), In, Optional] object Quantity);

  /// <summary>Gets and sets the true unit that the component is quantified in.&amp;nbsp;This property only applies if the BaseQuantity is set to a parameter.</summary>
  [DispId(67131139)]
  string BaseUnits { [DispId(67131139), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(67131139), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that returns the unit quantity derived from two other properties, the BaseQuantity and the BaseUnits.</summary>
  [DispId(67131140)]
  string UnitQuantity { [DispId(67131140), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Method that retrieves the stored base quantity for the component.</summary>
  /// <param name="QuantityType">
  ///     <summary>BOMQuantityTypeEnum indicating the stored quantity type. This can currently return either kEachBOMQuantity or kParameterBOMQuantity. If kParameterBOMQuantity is returned, the Quantity argument returns the evaluated string indicating the base quantity.</summary>
  /// </param>
  /// <returns />
  [DispId(67131141)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double GetEvaluatedBaseQuantity(out BOMQuantityTypeEnum QuantityType);
}
