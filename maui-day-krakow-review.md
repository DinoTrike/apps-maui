# Deep Review — ".NET MAUI: The AI-First Repository"

**Source reviewed:** `index.html` from repo `kubaflo/maui-day-krakow` (branch `main`).
The live URL `https://kubaflo.github.io/maui-day-krakow/` is blocked by this
environment's network allowlist, so the deck source was pulled from the backing
GitHub repository instead.

**Deck:** Self-contained single-file HTML slide deck (custom CSS + vanilla JS,
no framework). Scroll mode + presentation mode (keyboard/click nav, dark theme,
entrance animations). **21 slides.**

**Talk:** MAUI Day Kraków, May 29 2026 — Jakub Florkowski (@kubaflo) &
Gerald Versluis (@jfversluis).

**Narrative arc:** PR volume explosion → review cost → agentic AI solution →
pipeline mechanics → results → call to action. Polished and well-structured;
the issues below are mostly data inconsistencies and a few copy/technical bugs
that could undermine credibility with a sharp audience.

All findings below were re-validated against the source by grep, and the one
empirical question (Google Fonts behavior) was tested with a live request.

---

## Data accuracy (highest priority — visible on-screen inconsistencies)

### 1. 287 vs 428 reviewed PRs — unexplained mismatch
- Slide 13 intro (line 1387): *"Total parsed PR volume: **428 reviewed**"*
- Slide 15 (line 1509): *"**428** Total PRs Reviewed"*
- But slide 13's monthly bars (lines 1391–1407) are 10 + 27 + 74 + 84 + 92 = **287**.

Charitable read: these could be different metrics — slide 3 mentions "2-3 review
rounds each," so 428 *reviews* vs 287 distinct *PRs* might both be true. But they
appear on the same chart with no distinction, so it reads as a contradiction.
**Fix:** reconcile the numbers or label the two metrics distinctly.

### 2. Skills / instruction-file counts are swapped between two slides
- Slide 9 (line 1252): *"**18 reusable skills + 17 instruction files**"*
- "Want to Try It Yourself?" slide (lines 1328–1329): *"**17 Skills**"* + *"**18 Instruction Files**"*

Direct contradiction. **Fix:** pick one and make both slides agree.

### 3. P75 latency footer not supported by the slide's own buckets
- Slide 14 footer (line 1480): *"P75 latency decreased from **65 to 22 days**"*
- Derived from the displayed 2026 distribution: 70% cumulative at 7 days, 92% at
  30 days → interpolated P75 ≈ **12 days** (not 22).
- 2025 distribution interpolates to P75 ≈ **29 days** (not 65).

Neither footer number is derivable from the chart; they are external figures.
The median 12.5 → 6.3 days claim is the cleaner stat. **Fix:** drop or recompute
the P75 line.

### 4. Slide 12 "PRs Merged: 358 / +62% Merged Faster*"
- Lines 1367–1368; footnote line 1379: *"2026 is ongoing; 358 merged in less total timeframe."*

Mixes an absolute count (358) with a percentage that has no clear base, and the
footnote admits it isn't apples-to-apples. Reads as misleading next to the clean
before/after deltas. **Fix:** show 2025 vs 2026 counts, or drop the percentage.

### 5. 2026 projection is aggressive (soft flag)
- Slide 2 (lines 882/884): 467 PRs in Jan–May, projected **~1,600**.
- 467 over 5 months annualizes to ~1,121; reaching 1,600 requires acceleration.

It *is* labeled "projected," so this is a soft flag, not an error. **Fix:** add a
footnote on the growth assumption, or lower the projection.

### Deltas that check out
- 8% → 22% same-day = +175% ✓
- 23% → 34% (<3 days) = +48% ✓
- 12.5 → 6.3 days = −50% ✓
- Both distribution columns sum to 100% ✓
- "820% growth" (10 → 92, slide 13 title line 1385) ✓

---

## Copy / content

### 6. "VoicOver" typo → "VoiceOver"
- Slide 11 (line 1191). Apple's screen reader is **VoiceOver**.

### 7. Awkward wording
- Slide 16: *"Human reviewer assigns feedback with AI context"* — read "reviews
  with AI context" or "responds with AI context."

### 8. Headline claim
- *".NET MAUI is the most AI-supported .NET repository"* is bold and
  unverifiable. Fine as a hook, but be ready to defend it in Q&A.

---

## Technical / robustness

### 9. Stale hardcoded slide counter
- Control bar HTML hardcodes `Slide 1 of 18` (line 795), but there are **21**
  slides. JS overwrites it with `slides.length` at runtime (lines 1670/1676), so
  the live deck is correct — but a brief "18" can flash if JS is slow/blocked.
  **Fix:** update the literal to 21 (or a neutral placeholder).

### 10. Live QR codes depend on a third-party API at presentation time
- Slides 17 & 18 (lines 1591/1613/1618) load QR images from `api.qrserver.com`.
- The "ai-wiki" slide already uses a local `wiki-qr.png` (consistent precedent).
- A flaky conference network leaves broken QR codes on the closing slides.
  **Fix:** pre-generate and commit all QR PNGs locally.

### 11. Control bar invisible until hover
- `.deck-controls { opacity: 0 }` (line 104), revealed on `:hover`.
- Low severity (presenter drives by keyboard), but hurts scroll-mode
  discoverability. **Fix:** give it a low-but-visible default opacity.

### 12. Google Fonts "Segoe UI" request — harmless no-op (tested)
- Line 9 requests `family=Segoe+UI`, which Google Fonts doesn't serve.
- **Tested:** the full request returns HTTP 200 and serves Inter + Cascadia Code
  fine; Segoe UI is simply ignored and falls back to the local system font.
- No breakage or risk — purely a cosmetic no-op. Optional cleanup: drop the
  `Segoe+UI` family from the URL.

### 13. Non-sequential slide IDs (cosmetic)
- `slide11` sits before `slide9`; named IDs like `slide-pipeline` interleave.
- Display order (DOM order) is correct, but it's a maintenance trap for anyone
  editing by ID.

---

## Strengths worth keeping
- Genuinely self-contained; no build step; works offline except QR/font CDN calls.
- Good keyboard + click-zone navigation, slide counter, dark mode, tasteful
  presentation-mode-only entrance animations.
- All `<img>` elements have alt text.
- Concrete deep links to real PRs/workflows (#35582 memory leak, #35590
  accessibility, `ci-copilot.yml`, `Review-PR.ps1`) make it credible and explorable.

---

## Suggested fix priority
1. Reconcile **287 vs 428**, and fix the **skills/instruction-file swap** (visible contradictions).
2. Localize the **QR codes** (live-demo network risk).
3. Fix **"VoicOver"** and the **"Slide 1 of 18"** literal.
4. Drop/recompute the **P75 (65→22)** and **"+62%"** claims.
