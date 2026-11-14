#!/usr/bin/env bash
# Render every *.cobertura.xml under a directory as one Markdown report.
# Usage: cobertura-to-markdown.sh <results-dir> [output.md]   (output defaults to stdout)
set -euo pipefail

here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
results="$(cd "${1:?usage: cobertura-to-markdown.sh <results-dir> [output.md]}" && pwd)"
out="${2:-/dev/stdout}"

saxon_version="12.5"
resolver_version="5.2.2"
cache="${SAXON_CACHE:-${RUNNER_TEMP:-${TMPDIR:-/tmp}}/saxon}"
mkdir -p "$cache"

fetch() { # <path> <sha1>
  local file="$cache/$(basename "$1")"
  if [ ! -f "$file" ]; then
    curl -sSfL --retry 4 --retry-delay 3 -o "$file" "https://repo1.maven.org/maven2/$1"
  fi
  echo "$2  $file" | sha1sum -c --quiet -
}

fetch "net/sf/saxon/Saxon-HE/$saxon_version/Saxon-HE-$saxon_version.jar" 57c007520e2879387b8d13d0a512e9566eeffa73
fetch "org/xmlresolver/xmlresolver/$resolver_version/xmlresolver-$resolver_version.jar" 152378e04ba01898847bf38fad5023c7d52f0c9d
fetch "org/xmlresolver/xmlresolver/$resolver_version/xmlresolver-$resolver_version-data.jar" 5624ede8b8e374979194acaae9f34cff23b62b3e

java -cp "$cache/Saxon-HE-$saxon_version.jar:$cache/xmlresolver-$resolver_version.jar:$cache/xmlresolver-$resolver_version-data.jar" \
  net.sf.saxon.Transform -xsl:"$here/cobertura-to-markdown.xsl" -it:main \
  "dir=file://$results/" ${COVERAGE_THRESHOLD:+threshold=$COVERAGE_THRESHOLD} > "$out"
