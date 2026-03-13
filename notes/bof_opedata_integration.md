# BoF Open Data integration notes

Required info:
- Value of notes released by BoF
- Number of notes released by BoF
- Value of notes in other currencies
    - MVP: Current rate
    - Bonus: Rate on actual date

## Endpoint analysis

### Reference rates

> Note: If there is no observer rate on start date, then the rate valid for that day is returned.

- Value is currency/currency denom, where currency denom is EUR

### Data sets

Both can be found in the dataset `BOF_BKN1_PUBL`.
> For the purposes of the simple app, this will be hardcoded

### Observations

The dated data can be found under observations with name `M.FI.NC.BN.EUR.<BKN_DENOM>.ALL.<UNIT>.ST.F.XX`

where `<BKN_DENOM>`:
- `B5` - 5 EUR notes
- `B10` - 10 EUR notes
- `B20` - 20 EUR notes
- `B50` - 50 EUR notes
- `B100` - 100 EUR notes
- `B200` - 200 EUR notes
- `B500` - 500 EUR notes

and `<UNIT>`:
- `PV` - total value of notes
- `PN` - total number of notes

> Create enums for these two (smart enums?)
> String interpolation + enums will let us break down the data for our own uses

### Series

> No need for now

### Structures

> No need for now

## 
