#!/usr/bin/env bash
# Installs the third-party agent skills this repo relies on.
#
# `skills add` resolves the install directory and skills-lock.json from the current
# directory, with no flag to override either, so this moves to the repo root first.
# Run from anywhere else and the skills land in a nested .claude/.claude/skills tree.
set -euo pipefail

cd "$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

add_skill() {
    npx --yes skills add "$@" --agent claude-code --yes
}

# ASP.NET Core (apps/api, apps/pipeline, libs) — official openai/skills curated skill
add_skill openai/skills --skill aspnet-core

# daisyUI components on Tailwind v4 (web/frontend) — official saadeghi skill
add_skill saadeghi/daisyui

# React Router v8 framework mode (web/frontend) — official remix-run skill
add_skill remix-run/agent-skills --skill react-router-framework-mode

# Astro patterns (docs-site, Starlight-based) — community skill
add_skill incluud/astro-agent-skills

# ASD-STE100 Simplified Technical English rewriting for agent-facing prose — community skill
add_skill danyuchn/asd-ste100-skill
