---
paths:
  - "web/frontend/**"
---

# Frontend (`web/frontend/`)

_Read more: [Architecture — Frontend](docs-site/src/content/docs/web/architecture.md#frontend-architecture) ·
[Theme system](docs-site/src/content/docs/web/architecture.md#theme-system) ·
[Getting started — Frontend](docs-site/src/content/docs/web/getting-started.md#frontend)_

```bash
npm run dev              # needs API_BASE_URL and SESSION_SECRET
npm run typecheck        # react-router typegen first, then tsc
npm run lint             # lint:fix to apply; format:check / format for prettier
npm run test:storybook             # Vitest browser-mode story tests
npm run test:storybook:playwright  # Playwright against Storybook
```

- Features under `app/features/` own their `routes/`, `components/`, `hooks/`, schemas, and
  server-side loader helpers; shared UI sits in `app/components/ui/`. Routes are registered in
  `app/routes.ts` (config-based routing).
- Stories are **colocated** as `*.stories.tsx` beside the component; top-level `stories/` holds
  only `Configure.mdx`.
- Style with semantic DaisyUI tokens (`primary`, `success`, `surface`, `highlight`) over hard-coded
  colors, across four themes (Lager, Stout, Cassis, Weizen).
- Defer client-only children such as Leaflet maps past hydration with
  `app/components/ClientOnly.tsx`.
- Handoff docs track, per page, which data is real versus filler and which backend work closes
  each gap. Read the relevant one before touching those routes and update it when a gap closes:
  `HOME_HANDOFF.md`, `BREWERY_HANDOFF.md`, `USER_PROFILE_HANDOFF.md`, `BEER_HANDOFF.md`, each in
  its feature folder under `web/frontend/app/features/`.
- Filler data needs an explicit user instruction and a handoff entry.
