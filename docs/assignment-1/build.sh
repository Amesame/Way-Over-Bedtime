#!/usr/bin/env sh
set -eu
cd "$(dirname "$0")"
if command -v xelatex >/dev/null 2>&1 && command -v latexmk >/dev/null 2>&1; then
    exec latexmk -xelatex -interaction=nonstopmode -halt-on-error report.tex
elif command -v latexmk >/dev/null 2>&1; then
    exec latexmk -pdf -interaction=nonstopmode -halt-on-error report.tex
elif command -v tectonic >/dev/null 2>&1; then
    exec tectonic --keep-logs report.tex
else
    echo 'Cannot build report.pdf: install latexmk with a TeX distribution, or Tectonic.' >&2
    exit 127
fi
