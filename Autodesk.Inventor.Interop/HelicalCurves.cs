// Decompiled with JetBrains decompiler
// Type: Inventor.HelicalCurves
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

/// <summary>HelicalCurves Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("B88938D1-2BE1-42D5-BD17-B4A7498C1B60")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface HelicalCurves : IEnumerable
{
  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  HelicalCurve this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Creates a helical curve shape definition which can be used to create a helical curve.</summary>
  /// <param name="ShapeDefinitionType">
  ///     <summary>Input HelicalShapeDefinitionTypeEnum that defines the helical curve shape definition type. Valid value includes: kPitchAndRevolutionShapeType, kPitchAndHeightShapeType, kRevolutionAndHeightShapeType and kSpiralShapeType.</summary>
  /// </param>
  /// <param name="AxisStartPoint">
  ///     <summary>Input Point object that defines the axis start point of the helical curve.</summary>
  /// </param>
  /// <param name="AxisEndPoint">
  ///     <summary>Input Point object that defines the axis end point of the helical curve.</summary>
  /// </param>
  /// <param name="CurveStartPoint">
  ///     <summary>Input Point object that defines the start point of the helical curve. This maybe not the exact position of the start point of the helical curve, but defines the direction of the helical curve start point will be in, the direction is from the AxisStartPoint to CurveStartPoint. If the CurveStartPoint is not on the plane that is perpendicular to the axis and across the AxisStartPoint then it will be projected onto the plane.</summary>
  /// </param>
  /// <param name="Diameter">
  ///     <summary>Input value that defines the diameter of the helical curve. This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="Pitch">
  ///     <summary>Optional input value that defines the pitch of the helical curve. This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document. This is required if  the ShapeDefinitionType is specified as kPitchAndRevolutionShapeType, kPitchAndHeightShapeType or kSpiralShapeType.</summary>
  /// </param>
  /// <param name="Revolution">
  ///     <summary>Optional input Double value that defines the revolution of the helical curve. This is required if  the ShapeDefinitionType is specified as kPitchAndRevolutionShapeType, kRevolutionAndHeightShapeType or kSpiralShapeType.</summary>
  /// </param>
  /// <param name="Height">
  ///     <summary>Optional input value that defines the height of the helical curve. This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document. This is required if  the ShapeDefinitionType is specified as kPitchAndHeightShapeType or kRevolutionAndHeightShapeType.</summary>
  /// </param>
  /// <returns />
  [DispId(84075521)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HelicalCurveConstantShapeDefinition CreateConstantShapeDefinition(
    [In] HelicalShapeDefinitionTypeEnum ShapeDefinitionType,
    [MarshalAs(UnmanagedType.Interface), In] Point AxisStartPoint,
    [MarshalAs(UnmanagedType.Interface), In] Point AxisEndPoint,
    [MarshalAs(UnmanagedType.Interface), In] Point CurveStartPoint,
    [MarshalAs(UnmanagedType.Struct), In] object Diameter,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Pitch,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Revolution,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Height);

  /// <summary>Creates a helical curve shape definition which can be used to create a helical curve.</summary>
  /// <param name="ShapeDefinitionType">
  ///     <summary>Input HelicalShapeDefinitionTypeEnum that defines the helical curve shape definition type. Valid value includes: kPitchAndRevolutionShapeType, kPitchAndHeightShapeType, and kRevolutionAndHeightShapeType.</summary>
  /// </param>
  /// <param name="AxisStartPoint">
  ///     <summary>Input Point object that defines the axis start point of the helical curve.</summary>
  /// </param>
  /// <param name="AxisEndPoint">
  ///     <summary>Input Point object that defines the axis end point of the helical curve.</summary>
  /// </param>
  /// <param name="CurveStartPoint">
  ///     <summary>Input Point object that defines the start point of the helical curve. This maybe not the exact position of the start point of the helical curve, but defines the direction of the helical curve start point will be in, the direction is from the AxisStartPoint to CurveStartPoint. If the CurveStartPoint is not on the plane that is perpendicular to the axis and across the AxisStartPoint then it will be projected onto the plane.</summary>
  /// </param>
  /// <param name="Diameter">
  ///     <summary>Input value that defines the diameter of the helical curve. This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="Pitch">
  ///     <summary>Optional input value that defines the pitch of the helical curve. This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document. This is required if  the ShapeDefinitionType is specified as kPitchAndRevolutionShapeType, kPitchAndHeightShapeType or kSpiralShapeType.</summary>
  /// </param>
  /// <param name="Revolution">
  ///     <summary>Optional input Double value that defines the revolution of the helical curve. This is required if  the ShapeDefinitionType is specified as kPitchAndRevolutionShapeType, kRevolutionAndHeightShapeType or kSpiralShapeType.</summary>
  /// </param>
  /// <param name="Height">
  ///     <summary>Optional input value that defines the height of the helical curve. This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document. This is required if  the ShapeDefinitionType is specified as kPitchAndHeightShapeType or kRevolutionAndHeightShapeType.</summary>
  /// </param>
  /// <returns />
  [DispId(84075522)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HelicalCurveVariableShapeDefinition CreateVariableShapeDefinition(
    [In] HelicalShapeDefinitionTypeEnum ShapeDefinitionType,
    [MarshalAs(UnmanagedType.Interface), In] Point AxisStartPoint,
    [MarshalAs(UnmanagedType.Interface), In] Point AxisEndPoint,
    [MarshalAs(UnmanagedType.Interface), In] Point CurveStartPoint,
    [MarshalAs(UnmanagedType.Struct), In] object Diameter,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Pitch,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Revolution,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Height);

  /// <summary>Creates a helical curve.</summary>
  /// <param name="HelicalCurveDefinition">
  ///     <summary>Input HelicalCurveDefinition object that defines the inputs of the helical curve.</summary>
  /// </param>
  /// <returns />
  [DispId(84075523)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HelicalCurve Add([MarshalAs(UnmanagedType.Interface), In] HelicalCurveDefinition HelicalCurveDefinition);
}
