// Decompiled with JetBrains decompiler
// Type: Inventor.UnitsOfMeasure
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The UnitsOfMeasure object supports various functions to allow you to interact with the units associated with the document.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("D007B6F9-71BB-48FF-B14C-EE5D633CB0C3")]
[DefaultMember("Type")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface UnitsOfMeasure
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property returning the parent Document object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets/Sets the default unit of length for this Document.</summary>
  [DispId(50346241)]
  UnitsTypeEnum LengthUnits { [DispId(50346241), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50346241), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the default unit of angle for this Document.</summary>
  [DispId(50346242)]
  UnitsTypeEnum AngleUnits { [DispId(50346242), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50346242), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the default unit of mass for this Document.</summary>
  [DispId(50346243)]
  UnitsTypeEnum MassUnits { [DispId(50346243), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50346243), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the default unit of time for this Document.</summary>
  [DispId(50346244)]
  UnitsTypeEnum TimeUnits { [DispId(50346244), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50346244), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the number of places to display after the decimal point, when displaying a length value.</summary>
  [DispId(50346247)]
  int LengthDisplayPrecision { [DispId(50346247), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50346247), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the number of places to display after the decimal point, when displaying an angle value.</summary>
  [DispId(50346246)]
  int AngleDisplayPrecision { [DispId(50346246), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50346246), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50346248)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double _GetValueFromExpression([MarshalAs(UnmanagedType.BStr), In] string Expression, [MarshalAs(UnmanagedType.Struct), In] object UnitsSpecifier);

  /// <summary>Method that evaluates the input expression using the units specified and returns a value in database units.</summary>
  /// <param name="Expression">
  ///     <summary>Input String value that contains the expression to evaluate. This string is evaluated the same ways a string entered in any of the Autodesk Inventor dialogs are evaluated. For example "3 in / 2 cm" is a valid string for input.</summary>
  /// </param>
  /// <param name="UnitsSpecifier">
  ///     <summary>Input variant value that specifies the unit type the expression is to be evaluated with. You specify a unit type using a value from UnitsTypeEnum or a string that describes a unit. For example, both of the following are valid unit specifiers for inch: kInchLengthUnits and "in." String specifiers are typically used for units that are not defined in the enum list. For example, the volume measure for cubic inches is not defined in the enum list but you can specify it using the string "in in in."</summary>
  /// </param>
  /// <returns />
  [DispId(50346259)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Struct)]
  object GetValueFromExpression([MarshalAs(UnmanagedType.BStr), In] string Expression, [MarshalAs(UnmanagedType.Struct), In] object UnitsSpecifier);

  /// <summary>Method that creates a string that represents the input value evaluated using the specified units.</summary>
  /// <param name="Value">
  ///     <summary>Input Double value that contains the value in database units for the unit category specified in the second argument.</summary>
  /// </param>
  /// <param name="UnitsSpecifier">
  ///     <summary>Input variant value that specifies the unit type the string is to be returned in. You specify a unit type using a value from UnitsTypeEnum or a string that describes a unit. For example, both of the following are valid unit specifiers for inch: kInchLengthUnits and "in". string specifiers are typically used for units that are not defined in the enum list. For example, the volume measure for cubic inches is not defined in the enum list but you can specify it using the string "in in in".</summary>
  /// </param>
  /// <returns />
  [DispId(50346249)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetStringFromValue([In] double Value, [MarshalAs(UnmanagedType.Struct), In] object UnitsSpecifier);

  /// <summary>Given a string defining a unit this method returns the corresponding unit from the UnitsTypeEnum constant list. If the unit specified by the string does not exist in the constant list an error will occur. For example, inputting "mm" will return kMillimeterLengthUnits. This method is not currently supported when the UnitsOfMeasure object was obtained using Apprentice.</summary>
  /// <param name="UnitsString">
  ///     <summary>Input string specifies the unit type.</summary>
  /// </param>
  /// <returns />
  [DispId(50346250)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  UnitsTypeEnum GetTypeFromString([MarshalAs(UnmanagedType.BStr), In] string UnitsString);

  /// <summary>Given a unit type from the UnitsTypeEnum as input, this method returns the string that can be used to specify the same unit type.</summary>
  /// <param name="UnitsType">
  ///     <summary>Input constant value that specifies the unit type.</summary>
  /// </param>
  /// <returns />
  [DispId(50346251)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetStringFromType([In] UnitsTypeEnum UnitsType);

  /// <summary>Method that evaluates the two input expressions and determines if the result in units that have the same base unit type.</summary>
  /// <param name="Expression1">
  ///     <summary>The first expression to be used in the comparison.</summary>
  /// </param>
  /// <param name="UnitsSpecifier1">
  ///     <summary>Input variant value that specifies the unit type the first expression is to be evaluated with. You specify a unit type using a value from UnitsTypeEnum or a string that describes a unit. For example, both of the following are valid unit specifiers for inch\: kInchLengthUnits and "in". String specifiers are typically used for units that are not defined in the enum list. For example, the volume measure for cubic inches is not defined in the enum list but you can specify it using the string "in in in". A common use of this method will be to evaluate an expression using the current display units of the document. For example if the expression should define a length you can use kDefaultDisplayLengthUnit as the unit specifier so the expression will be evaluated as a length in the current document units. The enum values that specify to use the document default display units are kDefaultDisplayLengthUnit, kDefaultDisplayAngleUnit, kDefaultDisplayMassUnit, kDefaultDisplayTimeUnit, and kDefaultDisplayTemperatureUnit.</summary>
  /// </param>
  /// <param name="Expression2">
  ///     <summary>The second expression to be used in the comparison.</summary>
  /// </param>
  /// <param name="UnitsSpecifier2">
  ///     <summary>Input variant value that specifies the unit type the second expression is to be evaluated with. You specify a unit type using a value from UnitsTypeEnum or a string that describes a unit. For example, both of the following are valid unit specifiers for inch\: kInchLengthUnits and "in". String specifiers are typically used for units that are not defined in the enum list. For example, the volume measure for cubic inches is not defined in the enum list but you can specify it using the string "in in in". A common use of this method will be to evaluate an expression using the current display units of the document. For example if the expression should define a length you can use kDefaultDisplayLengthUnit as the unit specifier so the expression will be evaluated as a length in the current document units. The enum values that specify to use the document default display units are kDefaultDisplayLengthUnit, kDefaultDisplayAngleUnit, kDefaultDisplayMassUnit, kDefaultDisplayTimeUnit, and kDefaultDisplayTemperatureUnit.</summary>
  /// </param>
  /// <returns />
  [DispId(50346252)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool CompatibleUnits(
    [MarshalAs(UnmanagedType.BStr), In] string Expression1,
    [MarshalAs(UnmanagedType.Struct), In] object UnitsSpecifier1,
    [MarshalAs(UnmanagedType.BStr), In] string Expression2,
    [MarshalAs(UnmanagedType.Struct), In] object UnitsSpecifier2);

  /// <summary>Method that converts a value from one unit to another. The input and output unit specifiers must both define compatible units. For example, "in" (inches) and "cm" (centimeters) will work because they both define lengths. If incompatible units are specified, this method will fail. The converted value, in the units specified by the OutputUnitsSpecifier argument is returned.</summary>
  /// <param name="Value">
  ///     <summary>Input Double value that specifies the value to be converted. This value is in the units specified by the InputUnitsSpecifier argument.</summary>
  /// </param>
  /// <param name="InputUnitsSpecifier">
  ///     <summary>Input Variant value that specifies the unit type of the input value. You specify a unit type using a value from UnitsTypeEnum or a string that describes a unit. For example, both of the following are valid unit specifiers for inch: kInchLengthUnits and "in". String specifiers are typically used for units that are not defined in the enum list. For example, the volume measure for cubic inches is not defined in the enum list but you can specify it using the string "in in in".</summary>
  /// </param>
  /// <param name="OutputUnitsSpecifier">
  ///     <summary>Input Variant value that specifies the unit type of the output value. You specify a unit type using a value from UnitsTypeEnum or a string that describes a unit. For example, both of the following are valid unit specifiers for inch: kInchLengthUnits and "in". String specifiers are typically used for units that are not defined in the enum list. For example, the volume measure for cubic inches is not defined in the enum list but you can specify it using the string "in in in".</summary>
  /// </param>
  /// <returns />
  [DispId(50346253)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double ConvertUnits([In] double Value, [MarshalAs(UnmanagedType.Struct), In] object InputUnitsSpecifier, [MarshalAs(UnmanagedType.Struct), In] object OutputUnitsSpecifier);

  /// <summary>This method converts the input expression to a locale-friendly version. For instance, if you input "1.0 in" on a machine set to the German locale, the return value is "1,0 in". In this case, the decimal separator is different.</summary>
  /// <param name="Expression">
  ///     <summary>Input String value that contains the expression to evaluate. This string is evaluated the same ways a string entered in any of the Autodesk Inventor dialogs are evaluated. For example "3 in / 2 cm" is a valid string for input.</summary>
  /// </param>
  /// <param name="UnitsSpecifier">
  ///     <summary>Input variant value that specifies the unit type the string is to be returned in. You specify a unit type using a value from UnitsTypeEnum or a string that describes a unit. For example, both of the following are valid unit specifiers for inch: kInchLengthUnits and 'in'. string specifiers are typically used for units that are not defined in the enum list. For example, the volume measure for cubic inches is not defined in the enum list but you can specify it using the string 'in in in'.</summary>
  /// </param>
  /// <returns />
  [DispId(50346254)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetLocaleCorrectedExpression([MarshalAs(UnmanagedType.BStr), In] string Expression, [MarshalAs(UnmanagedType.Struct), In] object UnitsSpecifier);

  /// <summary>Obtains the driving parameters enumerator corresponding to the input string.</summary>
  /// <param name="Expression">
  ///     <summary>Input String value that contains the expression to evaluate. This string is evaluated the same ways a string entered in any of the Autodesk Inventor dialogs are evaluated. For example "3 in / 2 cm" is a valid string for input.</summary>
  /// </param>
  /// <returns />
  [DispId(50346255)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ParametersEnumerator GetDrivingParameters([MarshalAs(UnmanagedType.BStr), In] string Expression);

  /// <summary>Evaluates an input string and returns equivalent database units as a string.</summary>
  /// <param name="Expression">
  ///     <summary>Input String value that contains the expression to evaluate. This string is evaluated the same ways a string entered in any of the Autodesk Inventor dialogs are evaluated. For example "3 in / 2 cm" is a valid string for input.</summary>
  /// </param>
  /// <param name="UnitsSpecifier">
  ///     <summary>Input Variant value that specifies the unit type of the input value. You specify a unit type using a value from UnitsTypeEnum or a string that describes a unit. For example, both of the following are valid unit specifiers for inch: kInchLengthUnits and "in". String specifiers are typically used for units that are not defined in the enum list. For example, the volume measure for cubic inches is not defined in the enum list but you can specify it using the string "in in in".</summary>
  /// </param>
  /// <returns />
  [DispId(50346256)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetDatabaseUnitsFromExpression([MarshalAs(UnmanagedType.BStr), In] string Expression, [MarshalAs(UnmanagedType.Struct), In] object UnitsSpecifier);

  /// <summary>Obtains the precise string along with the units, given a value. The output units needs to be specified as well.</summary>
  /// <param name="Value">
  ///     <summary>Value from which to obtain precise string and units.</summary>
  /// </param>
  /// <param name="UnitsSpecifier">
  ///     <summary>Input variant value that specifies the unit type the string is to be returned in. You specify a unit type using a value from UnitsTypeEnum or a string that describes a unit. For example, both of the following are valid unit specifiers for inch: kInchLengthUnits and "in". string specifiers are typically used for units that are not defined in the enum list. For example, the volume measure for cubic inches is not defined in the enum list but you can specify it using the string "in in in".</summary>
  /// </param>
  /// <returns />
  [DispId(50346257)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetPreciseStringFromValue([In] double Value, [MarshalAs(UnmanagedType.Struct), In] object UnitsSpecifier);

  /// <summary>Returns whether the input expression is valid or not.</summary>
  /// <param name="Expression">
  ///     <summary>Input String value that specifies the equation. This string is evaluated the same way as strings entered in any of the Inventor dialogs are evaluated. For example '3 in + 2 cm' is a valid string for input.</summary>
  /// </param>
  /// <param name="UnitsSpecifier">
  ///     <summary>Input value that specifies the type of unit the expression should be evaluated. The units can be specified using either a string defining a valid unit or an item from the UnitsTypeEnum.  If the expression does specify a unit type, it should match the unit type specified by the UnitsSpecifier, otherwise an error will occur.</summary>
  /// </param>
  /// <returns />
  [DispId(50346258)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsExpressionValid([MarshalAs(UnmanagedType.BStr), In] string Expression, [MarshalAs(UnmanagedType.Struct), In] object UnitsSpecifier);
}
