#!/usr/bin/env python3
"""Export the local pixel UI at 1280x720 with Chromium (no web server)."""
import argparse
from concurrent.futures import ThreadPoolExecutor
import json
from pathlib import Path
import re
import shutil
import subprocess

ROOT = Path(__file__).resolve().parent
VIEWS = ('menu', 'nights', 'tutorial', 'fight', 'jump', 'runner', 'hidden', 'closed',
         'shadow', 'pause', 'prepare', 'settings', 'result', 'board', 'guest',
         'pending', 'save-error', 'load-error', 'delete', 'delete-retry', 'deleted',
         'records', 'defeat', 'characters')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--browser', help='Path to Chromium or chrome-headless-shell')
    args = parser.parse_args()
    cached = list((Path.home() / '.cache/ms-playwright').glob('chromium_headless_shell-*/chrome-headless-shell-linux64/chrome-headless-shell'))
    browser = args.browser or shutil.which('chromium') or shutil.which('chromium-browser') or (str(sorted(cached)[-1]) if cached else None)
    if not browser:
        parser.error('Install Chromium or supply --browser /path/to/chromium')
    source = (ROOT / 'index.html').read_text()
    embedded = json.loads(re.search(r'const pixelSprites=(.*?);', source).group(1))
    assert embedded == json.loads((ROOT.parent / 'assets/pixel-sprites.json').read_text()), 'Embedded sprite grids differ from shared source'
    output = ROOT.parent / 'assets/mockups'
    output.mkdir(exist_ok=True)

    def capture(view):
        command = [browser, '--no-sandbox', '--disable-dev-shm-usage', '--hide-scrollbars',
                   '--disable-lcd-text', '--window-size=1280,720', '--run-all-compositor-stages-before-draw',
                   '--virtual-time-budget=500', f'--screenshot={output / (view + ".png")}',
                   (ROOT / 'index.html').as_uri() + '?capture=1&screen=' + view]
        subprocess.run(command, check=True, stdout=subprocess.DEVNULL, stderr=subprocess.PIPE)
        return view

    with ThreadPoolExecutor(max_workers=3) as pool:
        print('Captured:', ', '.join(pool.map(capture, VIEWS)))


if __name__ == '__main__':
    main()
