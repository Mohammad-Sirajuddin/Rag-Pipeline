// Decompiled with JetBrains decompiler
// Type: Inventor.BIMConnectors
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

/// <summary>BIMConnectors object.</summary>
[Guid("7C1BEFD9-4296-4794-B3A2-8025809570D8")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface BIMConnectors : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that creates a new BIMConnector.&amp;nbsp;The type of connector definition supplied will determine the type of connector created.&amp;nbsp;The new BIMConnector is returned.</summary>
  /// <param name="Definition">
  ///     <summary>Input definition object that defines all of the required inputs to create a new connector.</summary>
  /// </param>
  /// <param name="Name">
  ///     <summary>Defines the name of the new connector.  It must be unique with respect to all existing connectors.  If not provided, or an empty string is supplied then BIM Exchange will generate a default name.</summary>
  /// </param>
  /// <returns />
  [DispId(50437633)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BIMConnector Add([MarshalAs(UnmanagedType.Interface), In] BIMConnectorDefinition Definition, [MarshalAs(UnmanagedType.BStr), In] string Name = "");

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that creates a new cable tray connector definition.&amp;nbsp;The created definition object defines the inputs to create a cable tray connector and is used as input to the Add method of the BIMConnectors object to create a new connector.</summary>
  /// <param name="Geometry">
  ///                 <summary>Input object collection that contains the geometry that defines the shape of the connector. When the specified shape is rectangular, valid input includes a single rectangular face or four linear edges on a planar face that define a rectangle. These edges do not need to connect but two of them need to be parallel to each other and perpendicular to the other two edge. For example, the picture below illustrates four valid lines and the resulting rectangle.
  /// 
  /// When the specified shape is undefined, valid input includes the input described above for a rectangular shape but also allows a circular planar face, a circular edge (it can be an arc), a planar face that has a slot shape, or four edges that define a slot or oval shape, as illustrated below.</summary>
  ///             </param>
  /// <param name="ConnectorShape">
  ///     <summary>Input value that specifies the shape of the connector.  This setting affects how the geometry is evaluated to determine the shape of the connector.  The following inputs are valid for a cable tray connector: kRectangularShapeConnector or kUndefinedShapeConnector</summary>
  /// </param>
  /// <returns />
  [DispId(50437634)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BIMCableTrayConnectorDefinition CreateCableTrayConnectorDefinition(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection Geometry,
    [In] BIMConnectorShapeEnum ConnectorShape);

  /// <summary>Method that creates a new conduit connector definition.&amp;nbsp;The created definition object defines the inputs to create a conduit connector and is used as input to the Add method of the BIMConnectors object to create a new conduit connector.</summary>
  /// <param name="Geometry">
  ///                 <summary>Input object collection that contains the geometry that defines the shape of the connector. When the specified shape is circular, valid input includes a single circular face or a circular edge (it can be an arc).
  /// When the specified shape is undefined, valid input includes the input described above for a rectangular shape but also allows a rectangular planar face, four edges that define a rectangle as illustrated below.
  /// 
  /// a planar face that has a slot shape, or four edges that define a slot or oval shape, as illustrated below.</summary>
  ///             </param>
  /// <param name="ConnectorShape">
  ///     <summary>Input value that specifies the shape of the connector.  This setting affects how the geometry is evaluated to determine the shape of the connector.  The following inputs are valid for a conduit connector: kCircularShapeConnector or kUndefinedShapeConnector</summary>
  /// </param>
  /// <returns />
  [DispId(50437635)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BIMConduitConnectorDefinition CreateConduitConnectorDefinition(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection Geometry,
    [In] BIMConnectorShapeEnum ConnectorShape);

  /// <summary>Method that creates a new duct connector definition.&amp;nbsp;The created definition object defines the inputs to create a duct connector and is used as input to the Add method of the BIMConnectors object to create a new connector.</summary>
  /// <param name="Geometry">
  ///                 <summary>Input object collection that contains the geometry that defines the shape of the connector. When the specified shape is rectangular, valid input includes a single rectangular face or four linear edges on a planar face that define a rectangle. These edges do not need to connect but two of them need to be parallel to each other and perpendicular to the other two edge. For example, the picture below illustrates four valid lines and the resulting rectangle.
  /// 
  /// When the specified shape is oval, valid input includes a face that defines an oval or four edges that define an oval as illustrated below.
  /// 
  /// When the specified shape is circular, valid input includes a single circular face or a circular edge (it can be an arc). When the specified shape is undefined, valid input includes any of the above.</summary>
  ///             </param>
  /// <param name="ConnectorShape">
  ///     <summary>Input value that specifies the shape of the connector.  This setting affects how the geometry is evaluated to determine the shape of the connector.  The following inputs are valid for a duct connector: kRectangularShapeConnector, kCircularShapeConnector, kOvalShapeConnector or kUndefinedShapeConnector</summary>
  /// </param>
  /// <returns />
  [DispId(50437636)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BIMDuctConnectorDefinition CreateDuctConnectorDefinition(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection Geometry,
    [In] BIMConnectorShapeEnum ConnectorShape);

  /// <summary>Method that creates a new electrical connector definition.&amp;nbsp;The created definition object defines the inputs to create a electrical connector and is used as input to the Add method of the BIMConnectors object to create a new connector.</summary>
  /// <param name="Geometry">
  ///                 <summary>Input object collection that contains the geometry that defines the shape of the connector. Valid input includes:
  /// Single circular face.
  /// Circular edge (it can be an arc)
  /// Rectangular planar face.
  /// Four edges that define a rectangle as illustrated below.
  /// 
  /// Planar face that has a slot shape.
  /// Four edges that define a slot or oval shape, as illustrated below. </summary>
  ///             </param>
  /// <returns />
  [DispId(50437637)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BIMElectricalConnectorDefinition CreateElectricalConnectorDefinition([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Geometry);

  /// <summary>Method that creates a new pipe connector definition.&amp;nbsp;The created definition object defines the inputs to create a pipe connector and is used as input to the Add method of the BIMConnectors object to create a new connector.</summary>
  /// <param name="Geometry">
  ///                 <summary>Input object collection that contains the geometry that defines the shape of the connector. When the specified shape is circular, valid input includes a single circular face or a circular edge (it can be an arc).
  /// When the specified shape is undefined, valid input includes the input described above for a rectangular shape but also allows a rectangular planar face, four edges that define a rectangle as illustrated below:
  /// 
  /// a planar face that has a slot shape, or four edges that define a slot or oval shape, as illustrated below.</summary>
  ///             </param>
  /// <param name="ConnectorShape">
  ///     <summary>Input value that specifies the shape of the connector.  This setting affects how the geometry is evaluated to determine the shape of the connector.  The following inputs are valid for a pipe connector: kCircularShapeConnector or kUndefinedShapeConnector.</summary>
  /// </param>
  /// <returns />
  [DispId(50437638)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BIMPipeConnectorDefinition CreatePipeConnectorDefinition(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection Geometry,
    [In] BIMConnectorShapeEnum ConnectorShape);

  [DispId(50437639)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BIMConnector get_Item([MarshalAs(UnmanagedType.Struct), In] object Index);

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();
}
