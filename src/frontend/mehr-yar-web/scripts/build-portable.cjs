/* Dependency-native-binary-free frontend build for this small, fixed module graph.
 * Standard Vite remains the supported release build. This artifact uses the real API,
 * production React, external hashed assets and no fixture or simulated data. */
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const cp = require('node:child_process');
const ts = require('typescript');
const root = path.resolve(__dirname, '..');
const src = path.join(root, 'src');
const deps = path.join(root, 'node_modules');
const out = path.join(root, 'dist-portable');
for (const project of ['tsconfig.app.json', 'tsconfig.node.json']) {
  cp.execFileSync(process.execPath, [path.join(deps, 'typescript/lib/tsc.js'), '-p', path.join(root, project), '--pretty', 'false'], {stdio:'inherit'});
}
const modules = {};
const vendors = {
  'react':'react/cjs/react.production.js',
  'react/jsx-runtime':'react/cjs/react-jsx-runtime.production.js',
  'react-dom':'react-dom/cjs/react-dom.production.js',
  'react-dom/client':'react-dom/cjs/react-dom-client.production.js',
  'scheduler':'scheduler/cjs/scheduler.production.js'
};
for (const [name, file] of Object.entries(vendors)) modules[name] = fs.readFileSync(path.join(deps, file), 'utf8');
for (const name of fs.readdirSync(src).filter(n=>/\.tsx?$/.test(n)).sort()) {
  const result = ts.transpileModule(fs.readFileSync(path.join(src,name),'utf8'), {fileName:name, reportDiagnostics:true, compilerOptions:{module:ts.ModuleKind.CommonJS,target:ts.ScriptTarget.ES2022,jsx:ts.JsxEmit.ReactJSX,esModuleInterop:true,removeComments:true}});
  if (result.diagnostics?.some(d=>d.category===ts.DiagnosticCategory.Error)) throw new Error('Transpile failed: '+name);
  modules['./'+name.replace(/\.tsx?$/,'')] = result.outputText;
}
modules['./index.css']='';
for (const [name, body] of Object.entries(modules)) {
  for (const match of body.matchAll(/\brequire\(["']([^"']+)["']\)/g)) {
    if (!Object.hasOwn(modules,match[1])) throw new Error('Unresolved import '+match[1]+' in '+name);
  }
}
const bundle = '"use strict";\n(()=>{const modules={'+Object.entries(modules).map(([k,v])=>JSON.stringify(k)+':function(require,module,exports){\n'+v+'\n}').join(',\n')+'};const cache=Object.create(null);function req(k){if(cache[k])return cache[k].exports;if(!Object.hasOwn(modules,k))throw Error("Unknown module "+k);const m=cache[k]={exports:{}};modules[k](req,m,m.exports);return m.exports;}req("./main");})();\n';
const css = fs.readFileSync(path.join(src,'index.css'),'utf8');
const hash = s=>crypto.createHash('sha256').update(s).digest('hex').slice(0,16);
fs.rmSync(out,{recursive:true,force:true});
fs.mkdirSync(path.join(out,'assets'),{recursive:true});
fs.cpSync(path.join(root,'public'),out,{recursive:true});
const script='assets/mehr-'+hash(bundle)+'.js',style='assets/mehr-'+hash(css)+'.css';
fs.writeFileSync(path.join(out,script),bundle);
fs.writeFileSync(path.join(out,style),css);
let html=fs.readFileSync(path.join(root,'index.html'),'utf8').replace('</head>',`<link rel="stylesheet" href="/${style}" />\n  </head>`).replace('<script type="module" src="/src/main.tsx"></script>',`<script defer src="/${script}"></script>`);
fs.writeFileSync(path.join(out,'index.html'),html);
fs.mkdirSync(path.join(out,'licenses'));
for(const pkg of ['react','react-dom','scheduler'])fs.copyFileSync(path.join(deps,pkg,'LICENSE'),path.join(out,'licenses',pkg+'.txt'));
console.log('Portable production-mode asset build complete: '+script+' ('+Buffer.byteLength(bundle)+' bytes), '+style+' ('+Buffer.byteLength(css)+' bytes). No API fixtures included.');
