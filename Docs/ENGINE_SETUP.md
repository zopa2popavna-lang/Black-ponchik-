# Engine integration status

## Selected foundation

- Repository: https://github.com/in0finite/SanAndreasUnity
- Default branch reviewed: `dev`
- Unity project version in upstream: `2020.3.26f1`
- Upstream license: MIT
- Upstream describes Android builds and multiplayer as supported/tested.
- Upstream setup opens `Assets/Scenes/Startup.unity`.

## Current limitation

The GitHub connection can read the upstream repository and write files to this repository, but it does not expose a repository-fork operation. Rebuilding the full Unity project by copying API-visible files is not reliable: the project contains binary assets and Git submodules, and the submodule contents must be fetched separately.

Therefore, the upstream Unity project has **not** been copied into this repository yet. Do not treat this repository as an importable Unity project until the source and submodules are present.

## Required import

Create a GitHub fork of the upstream repository, then set the fork's repository name to `Black-ponchik-` if GitHub permits the rename. Keep the original upstream history and all submodule references. After that, project branding and safe role-play systems can be implemented on top of the fork.

If retaining this separate repository is important, the full upstream project must be imported with Git while preserving history and initializing submodules. A file-by-file web upload is not an acceptable substitute.

## Scope for the first playable build

Prioritize non-combat role-play systems:
1. Mobile main menu and character profile.
2. Character movement and touch controls.
3. Vehicle entry, driving, and parking.
4. City navigation and public locations.
5. Jobs, tasks, rewards, and economy.
6. Clothing, inventory, housing, and businesses.
7. Multiplayer identity, chat, and persistence.

Do not add combat mechanics or real-world weapon instructions. Keep the first prototype focused on city life and role-play.
