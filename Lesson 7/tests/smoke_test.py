import subprocess, tempfile, pathlib

project = pathlib.Path(__file__).resolve().parents[1]
subprocess.run(['dotnet', 'build', str(project / 'Lesson 7.csproj')], check=True)
exe = ['dotnet', str(project / 'bin/Debug/net10.0/Lesson 7.dll')]
def run(folder,s):
 r=subprocess.run(exe,input=s,text=True,capture_output=True,cwd=folder,timeout=20)
 assert r.returncode==0,(r.returncode,r.stdout,r.stderr)
 return r.stdout
with tempfile.TemporaryDirectory() as d:
 out=run(d,'n\nalice\npass123\nA\nOne\n2000\nadd "abc; \\n test"\nstatus 0 inprogress\nupdate 0 "changed"\nundo\nredo\nundo\nprofile --out\nn\nbob\npass456\nB\nTwo\n2001\nview\nundo\nadd "bob task"\nprofile --out\ny\nalice\npass123\nview\nexit\n')
 assert 'InProgress' in out and 'История пуста.' in out and 'Список задач пуст.' in out, out
 files=list((pathlib.Path(d)/'data').glob('todos_*.csv')); assert len(files)==2
 text='\n'.join(x.read_text() for x in files)
 assert 'InProgress' in text and 'bob task' in text and 'changed' not in text,text
 profiles=(pathlib.Path(d)/'data/profile.csv').read_text(); assert 'pass123' not in profiles and 'pass456' not in profiles
 out=run(d,'y\nalice\nwrong\ny\nalice\npass123\nview\nstatus 0 completed\nundo\nredo\nexit\n')
 assert 'Неверный логин или пароль' in out and 'InProgress' in out,out
 assert 'Completed' in '\n'.join(x.read_text() for x in files)
 out=run(d,'y\nalice\npass123\nadd --multiline\nfirst; "one"\nsecond\\tail\n!end\nprofile --out\ny\nalice\npass123\nread 1\nexit\n')
 assert 'first; "one"\nsecond\\tail' in out,out
 print('PASS: profiles, password hashing, isolation, CSV escaping, persistence, status, undo/redo, reload')
