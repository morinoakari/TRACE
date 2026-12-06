"""Read-only pre-commit audit. Python 3 standard library; emits no matched secrets."""
from pathlib import Path
import re, json, hashlib, subprocess, sys

root=Path(__file__).resolve().parents[1]
baseline=json.loads((root/'Verification/approved-assets.sha256.json').read_text(encoding='utf-8'))
errors=[]
for name,digest in baseline.items():
    p=root/name
    if not p.is_file() or hashlib.sha256(p.read_bytes()).hexdigest()!=digest:
        errors.append('Approved baseline mismatch: '+name)
allowed={'00','01','02','03','04','05','06','18'}
found={p.stem.removeprefix('Guide') for p in (root/'Assets/TRACE/Generated/Guides').glob('Guide*.asset')}
if found!=allowed:errors.append('Catalog is not the approved eight-guide set')
paths=[]
for base in ['Assets','Packages','ProjectSettings','Tools','Verification','ThirdParty']:
    for p in (root/base).rglob('*'):
        if not p.is_file():continue
        rel=p.relative_to(root).as_posix()
        if rel.startswith(('Assets/UdonSharp/','Assets/SerializedUdonPrograms/')) or rel in ('Assets/UdonSharp.meta','Assets/SerializedUdonPrograms.meta'):continue
        if rel.startswith(('Tools/.downloads/','Verification/local/','Tools/__pycache__/')):continue
        if rel.startswith('Packages/com.vrchat.') and not rel.startswith('Packages/com.vrchat.core.vpm-resolver/'):continue
        paths.append(p)
paths+=list(root.glob('*.md'))+[root/'.gitignore',root/'.gitattributes']
secret_patterns=[rb'gh[pousr]_[A-Za-z0-9]{30,}',rb'github_pat_[A-Za-z0-9_]{40,}',rb'-----BEGIN (?:RSA |EC |OPENSSH )?PRIVATE KEY-----',rb'(?i)bearer\s+[A-Za-z0-9_.-]{25,}',rb'(?i)(?:api[_-]?key|password|access[_-]?token)\s*[=:]\s*[\"\x27][A-Za-z0-9_./+=-]{16,}']
for p in paths:
    rel=p.relative_to(root).as_posix()
    if p.stat().st_size>=50*1024*1024:errors.append('Large file needs review: '+rel)
    data=p.read_bytes()
    if rel.startswith('Assets/') and re.search(r'(SourceModels|Robot|Knight|robot|knight|(?:Guide|Mesh|Thumb)(?:12|24)\.)',rel):
        errors.append('Excluded asset: '+rel)
    if rel.startswith('Assets/') and not rel.endswith('.meta') and not p.with_name(p.name+'.meta').exists():
        errors.append('Missing meta: '+rel)
    if any(re.search(pattern,data) for pattern in secret_patterns):errors.append('Potential credential (content redacted): '+rel)
    if re.search(rb'(?i)[c-z]:[\\/](?:users|documents and settings)[\\/]',data):errors.append('Machine-specific user path: '+rel)
    if re.search(rb'wrld_[0-9a-f-]{36}|usr_[0-9a-f-]{36}',data):errors.append('VRChat account/world ID: '+rel)
    if rel.endswith('.meta') and not p.with_name(p.name[:-5]).exists():errors.append('Orphan meta: '+rel)
guids={}
for p in (root/'Assets').rglob('*.meta'):
    match=re.search(r'^guid: ([0-9a-f]{32})',p.read_text(encoding='utf-8-sig'),re.M)
    if match:
        g=match.group(1)
        if g in guids:errors.append('Duplicate asset GUID: '+p.relative_to(root).as_posix())
        guids[g]=p
if (root/'.git').exists():
    tracked=subprocess.check_output(['git','ls-files','-z'],cwd=root).decode().split('\0')
    for name in filter(None,tracked):
        if name.startswith(('Library/','Temp/','Logs/','UserSettings/','Packages/com.vrchat.base/','Packages/com.vrchat.worlds/')):
            errors.append('Forbidden tracked path: '+name)
result={'status':'PASS' if not errors else 'FAIL','scope':'File inventory, preserved asset hashes, names, metadata, credential signatures; not a guarantee against every possible secret','checkedFiles':len(paths),'bytes':sum(p.stat().st_size for p in paths),'approvedFiles':len(baseline),'guides':sorted(found),'maxFileBytes':max(p.stat().st_size for p in paths),'errors':errors}
print(json.dumps(result,indent=2,ensure_ascii=False))
sys.exit(bool(errors))
