# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

```bash
npm install
npm run dev       # Vite dev server on port 3000, opens the browser
npm run build     # production build to dist/
npm run preview   # serve dist/ locally
```

There are no tests and no linter. Check a change by running the build and looking at the page at desktop and mobile widths.

## Two separate things live here

- **The site**: `index.html`, `src/` and `public/`. A single-page Vite, React 18 and Tailwind 3 app.
- **`projects/`**: source code or documents of the projects the site shows (C#, Python, HTML, circuit diagrams). Nothing in the site imports from it and the Vite build ignores it. Each folder has its own README.

Do not confuse `projects/` with `public/projects/`, which holds the card images. `.vercelignore` must stay `/projects` with the leading slash: plain `projects` also drops `public/projects/` from the deployment.

## Site architecture

`src/data/portfolioData.js` holds the bio, links, education, projects and skills. Most content changes belong there, not in the JSX. Exceptions: the navbar's short name and menu links are in `Navbar.jsx`, section headings and contact text are in their components, and page metadata is in `index.html`.

There is no router. Sections are anchors (`#about`, `#projects`, `#education`, `#skills`, `#contact`), so adding or removing one means changing both `App.jsx` and `navLinks` in `Navbar.jsx`.

`App.jsx` owns `selectedProject`. `Projects.jsx` renders the cards and the details modal from it, and `Navbar` hides while the modal is open.

### Project entries

- `image` is a path under `public/`; covers are 960x480.
- `icon` is a string mapped to a Lucide icon in `getProjectIcon` in `Projects.jsx`; unknown names fall back to `Layout`.
- `github` links to the matching folder in `projects/` on `main`, so renaming a folder breaks its link.
- `simulator: true` shows `WaterLevel.jsx` in that project's modal. Interactive demos belong inside their project, not in a section of their own.
- `status` must be accurate. When it changes, update the table in `README.md` too.

### Styling

Colours are the `dev-*` tokens in `tailwind.config.js`; `src/index.css` repeats some of the same hex values for cards, keycaps and the cursor, so change both. Keep the look flat: no glows, neon or pink.

`Reveal.jsx` handles scroll-in animation. Reduced motion is handled globally in `index.css`.

## Deployment

Pushing to `main` deploys to https://talha-fareed.vercel.app (Vercel project `talha-fareed`). That URL is hardcoded in the canonical and Open Graph tags in `index.html`.

`vercel.json` rewrites unknown paths to `index.html`, so a missing image returns 200 with HTML. Check the content type, not only the status code, when verifying assets.

The contact buttons open GitHub issues, so Issues must stay enabled on the repository.
