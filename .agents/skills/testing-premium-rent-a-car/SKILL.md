---
name: testing-premium-rent-a-car
description: Test the Premium Rent a Car ASP.NET Core MVC app end-to-end. Use when verifying CRUD operations, validation, error handling, or UI changes.
---

# Testing Premium Rent a Car

## Prerequisites

- .NET 8 SDK installed (if not available, install via `dotnet-install.sh --channel 8.0`)
- Ensure `$HOME/.dotnet` is in PATH: `export PATH="$HOME/.dotnet:$PATH"`

## Devin Secrets Needed

None — this app has no authentication.

## Setup

```bash
export PATH="$HOME/.dotnet:$PATH"
cd /home/ubuntu/premium-rent-a-car
dotnet build
dotnet run --urls="http://0.0.0.0:5052"
```

- App runs at **http://localhost:5052**
- HTTPS might also be available at https://localhost:7165 but HTTP is more reliable for testing
- If port 5052 is already in use, kill existing process: `lsof -ti:5052 | xargs kill -9`
- SQLite database (`premium_rentacar.db`) is auto-created with seed data on first run

## Key URLs

| Page | URL |
|------|-----|
| Home | http://localhost:5052/ |
| Brands list | http://localhost:5052/Brands |
| Cars list | http://localhost:5052/Cars |
| Rentals list | http://localhost:5052/Rentals |
| Brand Create | http://localhost:5052/Brands/Create |
| Car Create | http://localhost:5052/Cars/Create |
| Rental Create | http://localhost:5052/Rentals/Create |

## Seed Data

- 3 Brands: BMW (Id:1), Mercedes-AMG (Id:2), Audi (Id:3)
- 3 Cars: M4 Competition (BMW), AMG GT (Mercedes-AMG), RS6 Avant (Audi)
- All cars start as "MUSAIT" (available)

## Testing Strategies

### Validation Testing
- Car Create form has `[Required]` on Year, DailyPrice, HorsePower
- To test: fill all fields EXCEPT these three, submit → expect "zorunludur" error messages
- Key distinction: without `[Required]`, int/decimal fields default to 0 and show Range errors instead
- All error messages are in Turkish — verify messages contain Turkish text (e.g. "zorunludur", "olmalidir") not English defaults
- `[StringLength]` generates `maxlength` HTML attribute via asp-for tag helper — browser blocks typing beyond limit
- To test StringLength ErrorMessage visually, either:
  - Use devtools console: `document.getElementById('FieldId').removeAttribute('maxlength')` then type excess chars
  - Or test fields with `MinimumLength` set (e.g. TC Kimlik No with minlength=11) by typing fewer chars
  - Or verify `data-val-length` attribute in HTML: `document.getElementById('FieldId').getAttribute('data-val-length')`
- When multiple validations exist on a field (e.g. RegularExpression + StringLength on PlateNumber), the first failing rule's message shows — this is expected jQuery validation behavior
- Rental TC Kimlik No: `[RegularExpression]` fires for non-11-digit input, `[StringLength]` catches length issues — both have Turkish messages

### Error Handling Testing
- Delete a Brand that has Cars → should show toast error, not crash
- Delete a Car that has Rentals → same behavior
- The app uses `DeleteBehavior.Restrict` on FKs, so constraint violations are expected

### CRUD Happy Path
- Create → Edit → Delete a Brand (simplest entity, only has Name field)
- For Cars: requires many fields (17 total including 4 image URLs)
- For Rentals: requires an available car, valid dates, TC number

### Toast Messages
- TempData["Toast"] is used for notifications after CRUD operations
- Toast appears at top of the page after redirect
- Expected messages: "basariyla eklendi", "guncellendi", "silindi"

## Common Issues

- Port 5052 might be occupied from a previous session — kill the process first
  - `lsof` may not be available; use `ss -tlnp | grep 5052` as alternative
- The app URL might get searched on Google instead of navigating directly — use the address bar carefully
- Image URLs in Car Create form must be valid URLs (use `https://example.com/image.jpg` for testing)
- Car form has many fields — fill all required string fields before testing numeric validation
- Mercedes-AMG AMG GT image might show broken (Unsplash URL may be expired/rate-limited) — this is seed data, not a code bug
- After system restart, running processes are killed but filesystem persists — just restart `dotnet run`
- Browser console may show CORB (Cross-Origin Read Blocking) warnings from Unsplash CDN — these are not JS errors

## Recommended Test Flow

Use a single continuous flow to cover all 6 common requirements efficiently:

1. **Page load check**: Home → Brands → Cars → Rentals (verify no error pages)
2. **Brand Create**: Add "Porsche" → verify toast + list
3. **Car Create**: Add Porsche 911 Turbo S with all fields → verify toast + list
4. **Rental Create**: Rent an available car → verify toast + total price calculation
5. **Brand Edit**: "Porsche" → "Porsche AG" → verify pre-fill + toast
6. **Rental Edit**: Change customer name → verify pre-fill + toast
7. **Validation**: Empty Brand Create → verify Turkish error "Marka adi zorunludur."
8. **Delete chain**: Rental delete (verify car returns to MUSAIT) → Car delete → Brand delete
9. **Console check**: Open DevTools Console, navigate all pages, verify no red errors

This flow creates test data, modifies it, validates it, and cleans it up in one pass.
