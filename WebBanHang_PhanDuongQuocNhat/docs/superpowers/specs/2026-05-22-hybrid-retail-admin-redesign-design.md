# Hybrid Retail Admin Redesign Design

Date: 2026-05-22
Project: WebBanHang_PhanDuongQuocNhat
Scope: `Views/Shared/_Layout.cshtml`, `Views/Home/Index.cshtml`, `Views/Product/Index.cshtml`, `Views/Category/Index.cshtml`, shared styling in `wwwroot/css/site.css` and related layout CSS

## 1. Goal

Redesign the website from the current default ASP.NET Core scaffold into a hybrid experience:

- Public-facing pages feel polished and brand-led
- Management pages remain practical for daily CRUD work
- The `Products` page becomes the visual and structural centerpiece

The design should follow the visual language in `DESIGN.md`, especially:

- Warm cream page canvas
- Deep green feature surfaces
- Bright green CTA accents
- Large pill-shaped buttons
- Soft card radius and restrained shadows

Constraint from the user:

- Do not create custom illustrated SVG assets or decorative SVG mockups
- Use existing real images when available, Bootstrap-provided utilities/icons if needed, and CSS-only shapes/layout treatment where appropriate

## 2. Current State

The current UI is still close to the ASP.NET Core template:

- Default Bootstrap navbar and footer
- Default homepage welcome block
- `Products` and `Categories` rendered as basic tables
- Minimal styling in `wwwroot/css/site.css`

This means the redesign can be delivered without undoing an existing mature design system, but it also means the shared layout and CSS foundation must be rebuilt to support a consistent visual language.

## 3. Design Direction

Chosen direction: `Hybrid`

What this means:

- The site should feel visually intentional from the public side
- Internal listing pages should still favor clarity and fast actions
- `Products` should balance beauty and usability instead of acting as either a pure admin table or a pure product gallery

Chosen visual fidelity relative to `DESIGN.md`: `Bám sát`

This redesign should stay close to the provided design language rather than creating a separate identity. The result should clearly reflect the warm retail aesthetic described in `DESIGN.md`.

Scope chosen by the user: `Chỉ trang chính`

Included:

- Shared layout
- Home page
- Product index page
- Category index page

Excluded for this pass:

- Product add/update/delete/display pages
- Category add/update/delete/display pages
- Backend feature additions such as filtering, searching, analytics, or image upload changes

## 4. Information Architecture

### Shared Layout

The site shell will provide a new visual frame:

- Sticky or fixed-feel header with stronger branding presence
- Clean top navigation with direct links to `Home`, `Products`, and `Categories`
- Wider content container and more deliberate vertical spacing
- Footer redesigned as a dark brand band instead of the default thin text footer

### Home

The home page acts as a compact landing page:

- Introduces the site visually
- Explains the product/category management purpose
- Routes users toward `Products` and `Categories`

It should not try to become a full marketing microsite. It exists mainly to make the project feel complete and coherent.

### Products

The `Products` page is the primary redesign target:

- Replaces the plain table with a card-based grid
- Keeps admin actions visible and easy to use
- Uses product imagery as the main visual anchor when available

### Categories

The `Categories` page should visually align with `Products` but remain simpler:

- Less visually dominant than the product grid
- More compact and operational
- Still upgraded beyond the default table

## 5. Visual System

### Color Roles

Apply the following palette derived from `DESIGN.md`:

- Page canvas: `#f2f0eb`
- Secondary surface: `#edebe9`
- Card surface: `#ffffff`
- Deep brand green: `#1E3932`
- Heading green: `#006241`
- CTA green: `#00754A`
- Primary text: `rgba(0,0,0,0.87)`
- Secondary text: `rgba(0,0,0,0.58)`
- Destructive accent: a restrained deep red for delete actions

Usage rules:

- Use warm cream, not pure white, as the main page background
- Reserve deep green for strong structural sections like footer, hero accents, or highlight bands
- Use CTA green for action buttons and action emphasis
- Avoid adding unrelated accent colors

### Typography

The implementation should use a clean sans-serif stack close in spirit to the design document, without introducing serif or script treatments in this scope.

Typography principles:

- Large headings with slightly tight tracking
- Comfortable body size and line height
- Clear contrast between section titles and supporting copy
- No decorative or novelty font choices

### Shape and Depth

- Primary radius for cards: about `12px`
- Buttons: large full-pill appearance
- Shadows: soft, layered, low-contrast
- No heavy neumorphism, no glassmorphism, no loud gradients

## 6. Page Designs

### 6.1 Shared Layout

#### Header

The header should:

- Replace the default bootstrap navbar feel with a cleaner branded shell
- Use a warm light background
- Present the brand name more intentionally
- Keep navigation concise

Structure:

- Left: brand/title
- Right or inline: `Home`, `Products`, `Categories`
- Mobile: collapsed navigation remains acceptable if needed through Bootstrap behavior

Behavior:

- Maintain strong readability on small screens
- Keep spacing and alignment consistent with the rest of the redesign

#### Main Container

The body should:

- Sit on a warm cream canvas
- Use larger top/bottom spacing than the default scaffold
- Support both landing sections and grid/list layouts

#### Footer

The footer should become:

- A dark green closing band
- Minimal but deliberate
- Visually balanced with the header

It can contain copyright and a privacy link, but should feel integrated instead of appended.

### 6.2 Home Page

The home page should become a short landing page with three sections.

#### Hero

Desktop layout:

- Two-column composition
- Left: headline, short intro copy, two CTAs
- Right: either existing image content if appropriate, or a CSS-only branded composition block with typography and surface layering

Mobile layout:

- Stack vertically
- Keep CTA area easy to tap

Hero content goals:

- Explain the site in one glance
- Push users toward `Products` first and `Categories` second

#### Feature Summary

Below the hero, add a compact section highlighting:

- Product management
- Category organization
- Cleaner daily workflow

These should be small cards or columns, not long paragraphs.

#### Quick Entry

Add a simple section with prominent entry cards linking to:

- `Products`
- `Categories`

This gives the page a functional purpose beyond presentation.

### 6.3 Products Page

This is the key page in the redesign.

#### Page Header

A top section above the grid should include:

- `Products` title
- Short operational subtitle
- Prominent `Add Product` button

Optional:

- Small item count if available directly from the model count in the view

Do not introduce fake filters or search controls unless backed by real behavior.

#### Toolbar Layer

A lightweight utility row below the header may contain:

- Product count or small summary text
- A passive layout label if useful

This row should stay minimal and should not create expectations for unsupported features.

#### Product Grid

Replace the table with a responsive card grid:

- Mobile: 1 column
- Tablet: 2 columns
- Desktop: 3 columns
- Large desktop: optionally 4 columns if spacing remains strong

Each product card should contain:

- Product image at the top
- Product name as the main heading
- Product price as a clear visual anchor
- Product description clamped to a short preview
- A bottom action zone for `View`, `Edit`, and `Delete`

#### Product Card Behavior

Visual behavior:

- Equal-height cards within the grid
- Gentle hover lift
- Soft separator between content and actions

Action hierarchy:

- `Edit`: most prominent secondary action
- `View`: visible but lighter
- `Delete`: clearly destructive without overpowering the card

The page must still feel manageable for CRUD work, not like a read-only storefront.

#### Image Handling

When product images exist:

- Use `object-fit: cover`
- Maintain consistent crop ratio

When images are missing or broken:

- Show a clean placeholder block
- Use CSS-based neutral background and text treatment
- Do not inject custom SVG illustrations

### 6.4 Categories Page

The `Categories` page should be redesigned into a simpler companion view.

Recommended structure: card-list hybrid

Each category row/card contains:

- Small image thumbnail on the left if available
- Category name and supporting metadata in the center
- Actions on the right: `View`, `Edit`, `Delete`

Top of page includes:

- `Categories` title
- Short subtitle
- `Add Category` CTA

Why this structure:

- Matches the new product language without stealing focus
- Works better than a raw table
- Keeps action density practical

## 7. Components

### Buttons

Use a consistent pill style:

- Primary CTA: filled `#00754A`, white text
- Secondary CTA: outlined style using the green brand range
- Destructive action: understated red styling, likely text or thin outline

Buttons should not look like default Bootstrap buttons after redesign.

### Cards

Use cards as the main visual primitive:

- White surface
- Soft radius
- Light shadow
- Generous internal spacing

### Links and Actions

Links inside action groups should be visually organized rather than separated only by raw pipe characters.

Preferred pattern:

- Inline action cluster
- Small buttons or structured action pills

### Empty States

If no items are present:

- Show a calm empty state panel
- Provide a clear CTA to add the first item
- Avoid empty tables or blank content areas

## 8. Responsive Behavior

### Mobile

- Header collapses cleanly
- Hero stacks vertically
- Product cards become one per row
- Action buttons remain tappable and readable

### Tablet

- Grid shifts to two columns
- Header and landing layout gain more breathing room

### Desktop

- Full visual hierarchy appears
- Product grid becomes the main centerpiece
- Home hero can use a two-column composition effectively

## 9. Accessibility and Usability

The redesign must preserve usability:

- Maintain clear text contrast on cream and green surfaces
- Keep action labels explicit
- Preserve semantic navigation and button usage in Razor views
- Ensure hover-only cues are not required for understanding actions
- Keep touch targets large enough on smaller screens

## 10. Error Handling

The redesign should account for common data issues:

- Missing product/category image: show CSS placeholder block
- Long names/descriptions: clamp or wrap without breaking card alignment
- Empty datasets: show designed empty state instead of blank structures

## 11. Testing and Verification Requirements

Before considering implementation complete, verify:

- Shared layout works on mobile, tablet, and desktop
- `Home`, `Products`, and `Categories` all follow the same visual system
- Product cards align consistently across rows
- `View`, `Edit`, and `Delete` remain obvious and usable
- Category rows/cards remain readable with and without images
- No custom illustrated SVG assets were introduced
- Existing navigation still works correctly

## 12. Non-Goals

This redesign does not include:

- New backend features such as search, filtering, sorting, or pagination
- Database changes
- Reworking create/update/delete forms
- New custom illustration production
- Full branding asset redesign

## 13. Implementation Notes

Expected main implementation areas:

- `Views/Shared/_Layout.cshtml`
- `Views/Home/Index.cshtml`
- `Views/Product/Index.cshtml`
- `Views/Category/Index.cshtml`
- `wwwroot/css/site.css`
- Potentially `Views/Shared/_Layout.cshtml.css` if retained, though centralizing shared styling in `site.css` is preferred

Implementation should avoid over-fragmenting CSS for this scope. A small, coherent shared styling layer is preferable to spreading page identity across many scattered files.

## 14. Risks

- If current product/category models lack stable image URLs, placeholders will appear often; placeholders therefore need to look intentional
- If Bootstrap defaults are not sufficiently overridden, the redesign will feel half-finished
- If card actions are made too subtle, admin efficiency will drop
- If action styling is made too strong, the page will lose its premium retail balance

## 15. Final Decision Summary

Approved design choices:

- Overall direction: `Hybrid`
- Primary emphasis: `Products`
- Product page style: `Balanced` between catalog beauty and admin usability
- Visual direction: closely follow `DESIGN.md`
- Current redesign scope: main pages only
- No custom illustrated SVG assets
