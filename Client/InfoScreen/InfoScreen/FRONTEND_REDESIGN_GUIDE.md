# Frontend Redesign Guide

This project now has two refactor anchors:

1. `wwwroot/css/tokens.css`
   Contains the visual system (colors, typography, spacing, radius, shadows).

2. `UiSettings` in `appsettings.json`
   Controls the brand label and anonymized presentation.

## Quick Start

1. Set your identity in `appsettings.json`:
   - `UiSettings:BrandName`
   - `UiSettings:BrandTagline`
   - `UiSettings:SliderImages` (normal mode slides)
   - `UiSettings:AnonymizedSliderImages` (public/anonymized slides)
2. Pick public/private mode:
   - `UiSettings:AnonymizeData` = `true` to mask company details in the UI.
3. Tune style in one place:
   - Edit CSS variables in `wwwroot/css/tokens.css`.

## What Is Anonymized

When `UiSettings:AnonymizeData` is `true`, pages use `Ui/CompanyPresentation.cs` to mask:

- Company name (`Studio ###`)
- Email
- Phone
- Floor/info text
- Logo/map image (placeholder assets)

The backend data is unchanged. This is a display layer only.

## Home Slider

`Home.razor.cs` now resolves slider images from config:

- `UiSettings:SliderImages`
- `UiSettings:AnonymizedSliderImages`

If a list is missing or empty, the app uses built-in fallback images.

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
- Public demo mode and private admin mode can use the same API data safely.
- Core UI behavior remains the same, reducing regression risk during redesign.
