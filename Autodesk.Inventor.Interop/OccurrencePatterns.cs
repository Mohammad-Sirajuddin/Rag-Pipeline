// Decompiled with JetBrains decompiler
// Type: Inventor.OccurrencePatterns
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

/// <summary>The OccurrencePatterns collection object provides access to the existing assembly patterns ( objects) and supports methods to create new patterns.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("1112CDE3-CD39-4004-8E74-0C019C73F380")]
[ComImport]
public interface OccurrencePatterns : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent of the object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  AssemblyComponentDefinition Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  OccurrencePattern this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that creates a new circular occurrence pattern of input component(s).</summary>
  /// <param name="ParentComponents">
  ///     <summary>Input ObjectCollection that contains the components to pattern. The valid objects that can be specified in the collection are ComponentOccurrence and OccurrencePattern objects.</summary>
  /// </param>
  /// <param name="AxisEntity">
  ///     <summary>Input proxy object that defines the axis of the pattern. This can be a proxy to a linear edge or work axis in a part or subassembly, or it can be a work axis from the top-level assembly.</summary>
  /// </param>
  /// <param name="AxisEntityNaturalDirection">
  ///     <summary>Input Boolean that specifies if the rotation direction of the pattern uses the natural direction of the axis entity. If True it uses the natural direction which defines the rotation direction using the right hand rule where the thumb is pointed in the direction of the axis. If False the direction is reversed.</summary>
  /// </param>
  /// <param name="AngleOffset">
  ///     <summary>Input Variant that defines the angle offset between pattern instances. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <param name="Count">
  ///     <summary>Input Variant that defines the number of instances. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a string is input it must result in a unitless number.</summary>
  /// </param>
  /// <returns />
  [DispId(100668673)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CircularOccurrencePattern AddCircularPattern(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection ParentComponents,
    [MarshalAs(UnmanagedType.IDispatch), In] object AxisEntity,
    [In] bool AxisEntityNaturalDirection,
    [MarshalAs(UnmanagedType.Struct), In] object AngleOffset,
    [MarshalAs(UnmanagedType.Struct), In] object Count);

  /// <summary>Method that creates a new occurrence pattern of the input component(s) using a pattern feature to define the positions of the elements within the pattern.</summary>
  /// <param name="ParentComponents">
  ///     <summary>Input ObjectCollection that contains the components to pattern. The valid objects that can be specified in the collection are ComponentOccurrence and OccurrencePattern objects.</summary>
  /// </param>
  /// <param name="FeaturePattern">
  ///     <summary>Input PatternFeatureProxy object that defines which pattern feature to use for this occurrence pattern.</summary>
  /// </param>
  /// <returns />
  [DispId(100668675)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FeatureBasedOccurrencePattern AddFeatureBasedPattern(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection ParentComponents,
    [MarshalAs(UnmanagedType.Interface), In] PartFeature FeaturePattern);

  /// <summary>Method that creates a new rectangular occurrence pattern of input component(s).</summary>
  /// <param name="ParentComponents">
  ///     <summary>Input ObjectCollection that contains the components to pattern. The valid objects that can be specified in the collection are ComponentOccurrence and OccurrencePattern objects.</summary>
  /// </param>
  /// <param name="ColumnEntity">
  ///     <summary>Input proxy object that defines the column (x) direction of the pattern. This must be a proxy to a linear edge or a work axis.</summary>
  /// </param>
  /// <param name="ColumnEntityNaturalDirection">
  ///     <summary>Input Boolean that specifies if the column direction is in the natural direction of the column entity or opposed. True if it is in the same direction as the natural direction of the column entity.</summary>
  /// </param>
  /// <param name="ColumnOffset">
  ///     <summary>Input Variant that defines the distance between the columns. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ColumnCount">
  ///     <summary>Input Variant that defines the number of columns. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a string is input it must result in a unitless number.</summary>
  /// </param>
  /// <param name="RowEntity">
  ///     <summary>Optional input Variant that defines the row (y) direction of the pattern. This must be a proxy to a linear edge or a work axis. If this argument is left out then the pattern will have a single row and all subsequent arguments will be ignored.</summary>
  /// </param>
  /// <param name="RowEntityNaturalDirection">
  ///     <summary>Optional input Boolean that specifies if the row direction is in the natural direction of the row entity or opposed. True if it is in the same direction as the natural direction of the row entity. This argument must be supplied if the RowEntity argument is provided; otherwise it is ignored.</summary>
  /// </param>
  /// <param name="RowOffset">
  ///     <summary>Optional input Variant that defines the distance between the rows. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document. This argument must be supplied if the RowEntity argument is provided; otherwise it is ignored.</summary>
  /// </param>
  /// <param name="RowCount">
  ///                 <summary>Optional input Variant that defines the number of rows. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a string is input it must result in a unitless number. This argument must be supplied if the RowEntity argument is provided; otherwise it is ignored.Sub PatternComponent()
  /// ' Set a reference to the active assembly document
  /// Dim oDoc As AssemblyDocument
  /// Set oDoc = ThisApplication.ActiveDocument
  /// ' Set a reference to the AssemblyComponentDefinition
  /// Dim oDef As AssemblyComponentDefinition
  /// Set oDef = oDoc.ComponentDefinition
  /// ' Get the x\-axis of the assembly
  /// Dim oXAxis As WorkAxis
  /// Set oXAxis = oDef.WorkAxes.Item(1)
  /// ' Get the y\-axis of the assembly
  /// Dim oYAxis As WorkAxis
  /// Set oYAxis = oDef.WorkAxes.Item(2)
  /// Dim oParentOccs As ObjectCollection
  /// Set oParentOccs = ThisApplication.TransientObjects.CreateObjectCollection
  /// oParentOccs.Add oDef.Occurrences.Item(1)
  /// ' Create a rectangular pattern of components\:
  /// ' 4 columns in the x\-direction with an offset of 5 in
  /// ' 3 rows in the y\-direction with an offset of 4 in
  /// Dim oRectOccPattern As RectangularOccurrencePattern
  /// Set oRectOccPattern = oDef.OccurrencePatterns.AddRectangularPattern( _
  /// oParentOccs, oXAxis, True, "5 in", 4, oYAxis, True, "4 in", 3)
  /// End Sub </summary>
  ///             </param>
  /// <returns />
  [DispId(100668674)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RectangularOccurrencePattern AddRectangularPattern(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection ParentComponents,
    [MarshalAs(UnmanagedType.IDispatch), In] object ColumnEntity,
    [In] bool ColumnEntityNaturalDirection,
    [MarshalAs(UnmanagedType.Struct), In] object ColumnOffset,
    [MarshalAs(UnmanagedType.Struct), In] object ColumnCount,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object RowEntity,
    [In] bool RowEntityNaturalDirection = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object RowOffset,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object RowCount);

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();
}
