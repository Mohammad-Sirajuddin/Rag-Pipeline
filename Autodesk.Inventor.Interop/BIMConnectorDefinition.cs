// Decompiled with JetBrains decompiler
// Type: Inventor.BIMConnectorDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>BIMConnectorDefinition object.</summary>
[Guid("E41CA526-545A-4782-A383-C44FC7523552")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface BIMConnectorDefinition
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent BIMConnector that this definition is associated with.&amp;nbsp;If the definition was created using one of the Create methods this property will return Nothing since the definition isn’t associated with a connector yet.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  BIMConnector Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that specifies the shape of the connector.&amp;nbsp;To change the shape, use the SetShape method.</summary>
  [DispId(50439169)]
  BIMConnectorShapeEnum ConnectorShape { [DispId(50439169), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that indicates the direction of the connection.&amp;nbsp;This property will return Nothing in the case where a valid set of referenced geometries have not yet been defined.</summary>
  [DispId(50439170)]
  UnitVector Direction { [DispId(50439170), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that gets the geometry that defines the shape of the connection.&amp;nbsp;The returned collection is independent of the connector and any changes made to the contents of the collection will not affect the connector.&amp;nbsp;To change the geometry or the shape of the connector use the SetShape method.</summary>
  [DispId(50439171)]
  ObjectCollection Geometry { [DispId(50439171), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that will reverse the direction of the connection.</summary>
  /// <returns />
  [DispId(50439172)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ReverseDirection();

  /// <summary>Method that used to set the shape of the connector.</summary>
  /// <param name="Geometry">
  ///     <summary>Input ObjectCollection that specifies the set of geometry used to define the connector position and shape.</summary>
  /// </param>
  /// <param name="ConnectorShape">
  ///                 <summary>Input value that indicates the desired shape of the connector and how the geometry is to be evaluated. Valid values for the various types of connectors is shown below.
  /// Cable tray connectors: kRectangularShapeConnector or kUndefinedShapeConnector
  /// Conduit connectors: kCircularShapeConnector or kUndefinedShapeConnector
  /// Duct connectors: kRectangularShapeConnector, kCircularShapeConnector, kOvalShapeConnector or kUndefinedShapeConnector
  /// Electrical connectors: kUndefinedShapeConnector
  /// Pipe connectors: kCircularShapeConnector or kUndefinedShapeConnector
  /// The input geometry for the various shapes can be the following:
  /// Circular shape
  /// Single circular face.
  /// Circular edge (it can be an arc)
  /// Rectangular shape
  /// Rectangular planar face.
  /// Four edges that define a rectangle as illustrated below.
  /// 
  /// Slot shape
  /// Planar face that has a slot shape.
  /// Four edges that define a slot or oval shape, as illustrated below </summary>
  ///             </param>
  /// <returns />
  [DispId(50439173)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetShape([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Geometry, [In] BIMConnectorShapeEnum ConnectorShape = BIMConnectorShapeEnum.kUndefinedShapeConnector);

  /// <summary>Read-only property that returns the origin of the connector.</summary>
  [DispId(50439174)]
  Point Origin { [DispId(50439174), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
