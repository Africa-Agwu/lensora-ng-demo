import { spawn } from 'node:child_process';
import { fileURLToPath } from 'node:url';

const cwd = fileURLToPath(new URL('../', import.meta.url));
const isWin = process.platform === 'win32';

const api = spawn(
  isWin ? 'dotnet.exe' : 'dotnet',
  ['run', '--project', 'backend/src/Lensora.Api', '--urls', 'http://127.0.0.1:3001'],
  { cwd, stdio: 'inherit', windowsHide: true }
);

const web = spawn(
  process.execPath,
  ['node_modules/vite/bin/vite.js'],
  { cwd, stdio: 'inherit', windowsHide: true }
);

const children = [api, web];
let stopping = false;

function stop(code = 0) {
  if (stopping) return;
  stopping = true;
  for (const child of children) {
    try {
      child.kill();
    } catch {
      // ignore
    }
  }
  process.exitCode = code;
}

for (const child of children) {
  child.on('error', (error) => {
    console.error(error.message);
    stop(1);
  });
  child.on('exit', (code) => stop(code || 0));
}

process.on('SIGINT', () => stop(0));
process.on('SIGTERM', () => stop(0));
