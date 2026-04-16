# Frontend Redesign Guide

This project now has two refactor anchors:

1. `wwwroot/css/tokens.css`
   Contains the visual system (colors, typography, spacing, radius, shadows).

2. `UiSettings` in `appsettings.json`
   Controls the brand label, slider images, and demo data mode.

## Quick Start

1. Set your identity in `appsettings.json`:
   - `UiSettings:BrandName`
   - `UiSettings:BrandTagline`
   - `UiSettings:SliderImages`
2. Optional demo dataset:
   - `UiSettings:UseExampleCompanies` = `true` to load local JSON data.
   - `UiSettings:ExampleCompaniesFile` (defaults to `/data/example-companies.json`).
3. Tune style in one place:
   - Edit CSS variables in `wwwroot/css/tokens.css`.

## Company Media Fallbacks

`Ui/CompanyPresentation.cs` now always shows real company text and uses static fallback SVG files when logo/map paths are missing:

- `/gfx/placeholders/company-logo.svg`
- `/gfx/placeholders/company-map.svg`

## Home Slider

`Home.razor.cs` now resolves slider images from config:

- `UiSettings:SliderImages`

If the list is missing or empty, the app uses built-in fallback images from `/gfx`.

## Recommended Refactor Sequence

1. `tokens.css`
   Lock color palette, spacing scale, type pairing.
2. Shared component CSS
   Tune:
   - `Topbar.razor.css`
   - `CompanyCard.razor.css`
   - `MainLayout.razor.css`
3. Page-specific polish
   Tune:
   - `Pages/Home.razor.css`
   - `Pages/Company.razor.css`
   - `CompanyForm.razor.css`
4. Content language
   Update page/button labels to match your tone.

## Why This Structure Helps

- Visual rebrand now means changing variables instead of rewriting many components.
- Demo mode can use local static company data without relying on the API.
- Core UI behavior remains the same, reducing regression risk during redesign.
