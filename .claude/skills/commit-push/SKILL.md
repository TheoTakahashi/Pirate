---
name: commit-push
description: "git staged의 diff를 보고 커밋 메시지 한 줄을 지어 커밋하고 현재 브랜치에 push까지 한다. '커밋하고 푸시', '커밋 푸시', 'commit and push' 등에 사용."
argument-hint: "(없음 — staged 변경을 커밋·push)"
user-invocable: true
allowed-tools: Bash
model: haiku
---

# Commit Push

`git diff --cached`(staged)를 보고 커밋 메시지 **한 줄**을 지어 커밋하고 push한다.
비었으면 "staged된 변경이 없습니다" 하고 멈춘다.

`git log --oneline -8`로 기존 스타일(이 repo는 한글)을 확인해 맞춘다.

**staged만 커밋한다** — `git add`/`reset`으로 staged 범위를 바꾸지 않는다. unstaged·untracked는 건드리지 않는다.

1. `git commit -m "<메시지>"`
2. `git push` (upstream이 없으면 `git push -u origin <현재 브랜치>`)
3. force push 금지. push가 거부되면(원격이 앞섬 등) 멈추고 상황만 보고한다.

끝나면 커밋 해시 · 메시지 · push된 브랜치를 출력한다.
