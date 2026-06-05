// Decompiled with JetBrains decompiler
// Type: Inventor.UnitsTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Units Types. Each signifies a specific unit in a particular dimension or category of measurement.</summary>
[Guid("9C2460AC-2AB9-469F-8C4E-10ACF4DEAE36")]
public enum UnitsTypeEnum
{
  /// <summary>No dimension associated with this value.</summary>
  kUnitlessUnits = 11265, // 0x00002C01
  /// <summary>Current default display units for length.</summary>
  kDefaultDisplayLengthUnits = 11266, // 0x00002C02
  /// <summary>Database units for length -- ALWAYS Centimeter.</summary>
  kDatabaseLengthUnits = 11267, // 0x00002C03
  /// <summary>Centimeter Length.</summary>
  kCentimeterLengthUnits = 11268, // 0x00002C04
  /// <summary>Millimeter Length.</summary>
  kMillimeterLengthUnits = 11269, // 0x00002C05
  /// <summary>Meter Length.</summary>
  kMeterLengthUnits = 11270, // 0x00002C06
  /// <summary>Micron Length.</summary>
  kMicronLengthUnits = 11271, // 0x00002C07
  /// <summary>Inch Length.</summary>
  kInchLengthUnits = 11272, // 0x00002C08
  /// <summary>Foot Length.</summary>
  kFootLengthUnits = 11273, // 0x00002C09
  /// <summary>Yard Length.</summary>
  kYardLengthUnits = 11274, // 0x00002C0A
  /// <summary>Mile Length.</summary>
  kMileLengthUnits = 11275, // 0x00002C0B
  /// <summary>Current default display units for Angle.</summary>
  kDefaultDisplayAngleUnits = 11276, // 0x00002C0C
  /// <summary>Database units for angle -- ALWAYS Radian.</summary>
  kDatabaseAngleUnits = 11277, // 0x00002C0D
  /// <summary>Radian Angle.</summary>
  kRadianAngleUnits = 11278, // 0x00002C0E
  /// <summary>Degree Angle.</summary>
  kDegreeAngleUnits = 11279, // 0x00002C0F
  /// <summary>Grad Angle.</summary>
  kGradAngleUnits = 11280, // 0x00002C10
  /// <summary>Current default display units for Mass.</summary>
  kDefaultDisplayMassUnits = 11281, // 0x00002C11
  /// <summary>Database units for mass -- ALWAYS Kilogram.</summary>
  kDatabaseMassUnits = 11282, // 0x00002C12
  /// <summary>Kilogram Mass.</summary>
  kKilogramMassUnits = 11283, // 0x00002C13
  /// <summary>Gram Mass.</summary>
  kGramMassUnits = 11284, // 0x00002C14
  /// <summary>Slug Mass.</summary>
  kSlugMassUnits = 11285, // 0x00002C15
  /// <summary>LbMass Mass.</summary>
  kLbMassMassUnits = 11286, // 0x00002C16
  /// <summary>Ounce Mass.</summary>
  kOunceMassUnits = 11287, // 0x00002C17
  /// <summary>Current default display units for Time.</summary>
  kDefaultDisplayTimeUnits = 11288, // 0x00002C18
  /// <summary>Database units for time -- ALWAYS Second.</summary>
  kDatabaseTimeUnits = 11289, // 0x00002C19
  /// <summary>Second Time.</summary>
  kSecondTimeUnits = 11290, // 0x00002C1A
  /// <summary>Minute Time.</summary>
  kMinuteTimeUnits = 11291, // 0x00002C1B
  /// <summary>Hour Time.</summary>
  kHourTimeUnits = 11292, // 0x00002C1C
  /// <summary>Current default display units for Temperature.</summary>
  kDefaultDisplayTemperatureUnits = 11293, // 0x00002C1D
  /// <summary>Database units for temperature -- ALWAYS Kelvin.</summary>
  kDatabaseTemperatureUnits = 11294, // 0x00002C1E
  /// <summary>Kelvin Temperature.</summary>
  kKelvinTemperatureUnits = 11295, // 0x00002C1F
  /// <summary>Celsius Temperature.</summary>
  kCelsiusTemperatureUnits = 11296, // 0x00002C20
  /// <summary>Fahrenheit Temperature.</summary>
  kFahrenheitTemperatureUnits = 11297, // 0x00002C21
  /// <summary>MetersPerSecond Speed.</summary>
  kMetersPerSecondSpeedUnits = 11298, // 0x00002C22
  /// <summary>FeetPerSecond Speed.</summary>
  kFeetPerSecondSpeedUnits = 11299, // 0x00002C23
  /// <summary>MilesPerHour Speed.</summary>
  kMilesPerHourSpeedUnits = 11300, // 0x00002C24
  /// <summary>Acre Area.</summary>
  kAcreAreaUnits = 11301, // 0x00002C25
  /// <summary>Liter Volume.</summary>
  kLiterVolumeUnits = 11302, // 0x00002C26
  /// <summary>Gallon Volume.</summary>
  kGallonVolumeUnits = 11303, // 0x00002C27
  /// <summary>Quart Volume.</summary>
  kQuartVolumeUnits = 11304, // 0x00002C28
  /// <summary>Pint Volume.</summary>
  kPintVolumeUnits = 11305, // 0x00002C29
  /// <summary>Cup Volume.</summary>
  kCupVolumeUnits = 11306, // 0x00002C2A
  /// <summary>Ounce Volume.</summary>
  kOunceVolumeUnits = 11307, // 0x00002C2B
  /// <summary>Pascal Pressure.</summary>
  kPascalPressureUnits = 11308, // 0x00002C2C
  /// <summary>PSI Pressure.</summary>
  kPSIPressureUnits = 11309, // 0x00002C2D
  /// <summary>KSI Pressure.</summary>
  kKSIPressureUnits = 11310, // 0x00002C2E
  /// <summary>Newton Force.</summary>
  kNewtonForceUnits = 11311, // 0x00002C2F
  /// <summary>Dyne Force.</summary>
  kDyneForceUnits = 11312, // 0x00002C30
  /// <summary>Lb Force.</summary>
  kLbForceUnits = 11313, // 0x00002C31
  /// <summary>Ounce Force.</summary>
  kOunceForceUnits = 11314, // 0x00002C32
  /// <summary>Watt Power.</summary>
  kWattPowerUnits = 11315, // 0x00002C33
  /// <summary>HorsePower Power.</summary>
  kHorsePowerPowerUnits = 11316, // 0x00002C34
  /// <summary>Joule Work.</summary>
  kJouleWorkUnits = 11317, // 0x00002C35
  /// <summary>Erg Work.</summary>
  kErgWorkUnits = 11318, // 0x00002C36
  /// <summary>Calorie Work.</summary>
  kCalorieWorkUnits = 11319, // 0x00002C37
  /// <summary>BTU Work.</summary>
  kBTUWorkUnits = 11320, // 0x00002C38
  /// <summary>RPM AngularVelocity.</summary>
  kRPMAngularVelocityUnits = 11321, // 0x00002C39
  /// <summary>Composite.</summary>
  kCompositeUnits = 11322, // 0x00002C3A
  /// <summary>NauticalMile Length.</summary>
  kNauticalMileLengthUnits = 11323, // 0x00002C3B
  /// <summary>Mil Length.</summary>
  kMilLengthUnits = 11324, // 0x00002C3C
  /// <summary>Steradian Angle.</summary>
  kSteradianAngleUnits = 11325, // 0x00002C3D
  /// <summary>CircularMil Area.</summary>
  kCircularMilAreaUnits = 11326, // 0x00002C3E
  /// <summary>Amp electrical Current.</summary>
  kAmpElectricalCurrentUnits = 11327, // 0x00002C3F
  /// <summary>Volt electrical Voltage.</summary>
  kVoltElectricalVoltageUnits = 11328, // 0x00002C40
  /// <summary>Ohm electrical Resistance.</summary>
  kOhmElectricalResistanceUnits = 11329, // 0x00002C41
  /// <summary>Coulomb electrical Charge.</summary>
  kCoulombElectricalChargeUnits = 11330, // 0x00002C42
  /// <summary>Farad electrical Capacitance.</summary>
  kFaradElectricalCapacitanceUnits = 11331, // 0x00002C43
  /// <summary>Siemens electrical Conductance.</summary>
  kSiemensElectricalConductanceUnits = 11332, // 0x00002C44
  /// <summary>mho electrical Conductance.</summary>
  kmhoElectricalConductanceUnits = 11333, // 0x00002C45
  /// <summary>Weber magnetic Flux.</summary>
  kWeberMagneticFluxUnits = 11334, // 0x00002C46
  /// <summary>Maxwell magnetic Flux.</summary>
  kMaxwellMagneticFluxUnits = 11335, // 0x00002C47
  /// <summary>Tesla magnetic Induction.</summary>
  kTeslaMagneticInductionUnits = 11336, // 0x00002C48
  /// <summary>Gamma magnetic Induction.</summary>
  kGammaMagneticInductionUnits = 11337, // 0x00002C49
  /// <summary>Gauss magnetic Induction.</summary>
  kGaussMagneticInductionUnits = 11338, // 0x00002C4A
  /// <summary>Henry electrical Inductance.</summary>
  kHenryElectricalInductanceUnits = 11339, // 0x00002C4B
  /// <summary>Oersted magnetic Induction.</summary>
  kOerstedMagneticInductionUnits = 11340, // 0x00002C4C
  /// <summary>Hertz Frequency.</summary>
  kHertzFrequencyUnits = 11341, // 0x00002C4D
  /// <summary>Candela luminous intensity.</summary>
  kCandelaLuminousIntensityUnits = 11342, // 0x00002C4E
  /// <summary>Lumen luminous flux.</summary>
  kLumenLuminousFluxUnits = 11343, // 0x00002C4F
  /// <summary>Lux illumination.</summary>
  kLuxIlluminationUnits = 11344, // 0x00002C50
  /// <summary>Mole Substance or gram molecular weight.</summary>
  kMoleSubstanceUnits = 11345, // 0x00002C51
  /// <summary>Text (String).</summary>
  kTextUnits = 11346, // 0x00002C52
  /// <summary>Boolean (Yes/No).</summary>
  kBooleanUnits = 11347, // 0x00002C53
  /// <summary>Brinell hardness (HB).</summary>
  kBrinellHardnessUnits = 11348, // 0x00002C54
  /// <summary>Knoop hardness (HK).</summary>
  kKnoopHardnessUnits = 11349, // 0x00002C55
  /// <summary>Rockwell hardness (HRA).</summary>
  kRockwellHRAHardnessUnits = 11350, // 0x00002C56
  /// <summary>Rockwell hardness (HRB).</summary>
  kRockwellHRBHardnessUnits = 11351, // 0x00002C57
  /// <summary>Rockwell hardness(HRC).</summary>
  kRockwellHRCHardnessUnits = 11352, // 0x00002C58
  /// <summary>Vickers hardness (HV).</summary>
  kVickersHardnessUnits = 11353, // 0x00002C59
}
