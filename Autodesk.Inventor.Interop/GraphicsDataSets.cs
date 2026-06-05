// Decompiled with JetBrains decompiler
// Type: Inventor.GraphicsDataSets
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

/// <summary>The GrahicsDataSets object supports methods to create the various graphics-related data objects.</summary>
[Guid("400A64D5-7150-42F6-943E-F190518265CA")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface GraphicsDataSets : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property returns the parent of this object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  GraphicsDataSetsCollection Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the number of GraphicDataSet objects in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  GraphicsDataSet this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50359809)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  GraphicsDataSet get_ItemById([In] int DataSetId);

  /// <summary>Property that returns the unique identifier for the GraphicsDataSets object. The ClientId is assigned during the creation of the GraphicsDataSets object. Typically, it is a GUID in string form, but any string is valid.</summary>
  [DispId(50359810)]
  string ClientId { [DispId(50359810), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Method that creates a new GraphicsCoordinateSet object. You use methods provided by the CoordinateSet object to define the coordinates.</summary>
  /// <param name="DataSetId">
  ///     <summary>Input Long that specifies the unique identifier for the GraphicsDataSet object. This must be unique with respect to all other GraphicsDataSet objects within this GraphicsDataSets object.</summary>
  /// </param>
  /// <returns />
  [DispId(50359811)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  GraphicsCoordinateSet CreateCoordinateSet([In] int DataSetId);

  /// <summary>Method that creates a new GraphicsImageSet object. You use methods provided by the GraphicsImageSet object to define the images.</summary>
  /// <param name="DataSetId">
  ///     <summary>Specifies the unique identifier for the GraphicsImageSet object. This must be unique with respect to all other GraphicsDataSet objects within this GraphicDataSets collection object.</summary>
  /// </param>
  /// <returns />
  [DispId(50359819)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  GraphicsImageSet CreateImageSet([In] int DataSetId);

  /// <summary>Method that creates a new GraphicsNormalSet object. You use methods provided by the NormalSet object to define the normal vectors.</summary>
  /// <param name="DataSetId">
  ///     <summary>Input Long that specifies the unique identifier for the GraphicsDataSet object. This must be unique with respect to all other GraphicsDataSet objects within this GraphicsDataSets object.</summary>
  /// </param>
  /// <returns />
  [DispId(50359812)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  GraphicsNormalSet CreateNormalSet([In] int DataSetId);

  /// <summary>Method that creates a new GraphicsColorSet object. You use methods provided by the ColorSet object to define the colors.</summary>
  /// <param name="DataSetId">
  ///     <summary>Input Long that specifies the unique identifier for the GraphicsDataSet object. This must be unique with respect to all other GraphicsDataSet objects within this GraphicsDataSets object.</summary>
  /// </param>
  /// <returns />
  [DispId(50359813)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  GraphicsColorSet CreateColorSet([In] int DataSetId);

  /// <summary>Method that creates a new GraphicsIndexSet object. You use methods provided by the GraphicsIndexSet object to define the indices.</summary>
  /// <param name="DataSetId">
  ///     <summary>Input Long that specifies the unique identifier for the GraphicsDataSet object. This must be unique with respect to all other GraphicsDataSet objects within this GraphicsDataSets object.</summary>
  /// </param>
  /// <returns />
  [DispId(50359814)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  GraphicsIndexSet CreateIndexSet([In] int DataSetId);

  /// <summary>Method that deletes the GraphicsDataSets object.</summary>
  /// <returns />
  [DispId(50359815)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Property that returns whether to save the GraphicsDataSets with the document.</summary>
  [DispId(50359816)]
  bool SaveWithDocument { [DispId(50359816), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns whether the creation of this GraphicsDataSets object and all its associated data is non-transacting.</summary>
  [DispId(50359820)]
  bool NonTransacting { [DispId(50359820), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that creates a new GraphicsTextureCoordinateSet object. You use methods provided by the GraphicsTextureCoordinateSet object to define the coordinates.</summary>
  /// <param name="DataSetId">
  ///     <summary>Specifies the unique identifier for the GraphicsTextureCoordinateSet object. This must be unique with respect to all other GraphicsDataSet objects within this GraphicDataSets collection object.</summary>
  /// </param>
  /// <returns />
  [DispId(50359817)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  GraphicsTextureCoordinateSet CreateTextureCoordinateSet([In] int DataSetId);

  /// <summary>Method that creates a new GraphicsColorMapper object.</summary>
  /// <returns />
  [DispId(50359818)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  GraphicsColorMapper CreateColorMapper();
}
