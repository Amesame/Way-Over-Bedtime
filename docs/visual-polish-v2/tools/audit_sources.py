#!/usr/bin/env python3
"""Read-only source audit; does not claim runtime or OCR quality acceptance.
Run from any directory. --repo accepts an isolated project parent. --ocr adds
heuristic OCR of production artwork; it cannot identify a font or prove no text.
"""
import argparse, concurrent.futures, hashlib, json, pathlib, re, subprocess, datetime
p=argparse.ArgumentParser();p.add_argument('--repo',type=pathlib.Path,default=pathlib.Path(__file__).resolve().parents[3]);p.add_argument('--output',type=pathlib.Path);p.add_argument('--ocr',action='store_true');p.add_argument('--baseline-manifest',type=pathlib.Path);a=p.parse_args()
root=a.repo.resolve(); assets=root/'WayOverBedtime/Assets'
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def rel(path):return str(path.relative_to(root))
def read(path):return path.read_text(errors='replace')
font=assets/'UI/Fonts/Schoolbell-Regular SDF.asset'
guid=re.search(r'^guid: (\w+)',read(pathlib.Path(str(font)+'.meta')),re.M).group(1)
refs=[];bad=[];texts=[];legacy=[]
for f in sorted(assets.rglob('*')):
 if f.suffix not in ('.unity','.prefab','.asset'):continue
 if 'TextMesh Pro/Examples' in str(f):continue
 text=read(f)
 # Match label/theme/default font fields, excluding font asset's internal source and weight references.
 for m in re.finditer(r'^\s*(m_fontAsset|m_defaultFontAsset|headingFont|bodyFont|semiboldFont):\s*\{([^}]*)\}',text,re.M):
  ref=re.search(r'guid: (\w+)',m.group(2));entry={'file':rel(f),'line':text.count('\n',0,m.start())+1,'field':m.group(1),'guid':ref.group(1) if ref else None}
  refs.append(entry)
  if entry['guid']!=guid:bad.append(entry)
 if f.suffix in ('.unity','.prefab'):
  for m in re.finditer(r'^\s*m_text:\s*(.*)',text,re.M):texts.append({'file':rel(f),'text':m.group(1)})
  if re.search(r'^\s*m_FontData:',text,re.M):legacy.append(rel(f))
font_text=read(font);chars=set(map(int,re.findall(r'm_Unicode: (\d+)',font_text)))
missing={}
for row in texts:
 # Serialized YAML strings can contain literal escapes; report only visible actual codepoints.
 value=re.sub(r'<[^>]*>','',row['text']).strip('"\'')
 absent=sorted({ord(c) for c in value if not c.isspace() and ord(c) not in chars})
 if absent:missing.setdefault(row['file'],[]).append({'text':row['text'],'missing':['U+%04X'%c for c in absent]})
constants={}
for name in ['Core/JumpingPandaModel.cs','Core/LaneRunnerModel.cs','PlayerScript.cs']:
 f=assets/'Scripts'/name
 constants[name]={'sha256':sha(f),'values':re.findall(r'(?:const\s+(?:int|float)|private\s+(?:int|float))\s+(WinScore|ObstacleInterval|FirstObstacleTime|JumpDuration|SafeCrossingTime|SafeWindowStart|SafeWindowEnd|RowInterval|FirstRowTime|pandaHealth|attackCooldown)\s*=\s*([^;]+)',read(f))}
protected=[]
for folder in ['Scripts/Core','Scripts/Data']:
 for f in sorted((assets/folder).glob('*.cs')):
  r=rel(f); result=subprocess.run(['git','show','HEAD:'+r],cwd=root,capture_output=True)
  protected.append({'file':r,'sha256':sha(f),'matches_HEAD':result.returncode==0 and hashlib.sha256(result.stdout).hexdigest()==sha(f)})
if a.baseline_manifest:
 baseline=json.loads(a.baseline_manifest.read_text())
 for entry in protected:entry['matches_pre_polish_snapshot']=baseline.get(entry['file'])==entry['sha256']
licenses=[{'file':rel(f),'sha256':sha(f)} for f in sorted((assets/'UI/Fonts').glob('*')) if 'license' in f.name.lower() or 'ofl' in f.name.lower() if f.suffix!='.meta']
report={'generated_utc':datetime.datetime.now(datetime.timezone.utc).isoformat(),'repo':str(root),'schoolbell_guid':guid,'font_reference_count':len(refs),'font_references':refs,'non_schoolbell_references':bad,'legacy_ui_text_files':legacy,'serialized_text_count':len(texts),'atlas_unicode_count':len(chars),'serialized_missing_glyph_candidates':missing,'minigame_constants':constants,'protected_source_hashes':protected,'font_licenses':licenses,'limitations':['YAML scan includes inactive labels; runtime-created text and material overrides need live inspection.','Missing-glyph candidates need YAML escape decoding and actual displayed text inspection.','OCR is heuristic and cannot establish font identity or absence of embedded text.','HEAD comparison is an audit anchor, not proof that a previous uncommitted baseline matches.']}
if a.ocr:
 images=sorted((assets/'Artwork/UnderTheCovers').rglob('*.png')) if (assets/'Artwork/UnderTheCovers').exists() else []
 images+=sorted((root/'artwork/visual-polish-v2').rglob('*.png'))
 def ocr(f):
  try:
   result=subprocess.run(['tesseract',str(f),'stdout','--psm','11'],capture_output=True,text=True,timeout=25)
   words=' '.join(result.stdout.split())
   return {'file':rel(f),'text_candidate':words,'status':result.returncode}
  except Exception as e:return {'file':rel(f),'error':str(e)}
 with concurrent.futures.ThreadPoolExecutor(max_workers=3) as pool:report['ocr_candidates']=list(pool.map(ocr,images))
output=json.dumps(report,ensure_ascii=False,indent=2)+'\n'
if a.output:a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_text(output)
else:print(output)
print(json.dumps({'font_refs':len(refs),'non_schoolbell':len(bad),'missing_glyph_files':len(missing),'protected_changes':sum(not x['matches_HEAD'] for x in protected),'ocr_images':len(report.get('ocr_candidates',[]))}))
