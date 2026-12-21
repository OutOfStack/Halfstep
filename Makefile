# Shortcuts for building and running Halfstep. Run `make` for the list.
# Needs GNU Make 4.2+ (on Windows: winget install ezwinports.make), Git LFS and the Unity CLI (`unity`).

SHELL := powershell.exe
.SHELLFLAGS := -NoProfile -Command

# Editor version and changeset, from ProjectSettings/ProjectVersion.txt.
version_file := $(file < ProjectSettings/ProjectVersion.txt)
open_paren := (
close_paren := )
EDITOR_VERSION := $(word 2,$(version_file))
CHANGESET := $(subst $(open_paren),,$(subst $(close_paren),,$(word 5,$(version_file))))
PLAYER := Builds/Windows/Halfstep.exe
# Any .NET 10 SDK works. By default, use the one bundled with the project's Editor.
DOTNET ?= $(shell Join-Path (Split-Path ((unity editors -i --json | ConvertFrom-Json).data.items | Where-Object version -eq '$(EDITOR_VERSION)').location) Data/DotNetSdk/dotnet.exe)

.PHONY: help setup open build run test format check-format

help:
	@echo "make setup         Pull LFS files and install Unity $(EDITOR_VERSION)"
	@echo "make open          Open the project in the Unity Editor"
	@echo "make build         Build the Windows player into $(PLAYER)"
	@echo "make run           Start the player, building it first if it is missing"
	@echo "make build run     Rebuild, then start the player"
	@echo "make test          Run the EditMode tests"
	@echo "make format        Fix C# formatting"
	@echo "make check-format  Check C# formatting, as CI does"

setup:
	git lfs install
	git lfs pull
	unity install $(EDITOR_VERSION) --changeset $(CHANGESET) --yes

open:
	unity open .

build:
	unity build . --target StandaloneWindows64 --output $(PLAYER)

$(PLAYER):
	unity build . --target StandaloneWindows64 --output $(PLAYER)

run: $(PLAYER)
	Start-Process $(PLAYER)

test:
	unity test . --mode EditMode --output test-results.xml

format:
	& '$(DOTNET)' format whitespace Assets --folder
	& '$(DOTNET)' format whitespace tools --folder

check-format:
	& '$(DOTNET)' format whitespace Assets --folder --verify-no-changes
	& '$(DOTNET)' format whitespace tools --folder --verify-no-changes
