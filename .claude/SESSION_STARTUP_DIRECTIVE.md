# Session Startup Directive - Eric's World

**Project:** Eric's World - Weekly Calendar Dashboard
**Stack:** .NET 9 Blazor Server | Microsoft Graph API | OpenWeatherMap | NewsAPI
**Branch:** Kremer-dev (working branch) | main (protected)
**Repo:** https://github.com/KremerWTE/Eric-s-World.git
**Version:** v1.0 (Eric's World)
**Safety Level:** Maximum

---

## Startup Modes

| Mode | When | Load | Time |
|------|------|------|------|
| **Quick** (80%) | Resuming recent work, tasks clear | `NEXT_STEPS.md` only | <5s |
| **Balanced** (15%) | New phase, full task context needed | `NEXT_STEPS.md` + `MASTER_TODO.md` + latest session | ~10s |
| **Comprehensive** (5%) | Architecture decisions, major planning | All context files | ~15s |

---

## Step 1 - Branch Safety (MANDATORY - Every Session)

```bash
git branch --show-current
```

**Protected Branches (NO direct commits):**
- `main`, `master`, `dev`
- Any branch containing: `beta`, `stage`, `staging`, `production`, `prod`, `deploy`

**Safe Working Branch:** `Kremer-dev`

**If on protected branch → create working branch immediately:**
```bash
git checkout -b Kremer-dev
# OR
git checkout -b feature/[FEATURE_NAME]
```

## Step 2 - Sync with Remote (REQUIRED)

```bash
git fetch origin && git pull origin Kremer-dev
```

## Step 3 - Load Context

- **Quick:** Read `NEXT_STEPS.md` only
- **Balanced:** Read `NEXT_STEPS.md` + `MASTER_TODO.md` + `sessions/recent/[LATEST].md`
- **Comprehensive:** All of balanced + `README.md` + relevant `docs/` files

## Step 4 - Present Summary

```
# Session Startup - Eric's World

**Branch:** Kremer-dev | **Status:** ✅ Safe
**Phase:** [CURRENT_PHASE] ([PERCENT]% complete)
**Mode:** [Quick/Balanced/Comprehensive]

## Next Tasks
1. [TASK_1]
2. [TASK_2]
3. [TASK_3]

## Recent Completion
- [LAST_SESSION_COMPLETION]

What would you like to focus on?
```

---

## Critical Rules

### Database Prohibitions
- ❌ No LocalDB, SQLite, or local SQL Server instances
- ❌ No `appsettings.Development.json` pointing to localhost DB
- ✅ Always use shared development SQL server (if applicable)

### Git Prohibitions (Without EXPLICIT confirmation)
- ❌ Commit to `main`, `master`, `dev`, or any protected branch
- ❌ Force push (`--force`, `-f`)
- ❌ Delete remote branches
- ❌ Amend pushed commits
- ❌ Commit secrets or API keys (OpenWeatherMap, NewsAPI, Azure AD)
- ❌ Add "Co-Authored-By: Claude" attribution

### Git Requirements
- ✅ Branch safety check at EVERY startup
- ✅ Sync with remote BEFORE starting work
- ✅ Conventional commits: `type(scope): description`
  - Types: `feat`, `fix`, `docs`, `test`, `chore`, `ci`, `refactor`, `perf`, `style`
- ✅ Minimum 10-character commit messages

### File Organization
- ✅ Session notes → `sessions/recent/YYYY-MM-DD_description.md`
- ✅ Docs → `docs/[category]/` (setup, guides, reference, architecture)
- ✅ Scripts → `scripts/`
- ✅ Data/seeds → `data/`

**Allowed Root Files ONLY:**
- `README.md`, `MASTER_TODO.md`, `NEXT_STEPS.md`
- `.gitignore`, `.gitattributes`, `LICENSE`, `CHANGELOG.md`
- `ErisWorld.sln` (build file)

---

## Project Key Paths

```
Eric's-World/
├── .claude/                     # Claude directives (this file)
├── .github/                     # CI/CD workflows, issue templates
├── data/                        # Data files, seeds, sample data
├── docs/
│   ├── architecture/            # Technical architecture docs
│   ├── guides/                  # User-facing guides (DASHBOARD_GUIDE)
│   ├── reference/               # Technical reference (DESIGN_SPECS, TODO)
│   ├── reports/                 # Session reports, analysis
│   └── setup/                   # Setup docs (SETUP, API_SETUP, QUICKSTART)
├── scripts/                     # Build and utility scripts
├── sessions/
│   ├── recent/                  # Last 10 session summaries
│   └── archive/YYYY-MM/         # Older session archives
├── src/
│   └── ericsworld.web/          # .NET 9 Blazor Server app
│       ├── Components/          # Razor components
│       ├── Models/              # C# data models
│       ├── Services/            # Business logic, API clients
│       └── wwwroot/             # Static assets
├── MASTER_TODO.md               # Project plan & phase tracker
├── NEXT_STEPS.md                # Quick-mode startup (immediate tasks)
└── README.md                    # Project overview
```

---

## Session End Protocol (MANDATORY)

**Required at every session end:**

1. **Update MASTER_TODO.md** if phase completed or milestone reached
2. **Update NEXT_STEPS.md** if tasks changed significantly
3. **Create session summary** → `sessions/recent/YYYY-MM-DD_description.md`
4. **Verify checklist:**
   - [ ] NEXT_STEPS.md accurate
   - [ ] MASTER_TODO.md updated (if needed)
   - [ ] Session summary created
   - [ ] All commits pushed to Kremer-dev
   - [ ] On safe branch (Kremer-dev)

---

## Quick Reference

**Every Session Start:**
1. ⚠️ Check branch (MANDATORY)
2. 🔄 Sync with remote
3. 📖 Load NEXT_STEPS.md (+ more if needed)
4. 📝 Present summary

**Every Session End:**
1. 📋 Update MASTER_TODO.md (if major work)
2. 📋 Update NEXT_STEPS.md (always)
3. ✍️ Create session summary
4. ⬆️ Push commits to Kremer-dev

**Protected:** `main`, `master`, `dev`, `*beta*`, `*stage*`, `*prod*`
**Safe:** `Kremer-dev`, `feature/*`, `fix/*`, `bugfix/*`, `hotfix/*`
