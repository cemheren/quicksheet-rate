# quicksheet-rate

Freelance hourly rate calculator for [QuickSheet](https://github.com/cemheren/QuickSheet) — know your minimum viable rate before you quote.

## What it does

Enter your target annual income and instantly see:
- **Minimum hourly rate** (accounting for taxes, benefits, non-billable time)
- **Effective take-home** per billable hour
- **Monthly gross/net** breakdown

Most freelancers underprice by 30–40% because they divide salary by 2,080 hours. This calculator accounts for the real costs: self-employment tax, health insurance overhead, vacation, and non-billable hours.

## Usage

```
rate: 120000
```

Output:
```
💰 Rate Calculator  │ Target: $120,000/yr
Min Rate: $141/hr   │ Take-home: $86/hr
Billable: 70% (1,400h/yr) │ Tax: 30% + 15% benefits
Mo gross: $16,429   │ Mo net: $10,000
```

### Custom parameters

```
rate: 120000, 0.80, 0.25
```

- Param 1: Target annual take-home income
- Param 2: Billable time percentage (0.80 = 80%, or just `80`)
- Param 3: Effective tax rate (0.25 = 25%, or just `25`)

## Formula

```
billable_hours = 50 weeks × 40 hrs × billable%
gross_needed   = target_income / (1 - tax%)
total_needed   = gross_needed × 1.15  (benefits overhead)
hourly_rate    = total_needed / billable_hours
```

The 1.15× benefits multiplier covers health insurance, retirement contributions, and other self-employment costs that W-2 employees get "for free."

## Install

```bash
cd ~/.quicksheet/extensions
git clone https://github.com/Deskworks/quicksheet-rate
```

Then restart QuickSheet. The `rate:` prefix will be available.

## Requirements

- .NET 9 SDK
- [QuickSheet](https://github.com/cemheren/QuickSheet)

## License

MIT
