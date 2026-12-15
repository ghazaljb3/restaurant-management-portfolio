"""Export reviewed source and demo assets, with no Git history or build output.

Run from any directory: python scripts/export_portfolio.py
The default destination is an ignored directory in this checkout. No Git commands
or remote operations are performed; no repository is created or made public.
"""
import argparse
import hashlib
import json
from pathlib import Path
import zipfile

ROOT = Path(__file__).resolve().parents[1]
EXCLUDED = {".git", ".vs", ".agents", ".codex", ".aws", "bin", "obj", "packages", "__pycache__"}
EXTENSIONS = {".cs", ".resx", ".csproj", ".sln", ".config", ".settings", ".md", ".png", ".sql", ".ps1", ".py"}
SEED = Path("src/burgerKing/BurgerKing.mdb")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output", type=Path, default=ROOT / ".portfolio-work/public-portfolio")
    args = parser.parse_args()
    destination = args.output.resolve()
    # Exports stay in this workspace and never overwrite existing content.
    destination.relative_to(ROOT)
    if destination == ROOT or destination.exists():
        parser.error("Choose a new output directory inside this checkout.")
    archive = destination.with_suffix(".zip")
    if archive.exists():
        parser.error("The corresponding ZIP already exists. Choose a new output directory.")
    files = [ROOT / name for name in ("README.md", ".gitignore", ".gitattributes")]
    for top in ("src", "docs", "scripts", "tests"):
        for source in (ROOT / top).rglob("*"):
            relative = source.relative_to(ROOT)
            if not source.is_file() or any(part.lower() in EXCLUDED for part in relative.parts):
                continue
            if source.is_symlink():
                raise ValueError("Symbolic links are not exported: " + str(relative))
            if source.suffix.lower() in EXTENSIONS or relative == SEED:
                files.append(source)
    if ROOT / SEED not in files:
        raise ValueError("The fictional demonstration database is missing.")
    manifest = []
    for source in sorted(files):
        relative = source.relative_to(ROOT)
        payload = source.read_bytes()
        output = destination / relative
        output.parent.mkdir(parents=True, exist_ok=True)
        output.write_bytes(payload)
        manifest.append({"path": relative.as_posix(), "sha256": hashlib.sha256(payload).hexdigest(), "bytes": len(payload)})
    (destination / "EXPORT-MANIFEST.json").write_text(json.dumps({
        "description": "Reviewed working-tree export. No .git directory, history, binaries, or original audit copies.",
        "files": manifest,
    }, indent=2) + "\n", encoding="utf-8")
    with zipfile.ZipFile(archive, "x", zipfile.ZIP_DEFLATED) as bundle:
        for source in sorted(destination.rglob("*")):
            if source.is_file():
                bundle.write(source, source.relative_to(destination).as_posix())
    with zipfile.ZipFile(archive) as bundle:
        for name in bundle.namelist():
            assert not any(part.lower() in EXCLUDED for part in Path(name).parts), name
            assert not name.lower().endswith((".dll", ".exe", ".pdb", ".ldb", ".laccdb")), name
        assert bundle.testzip() is None
    print(f"Exported {len(manifest)} reviewed files to {destination}")
    print(f"ZIP: {archive}")
    print(f"SHA256: {hashlib.sha256(archive.read_bytes()).hexdigest()}")


if __name__ == "__main__":
    main()
