namespace Bof.OpenData.Constants;

public static class DataSets
{
    /// <summary>
    /// The data set provides monthly information on the issuance of euro banknotes in Finland as at the last calendar day of a month.
    /// The issuance equals the total euro banknotes put into circulation by the Bank of Finland, minus all euro banknotes returned to the Bank of Finland.
    /// Outstanding amounts may also be negative if the value/number of banknotes returned is greater than the value/number issued because of banknote migration between the euro area countries.
    /// </summary>
    public const string BankNoteCirculation = "BOF_BKN1_PUBL";
}

/// <summary>
/// CL_BOF_BKN1_Units
/// </summary>
public static class Units
{
    /// <summary>
    /// Pieces
    /// </summary>
    public const string Pieces = "PN";
    /// <summary>
    /// Value in basic units
    /// </summary>
    public const string ValueInBasicUnits = "PV";
}