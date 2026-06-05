// Decompiled with JetBrains decompiler
// Type: Inventor.PositionalRepresentation
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The PositionalRepresentation object represents a positional representation in the assembly.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("DD22F707-6FC9-481B-A3FD-44FDA2D695A2")]
[ComImport]
public interface PositionalRepresentation
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent RepresentationsManager object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  RepresentationsManager Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the name of the PositionalRepresentation. The name must be unique with respect to all other PositionalRepresentation objects in the document. Cannot be set if this is the master positional representation.</summary>
  [DispId(100678913)]
  string Name { [DispId(100678913), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(100678913), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that generates and returns the reference key for this entity.</summary>
  /// <param name="ReferenceKey">
  ///     <summary>Input/output array of Bytes that contains the reference key.</summary>
  /// </param>
  /// <param name="KeyContext">
  ///     <summary>Input Long that specifies the key context. The key context must be supplied when working with any B-Rep entities (and SurfaceBody, FaceShell, Face, Edge, EdgeUse and Vertex objects). A key context is created using the CreateKeyContext method of the ReferenceKeyManager object. For all other object types, the key context argument is not used and is ignored if provided.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706454)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetReferenceKey([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] ReferenceKey, [In] int KeyContext = 0);

  [DispId(100678914)]
  bool Master { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(100678914), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets whether this is the primary positional representation.</summary>
  [DispId(100678952)]
  bool Primary { [DispId(100678952), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that activates the positional representation.</summary>
  /// <returns />
  [DispId(100678915)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Activate();

  /// <summary>Method that creates a copy of the PositionalRepresentation. The new created PositionalRepresentation is returned. The method returns an error if this is the 'master' positional representation.</summary>
  /// <param name="NewName">
  ///     <summary>Optional input string that specifies the name of the positional representation to create. If not specified, Inventor assigns a name to the representation.</summary>
  /// </param>
  /// <returns />
  [DispId(100678916)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PositionalRepresentation Copy([MarshalAs(UnmanagedType.BStr), In] string NewName = "");

  /// <summary>Method that deletes the PositionalRepresentation. The method returns an error if this is the 'master' positional representation.</summary>
  /// <returns />
  [DispId(100678917)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(100678918)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsConstraintValueOverridden([MarshalAs(UnmanagedType.Interface), In] AssemblyConstraint Constraint, [MarshalAs(UnmanagedType.BStr)] out string Expression);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(100678919)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetConstraintValueOverride([MarshalAs(UnmanagedType.Interface), In] AssemblyConstraint Constraint, [MarshalAs(UnmanagedType.BStr), In] string Expression);

  [DispId(100678920)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemoveConstraintValueOverride([MarshalAs(UnmanagedType.Interface), In] AssemblyConstraint Constraint);

  [DispId(100678921)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsConstraintSuppressionOverridden([MarshalAs(UnmanagedType.Interface), In] AssemblyConstraint Constraint, out bool Suppressed);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(100678922)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetConstraintSuppressionOverride([MarshalAs(UnmanagedType.Interface), In] AssemblyConstraint Constraint, [In] bool Suppressed);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(100678923)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemoveConstraintSuppressionOverride([MarshalAs(UnmanagedType.Interface), In] AssemblyConstraint Constraint);

  /// <summary>Method that returns whether the transform of the input occurrence is overridden for the positional representation and returns the transform.</summary>
  /// <param name="Occurrence">
  ///     <summary>ComponentOccurrence object that specifies the occurrence to be queried for the override.</summary>
  /// </param>
  /// <param name="Transform">
  ///     <summary>Matrix object that returns the transform (whether it is overridden or not).</summary>
  /// </param>
  /// <returns />
  [DispId(100678924)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsTransformOverridden([MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence, [MarshalAs(UnmanagedType.Interface)] out Matrix Transform);

  /// <summary>Method that sets an override transform on the input occurrence. If not already overridden, the method has the effect of setting the 'Override' flag for the transform (offset).</summary>
  /// <param name="Occurrence">
  ///     <summary>ComponentOccurrence object that specifies the occurrence to be overridden.</summary>
  /// </param>
  /// <param name="Transform">
  ///     <summary>Matrix object that specifies the override transform.</summary>
  /// </param>
  /// <returns />
  [DispId(100678925)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetTransformOverride([MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence, [MarshalAs(UnmanagedType.Interface), In] Matrix Transform);

  /// <summary>Method that removes the transform override for the input occurrence.</summary>
  /// <param name="Occurrence">
  ///     <summary>ComponentOccurrence object that specifies the occurrence for which the override should be removed.</summary>
  /// </param>
  /// <returns />
  [DispId(100678926)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemoveTransformOverride([MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence);

  /// <summary>Method that returns whether the grounded state of the input occurrence is overridden for the positional representation and returns the state.</summary>
  /// <param name="Occurrence">
  ///     <summary>ComponentOccurrence object that specifies the occurrence to be queried for the override.</summary>
  /// </param>
  /// <param name="Grounded">
  ///     <summary>Boolean object that returns the grounding state (whether it is overridden or not).</summary>
  /// </param>
  /// <returns />
  [DispId(100678927)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsGroundingOverridden([MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence, out bool Grounded);

  /// <summary>Method that sets an override grounding state on the input occurrence. If not already overridden, the method has the effect of setting the 'Override' flag for grounding.</summary>
  /// <param name="Occurrence">
  ///     <summary>ComponentOccurrence object that specifies the occurrence to be overridden.</summary>
  /// </param>
  /// <param name="Grounded">
  ///     <summary>Boolean that specifies the override grounding state.</summary>
  /// </param>
  /// <returns />
  [DispId(100678928)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetGroundingOverride([MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence, [In] bool Grounded);

  /// <summary>Method that removes the grounding override for the input occurrence.</summary>
  /// <param name="Occurrence">
  ///     <summary>ComponentOccurrence object that specifies the occurrence for which the override should be removed.</summary>
  /// </param>
  /// <returns />
  [DispId(100678929)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemoveGroundingOverride([MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence);

  /// <summary>Method that returns whether the flexible state of the input occurrence is overridden for the positional representation and returns the state.</summary>
  /// <param name="Occurrence">
  ///     <summary>ComponentOccurrence object that specifies the occurrence to be queried for the override.</summary>
  /// </param>
  /// <param name="Flexible">
  ///     <summary>Boolean object that returns the flexible state (whether it is overridden or not).</summary>
  /// </param>
  /// <returns />
  [DispId(100678930)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsFlexibleOverridden([MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence, out bool Flexible);

  /// <summary>Method that sets an override flexible state on the input occurrence. If not already overridden, the method has the effect of setting the 'Override' flag for flexible.</summary>
  /// <param name="Occurrence">
  ///     <summary>ComponentOccurrence object that specifies the occurrence to be overridden.</summary>
  /// </param>
  /// <param name="Flexible">
  ///     <summary>Boolean that specifies the override flexible state.</summary>
  /// </param>
  /// <returns />
  [DispId(100678931)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetFlexibleOverride([MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence, [In] bool Flexible);

  /// <summary>Method that removes the flexible override for the input occurrence.</summary>
  /// <param name="Occurrence">
  ///     <summary>ComponentOccurrence object that specifies the occurrence for which the override should be removed.</summary>
  /// </param>
  /// <returns />
  [DispId(100678932)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemoveFlexibleOverride([MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence);

  /// <summary>Method that returns whether the positional representation of the input occurrence is overridden for the positional representation and returns the representation.</summary>
  /// <param name="Occurrence">
  ///     <summary>ComponentOccurrence object that specifies the occurrence to be queried for the override.</summary>
  /// </param>
  /// <param name="Representation">
  ///     <summary>Output String that returns the positional representation (whether it is overridden or not).</summary>
  /// </param>
  /// <returns />
  [DispId(100678933)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsPositionalRepresentationOverridden(
    [MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence,
    [MarshalAs(UnmanagedType.BStr)] out string Representation);

  /// <summary>Method that sets an override positional representation on the input occurrence. If not already overridden, the method has the effect of setting the 'Override' flag for positional representation.</summary>
  /// <param name="Occurrence">
  ///     <summary>ComponentOccurrence object that specifies the occurrence to be overridden.</summary>
  /// </param>
  /// <param name="Representation">
  ///     <summary>Input String that specifies the override positional representation.</summary>
  /// </param>
  /// <returns />
  [DispId(100678934)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetPositionalRepresentationOverride([MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence, [MarshalAs(UnmanagedType.BStr), In] string Representation);

  /// <summary>Method that removes the positional representation override for the input occurrence.</summary>
  /// <param name="Occurrence">
  ///     <summary>ComponentOccurrence object that specifies the occurrence for which the override should be removed.</summary>
  /// </param>
  /// <returns />
  [DispId(100678935)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemovePositionalRepresentationOverride([MarshalAs(UnmanagedType.Interface), In] ComponentOccurrence Occurrence);

  /// <summary>Method that returns whether the column offset of the input rectangular pattern is overridden for the positional representation and returns the offset value.</summary>
  /// <param name="Pattern">
  ///     <summary>Input RectangularOccurrencePattern object that specifies the pattern to be queried for the override.</summary>
  /// </param>
  /// <param name="ColumnOffset">
  ///     <summary>Output String that returns the column offset (whether it is overridden or not).</summary>
  /// </param>
  /// <returns />
  [DispId(100678936)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsPatternColumnOffsetOverridden(
    [MarshalAs(UnmanagedType.Interface), In] RectangularOccurrencePattern Pattern,
    [MarshalAs(UnmanagedType.BStr)] out string ColumnOffset);

  /// <summary>Method that sets an override column offset on the input rectangular pattern. If not already overridden, the method has the effect of setting the 'Override' flag for the column offset.</summary>
  /// <param name="Pattern">
  ///     <summary>Input RectangularOccurrencePattern object that specifies the pattern to be overridden.</summary>
  /// </param>
  /// <param name="ColumnOffset">
  ///     <summary>Input String that specifies the override column offset.</summary>
  /// </param>
  /// <returns />
  [DispId(100678937)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetPatternColumnOffsetOverride([MarshalAs(UnmanagedType.Interface), In] RectangularOccurrencePattern Pattern, [MarshalAs(UnmanagedType.BStr), In] string ColumnOffset);

  /// <summary>Method that removes the column offset override for the input pattern.</summary>
  /// <param name="Pattern">
  ///     <summary>Input RectangularOccurrencePattern object that specifies the pattern for which the override should be removed.</summary>
  /// </param>
  /// <returns />
  [DispId(100678938)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemovePatternColumnOffsetOverride([MarshalAs(UnmanagedType.Interface), In] RectangularOccurrencePattern Pattern);

  /// <summary>Method that returns whether the row offset of the input rectangular pattern is overridden for the positional representation and returns the offset value.</summary>
  /// <param name="Pattern">
  ///     <summary>Input RectangularOccurrencePattern object that specifies the pattern to be queried for the override.</summary>
  /// </param>
  /// <param name="RowOffset">
  ///     <summary>Output String that returns the row offset (whether it is overridden or not).</summary>
  /// </param>
  /// <returns />
  [DispId(100678939)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsPatternRowOffsetOverridden([MarshalAs(UnmanagedType.Interface), In] RectangularOccurrencePattern Pattern, [MarshalAs(UnmanagedType.BStr)] out string RowOffset);

  /// <summary>Method that sets an override row offset on the input rectangular pattern. If not already overridden, the method has the effect of setting the 'Override' flag for the row offset.</summary>
  /// <param name="Pattern">
  ///     <summary>Input RectangularOccurrencePattern object that specifies the pattern to be overridden.</summary>
  /// </param>
  /// <param name="RowOffset">
  ///     <summary>Input String that specifies the override row offset.</summary>
  /// </param>
  /// <returns />
  [DispId(100678940)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetPatternRowOffsetOverride([MarshalAs(UnmanagedType.Interface), In] RectangularOccurrencePattern Pattern, [MarshalAs(UnmanagedType.BStr), In] string RowOffset);

  /// <summary>Method that removes the row offset override for the input pattern.</summary>
  /// <param name="Pattern">
  ///     <summary>Input RectangularOccurrencePattern object that specifies the pattern for which the override should be removed.</summary>
  /// </param>
  /// <returns />
  [DispId(100678941)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemovePatternRowOffsetOverride([MarshalAs(UnmanagedType.Interface), In] RectangularOccurrencePattern Pattern);

  /// <summary>Method that returns whether the angle offset of the input circular pattern is overridden for the positional representation and returns the offset value.</summary>
  /// <param name="Pattern">
  ///     <summary>Input CircularOccurrencePattern object that specifies the pattern to be queried for the override.</summary>
  /// </param>
  /// <param name="AngleOffset">
  ///     <summary>Output String that returns the angle offset (whether it is overridden or not).</summary>
  /// </param>
  /// <returns />
  [DispId(100678942)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsPatternAngleOffsetOverridden([MarshalAs(UnmanagedType.Interface), In] CircularOccurrencePattern Pattern, [MarshalAs(UnmanagedType.BStr)] out string AngleOffset);

  /// <summary>Method that sets an override angle offset on the input circular pattern. If not already overridden, the method has the effect of setting the 'Override' flag for the angle offset.</summary>
  /// <param name="Pattern">
  ///     <summary>Input CircularOccurrencePattern object that specifies the pattern to be overridden.</summary>
  /// </param>
  /// <param name="AngleOffset">
  ///     <summary>Input String that specifies the override angle offset.</summary>
  /// </param>
  /// <returns />
  [DispId(100678943)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetPatternAngleOffsetOverride([MarshalAs(UnmanagedType.Interface), In] CircularOccurrencePattern Pattern, [MarshalAs(UnmanagedType.BStr), In] string AngleOffset);

  /// <summary>Method that removes the angle offset override for the input pattern.</summary>
  /// <param name="Pattern">
  ///     <summary>Input CircularOccurrencePattern object that specifies the pattern for which the override should be removed.</summary>
  /// </param>
  /// <returns />
  [DispId(100678944)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemovePatternAngleOffsetOverride([MarshalAs(UnmanagedType.Interface), In] CircularOccurrencePattern Pattern);

  /// <summary>Method that clears all the overrides applied to the assembly constraint or joint object.</summary>
  /// <param name="Relationship">
  ///     <summary>Input an assembly constraint or connection object to clear its overrides.</summary>
  /// </param>
  /// <returns />
  [DispId(100678945)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ClearRelationshipOverrides([MarshalAs(UnmanagedType.IDispatch), In] object Relationship);

  /// <summary>Function that returns whether the suppression state of the input assembly relationship is overridden for the positional representation.&amp;nbsp;It also returns the current state.</summary>
  /// <param name="Relationship">
  ///     <summary>Input an assembly constraint or connection object to be queried for the override.</summary>
  /// </param>
  /// <param name="Suppressed">
  ///     <summary>Output Boolean that returns the suppression state of the assembly constraint or connection object (whether it is overridden or not).</summary>
  /// </param>
  /// <returns />
  [DispId(100678946)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsRelationshipSuppressionOverridden([MarshalAs(UnmanagedType.IDispatch), In] object Relationship, out bool Suppressed);

  /// <summary>Method that sets an overridden suppression state for the input assembly relationship.</summary>
  /// <param name="Relationship">
  ///     <summary>Input an assembly constraint or connection object to set the override.</summary>
  /// </param>
  /// <param name="Suppressed">
  ///     <summary>Input Boolean that specifies the suppression override state of the assembly constraint or connection object.</summary>
  /// </param>
  /// <returns />
  [DispId(100678947)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetRelationshipSuppressionOverride([MarshalAs(UnmanagedType.IDispatch), In] object Relationship, [In] bool Suppressed);

  /// <summary>Method that removes the overridden suppression state of the input assembly relationship.</summary>
  /// <param name="Relationship">
  ///     <summary>Input assembly constraint or connection object for which the override should be removed.</summary>
  /// </param>
  /// <returns />
  [DispId(100678948)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemoveRelationshipSuppressionOverride([MarshalAs(UnmanagedType.IDispatch), In] object Relationship);

  /// <summary>Function that returns whether the value of the input assembly relationship is overridden for the positional representation.&amp;nbsp;It also returns the values expression.</summary>
  /// <param name="Relationship">
  ///     <summary>Input assembly constraint or connection object to be queried for the override.</summary>
  /// </param>
  /// <param name="RelationShipValueType">
  ///     <summary>Input RelationshipValueTypeEnum that specifies the value of the assembly constraint or connection object.</summary>
  /// </param>
  /// <param name="Expression">
  ///     <summary>Output string that returns the expression of the specified value of the assembly constraint or connection object (whether it is overridden or not).</summary>
  /// </param>
  /// <returns />
  [DispId(100678949)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsRelationshipValueOverridden(
    [MarshalAs(UnmanagedType.IDispatch), In] object Relationship,
    [In] RelationshipValueTypeEnum RelationShipValueType,
    [MarshalAs(UnmanagedType.BStr)] out string Expression);

  /// <summary>Method that sets an overridden value for the input assembly relationship.</summary>
  /// <param name="Relationship">
  ///     <summary>Input an assembly constraint or connection object to be queried for the override.</summary>
  /// </param>
  /// <param name="RelationShipValueType">
  ///     <summary>Input RelationshipValueTypeEnum that specifies the value of the assembly constraint or connection object.</summary>
  /// </param>
  /// <param name="Expression">
  ///     <summary>Input string that specifies the override expression of the specified value for the assembly constraint or connection object.</summary>
  /// </param>
  /// <returns />
  [DispId(100678950)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetRelationshipValueOverride(
    [MarshalAs(UnmanagedType.IDispatch), In] object Relationship,
    [In] RelationshipValueTypeEnum RelationShipValueType,
    [MarshalAs(UnmanagedType.BStr), In] string Expression);

  /// <summary>Method that removes an overridden value of the input assembly relationship.</summary>
  /// <param name="Relationship">
  ///     <summary>Input assembly constraint or connection object that had the overridden value to remove.</summary>
  /// </param>
  /// <param name="RelationShipValueType">
  ///     <summary>Input RelationshipValueTypeEnum that specifies the value of the assembly constraint or connection object.</summary>
  /// </param>
  /// <returns />
  [DispId(100678951)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemoveRelationshipValueOverride(
    [MarshalAs(UnmanagedType.IDispatch), In] object Relationship,
    [In] RelationshipValueTypeEnum RelationShipValueType);
}
