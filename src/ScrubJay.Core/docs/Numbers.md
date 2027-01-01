# Numbers

## Conversion

- `checked` - if the resulting value is outside the normal representation, `throw`.
- `unchecked` - if the resulting value is outside the normal range, wrap it to the bounds.
- `truncate` - keep only the bits that fit in the resulting value's size.
- `saturate` - keep only the min/max value.

## Rounding
- `MidpointRounding.ToNegativeInfinity` - Floor
- `MidpointRounding.ToPositiveInfinity` - Ceiling
- `MidpointRounding.ToZero` - Truncate
- `MidpointRounding.ToEven` - Round (banker's rounding, the default)
- `MidpointRounding.AwayFromZero` - Round ('normal' rounding, e.g., 2.5 -> 3.0)