#!/usr/bin/env sh
set -eu
cd "$(dirname "$0")"
if command -v pdflatex >/dev/null 2>&1 && command -v latexmk >/dev/null 2>&1; then
    exec latexmk -pdf -shell-escape -interaction=nonstopmode -halt-on-error report.tex
else
    echo 'Cannot build report.pdf: install latexmk and pdfLaTeX with the HCMUT class dependencies; see README.md.' >&2
    exit 127
fi
