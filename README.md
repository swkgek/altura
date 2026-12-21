# Altura

Altura is a consultancy &amp; business website delivered as a static HTML site
(rebranded from the Conbiz theme).

## Project structure

- `altura-html-files/` — the website itself. This is the folder you deploy.
  - `index.html` and the other page files
  - `assets/css/altura.css`, `assets/css/altura-responsive.css` — theme styles
  - `assets/js/altura.js` — theme scripts
  - `assets/vendors/` — third-party libraries (Bootstrap, jQuery, etc.)
- `altura-documentations/` — the original template help docs. Not part of the live site.

## Run locally

Requires [Node.js](https://nodejs.org/) (v18 or newer).

```bash
npm install   # one time, installs the local web server
npm start     # serves the site and opens http://localhost:3000
```

`npm start` serves the `altura-html-files/` folder with caching disabled, so you can
edit any `.html`, `.css`, or `.js` file and just refresh the browser to see changes.

Use `npm run serve` if you want the server without auto-opening a browser tab.

## Deploy

The site is fully static — no build step. Upload the contents of `altura-html-files/`
to any static host (Netlify, Vercel, GitHub Pages, Amazon S3, nginx, etc.).

## Dependencies & managing content

See **[DEPENDENCIES.md](DEPENDENCIES.md)** for the full list of CSS/JS libraries, the
external services the site talks to (Google Fonts, Google Maps, Mailchimp, the PHP
contact form), what was trimmed in cleanup, and a "where do I edit what" guide.
