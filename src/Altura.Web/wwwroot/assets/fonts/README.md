# Self-hosted web fonts — licences

These font files are served directly from the Altura website (`/assets/fonts/`) instead of
being loaded from Google's servers. Self-hosting means visitors' browsers make **no request to
`fonts.googleapis.com` / `fonts.gstatic.com`**, so no visitor IP address or request data is shared
with a third party when a page loads. This is part of the privacy work in Task 2.

The `@font-face` rules that reference these files are in
[`../css/altura-fonts.css`](../css/altura-fonts.css). That CSS was mirrored verbatim from Google
Fonts' `css2` output; only the `url(...)` paths were rewritten to point at this local folder. The
`.woff2` binaries are the exact files Google serves.

## Fonts and licences

All three families are published by their authors under the **SIL Open Font License, Version 1.1
(OFL-1.1)**. The full, unmodified licence text for each family is included in this folder (see the
`*-OFL.txt` files below). The OFL permits embedding, redistribution and web use; it requires that the
licence travel with the font files, which is why these text files are kept alongside the `.woff2`
binaries.

| Family | Copyright | Licence | Full text | Source |
|---|---|---|---|---|
| **Manrope** | Copyright 2018 The Manrope Project Authors (https://github.com/googlefonts/manrope) | SIL OFL 1.1 | [`Manrope-OFL.txt`](./Manrope-OFL.txt) | [Google Fonts](https://fonts.google.com/specimen/Manrope) |
| **DM Sans** | Copyright 2014 The DM Sans Project Authors (https://github.com/googlefonts/dm-fonts) | SIL OFL 1.1 | [`DMSans-OFL.txt`](./DMSans-OFL.txt) | [Google Fonts](https://fonts.google.com/specimen/DM+Sans) |
| **Italianno** | Copyright 2009 The Italianno Project Authors (https://github.com/googlefonts/italianno) | SIL OFL 1.1 | [`Italianno-OFL.txt`](./Italianno-OFL.txt) | [Google Fonts](https://fonts.google.com/specimen/Italianno) |

The copyright lines above are reproduced from the licence files exactly as published upstream; they
have not been altered.

## Which `.woff2` file belongs to which family

The Google filenames are opaque hashes, so this maps them for future maintainers. Each family ships
one file per Unicode subset (and, for DM Sans, per style), which is why there are 13 files for 3
families.

**Manrope** — weights 300–800 share these six subset files:
- `xn7gYHE41ni1AdIRggexSg.woff2` — latin
- `xn7gYHE41ni1AdIRggmxSuXd.woff2` — latin-ext
- `xn7gYHE41ni1AdIRggSxSuXd.woff2` — greek
- `xn7gYHE41ni1AdIRggixSuXd.woff2` — vietnamese
- `xn7gYHE41ni1AdIRggOxSuXd.woff2` — cyrillic
- `xn7gYHE41ni1AdIRggqxSuXd.woff2` — cyrillic-ext

**DM Sans** — weights 400/500/700, normal and italic:
- `rP2Yp2ywxg089UriI5-g4vlH9VoD8Cmcqbu0-K4.woff2` — normal, latin
- `rP2Yp2ywxg089UriI5-g4vlH9VoD8Cmcqbu6-K6h9Q.woff2` — normal, latin-ext
- `rP2Wp2ywxg089UriCZaSExd86J3t9jz86MvyyKy58Q.woff2` — italic, latin
- `rP2Wp2ywxg089UriCZaSExd86J3t9jz86MvyyKK58VXh.woff2` — italic, latin-ext

**Italianno** — weight 400:
- `dg4n_p3sv6gCJkwzT6RXiJwo.woff2` — latin
- `dg4n_p3sv6gCJkwzT6RXhpwocwM.woff2` — latin-ext
- `dg4n_p3sv6gCJkwzT6RXh5wocwM.woff2` — vietnamese

## If you update or add a font

1. Keep the matching OFL (or other) licence file in this folder — the OFL requires the licence to be
   distributed with the font.
2. Prefer self-hosting over linking to `fonts.googleapis.com`, to preserve the no-third-party-request
   privacy position described in the privacy and cookie policies.
3. If you ever add a font under a different licence, record it here and check its terms allow web
   embedding and redistribution.
