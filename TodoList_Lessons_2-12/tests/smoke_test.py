import subprocess, tempfile, pathlib

project = pathlib.Path(__file__).resolve().parents[1]
subprocess.run(['dotnet', 'build', str(project / 'TodoListApp.csproj')], check=True)
exe = ['dotnet', str(project / 'bin/Debug/net10.0/TodoListApp.dll')]
def run(folder,s):
 r=subprocess.run(exe,input=s,text=True,capture_output=True,cwd=folder,timeout=20)
 assert r.returncode==0,(r.returncode,r.stdout,r.stderr)
 return r.stdout
with tempfile.TemporaryDirectory() as d:
 out=run(d,'n\nalice\npass123\nA\nOne\n2000\nadd "abc; \\n test"\nstatus 0 inprogress\nupdate 0 "changed"\nundo\nredo\nundo\nprofile --out\nn\nbob\npass456\nB\nTwo\n2001\nview\nundo\nadd "bob task"\nprofile --out\ny\nalice\npass123\nview -a\nexit\n')
 assert 'InProgress' in out and 'История пуста.' in out and 'Список задач пуст.' in out, out
 files=list((pathlib.Path(d)/'data').glob('todos_*.csv')); assert len(files)==2
 text='\n'.join(x.read_text() for x in files)
 assert 'InProgress' in text and 'bob task' in text and 'changed' not in text,text
 profiles=(pathlib.Path(d)/'data/profile.csv').read_text(); assert 'pass123' not in profiles and 'pass456' not in profiles
 out=run(d,'y\nalice\nwrong\ny\nalice\npass123\nview -a\nstatus 0 completed\nundo\nredo\nexit\n')
 assert 'Неверный логин или пароль' in out and 'InProgress' in out,out
 assert 'Completed' in '\n'.join(x.read_text() for x in files)
 out=run(d,'y\nalice\npass123\nadd --multiline\nfirst; "one"\nsecond\\tail\n!end\nprofile --out\ny\nalice\npass123\nread 1\nexit\n')
 assert 'first; "one"\nsecond\\tail' in out,out
 out=run(d,'y\nalice\npass123\nadd "abcdefghijklmnopqrstuvwxyz123456789"\nview\nview -is\nview --update-date\nview --all\nview --index --status\nread 2\ndelete 2\nundo\nredo\nexit\n')
 assert 'abcdefghijklmnopqrstuvwxyz1234...' in out and 'abcdefghijklmnopqrstuvwxyz123456789' in out, out
 assert 'Индекс' in out and 'Статус' in out and 'Дата изменения' in out, out
 assert 'Задача удалена' in out, out
 for command, expected in [('view', (False, False, False)), ('view -is', (True, True, False)), ('view --update-date', (False, False, True)), ('view --all', (True, True, True)), ('view -i -s', (True, True, False)), ('view -a', (True, True, True))]:
  result=run(d, 'y\nalice\npass123\n' + command + '\nexit\n')
  header=next(line for line in result.splitlines() if 'Задача' in line)
  assert (('Индекс' in header), ('Статус' in header), ('Дата изменения' in header)) == expected, (command, header)
 print('PASS: profiles, password hashing, isolation, CSV escaping, persistence, status, undo/redo, reload')
