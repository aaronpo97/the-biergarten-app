"""Merge doc-audit fragments into one report with numbered IEEE references.

Reads every NN-*.md fragment in the work folder in name order, replaces each {{cite:...}} token
with [n], and appends a References section. Each path and line range is checked against the
audited commit (git objects), not the working tree, so later renames do not break the check.

Usage:
  python3 -I merge_citations.py REPO WORK_DIR OUT_FILE [--commit SHA] [--author NAME]
                                [--accessed "Dec. 13, 2026"]

Exit code 0 when every citation resolves; 1 when one or more citations has a problem (the
report is still written, so the problems can be fixed in the fragments and the script run again).
"""

import argparse
import datetime
import pathlib
import re
import subprocess
import sys

TOKEN = re.compile(r"\{\{cite:([^}]+)\}\}")
LINES = re.compile(r"^(.*?):(\d+)(?:\s*[-–]\s*(\d+))?$")


def git(repo, *args):
    return subprocess.check_output(
        ["git", "-C", str(repo), *args], text=True, stderr=subprocess.DEVNULL
    ).strip()


def web_base(repo):
    """Turn the origin remote (SSH or HTTPS) into the project's web URL."""
    url = git(repo, "remote", "get-url", "origin")
    url = re.sub(r"\.git$", "", url)
    ssh = re.match(r"^git@([^:]+):(.+)$", url)
    if ssh:
        return f"https://{ssh.group(1)}/{ssh.group(2)}"
    return re.sub(r"^https?://[^@/]+@", "https://", url)


def parse(raw):
    raw = raw.strip().strip("`")
    if raw.startswith("commit:"):
        return ("commit", raw[len("commit:"):].strip(), None, None)
    m = LINES.match(raw)
    if m:
        start = int(m.group(2))
        return ("file", m.group(1), start, int(m.group(3) or start))
    return ("file", raw.rstrip("/"), None, None)


def main():
    ap = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    ap.add_argument("repo", type=pathlib.Path)
    ap.add_argument("work_dir", type=pathlib.Path)
    ap.add_argument("out_file", type=pathlib.Path)
    ap.add_argument("--commit", default="HEAD", help="audited commit (default HEAD)")
    ap.add_argument("--author", default="A. Po", help="IEEE author of the repository")
    ap.add_argument("--accessed", default=datetime.date.today().strftime("%b. %d, %Y"))
    args = ap.parse_args()

    repo, sha = args.repo, git(args.repo, "rev-parse", args.commit)
    base, title = web_base(repo), "*The Biergarten App*"
    refs, order, problems = {}, [], []

    def reference(key):
        kind, path, start, end = key
        if kind == "commit":
            try:
                full = git(repo, "rev-parse", path)
                subject, date = git(
                    repo, "show", "-s", "--format=%s%x1f%ad", "--date=format:%b. %d, %Y", full
                ).split("\x1f")
            except subprocess.CalledProcessError:
                problems.append(f"unknown commit {path}")
                return f'"Commit {path}," {title} (unknown commit).'
            return (f'{args.author}, "{subject}," {title}, GitLab repository, commit {full[:8]}, '
                    f"{date}. [Online]. Available: {base}/-/commit/{full}")

        try:
            is_dir = git(repo, "cat-file", "-t", f"{sha}:{path}") == "tree"
        except subprocess.CalledProcessError:
            problems.append(f"missing path {path} at {sha[:8]}")
            is_dir = False
        else:
            if start is not None and is_dir:
                problems.append(f"line range on a folder {path}")
            elif start is not None:
                count = len(git(repo, "show", f"{sha}:{path}").split("\n"))
                if start < 1 or start > end or end > count:
                    problems.append(f"bad range {path}:{start}-{end} (file has {count} lines)")
        lines = "" if start is None else (f", line {start}" if start == end else f", lines {start}–{end}")
        anchor = "" if start is None else (f"#L{start}" if start == end else f"#L{start}-{end}")
        return (f'{args.author}, "{path.split("/")[-1]}" ({"directory" if is_dir else "source file"} '
                f"`{path}`), {title}, GitLab repository, commit {sha[:8]}{lines}. [Online]. "
                f"Available: {base}/-/{'tree' if is_dir else 'blob'}/{sha}/{path}{anchor}. "
                f"Accessed: {args.accessed}.")

    def number(match):
        key = parse(match.group(1))
        if key not in refs:
            refs[key] = len(order) + 1
            order.append(key)
        return f"[{refs[key]}]"

    fragments = sorted(args.work_dir.glob("[0-9][0-9]-*.md"))
    if not fragments:
        sys.exit(f"ERROR: no NN-*.md fragments in {args.work_dir}")
    body = "\n\n".join(TOKEN.sub(number, f.read_text(encoding="utf-8")) for f in fragments)
    references = "\n".join(f"[{i}] {reference(k)}  " for i, k in enumerate(order, 1))
    args.out_file.write_text(f"{body}\n\n## References\n\n{references}\n", encoding="utf-8")

    print(f"{args.out_file}: {len(fragments)} fragments, {len(order)} references, "
          f"{len(problems)} citation problems")
    for p in problems:
        print(f"  - {p}")
    sys.exit(1 if problems else 0)


if __name__ == "__main__":
    main()
