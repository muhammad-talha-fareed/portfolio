import React, { useState } from 'react';

// Same truth table as the lab circuit.
const PROBES = [22, 44, 66, 88];
const STATES = [
  { name: 'empty', bits: '0000', on: [] },
  { name: 'low', bits: '1000', on: ['Green LED'] },
  { name: 'medium', bits: '1100', on: ['Yellow LED'] },
  { name: 'high', bits: '1110', on: ['Red LED'] },
  { name: 'full', bits: '1111', on: ['Red LED', 'Buzzer'] },
];
const OUTPUTS = { 'Green LED': '#3c8f5f', 'Yellow LED': '#d9a520', 'Red LED': '#bd3b32', Buzzer: '#e6edf3' };

export default function WaterLevel() {
  const [level, setLevel] = useState(50);
  const state = STATES[PROBES.filter((p) => level >= p).length];

  return (
    <div className="bg-dev-bg rounded-xl p-5 border border-dev-border grid grid-cols-[1fr_auto] gap-6 items-center">
      <div className="relative h-44 border-2 border-t-0 border-dev-muted rounded-b-lg overflow-hidden bg-dev-surface" aria-hidden="true">
        <div className="absolute inset-x-0 bottom-0 bg-[#2c5f8a] transition-[height] duration-200" style={{ height: `${level}%` }} />
        {PROBES.map((p, i) => (
          <div key={p} className="absolute right-0 w-2/5 border-t-2 border-dev-text" style={{ bottom: `${p}%` }}>
            <span className="absolute right-full mr-2 -top-2.5 font-mono text-xs">S{i + 1}</span>
          </div>
        ))}
      </div>
      <ul className="space-y-3 text-sm">
        {Object.entries(OUTPUTS).map(([name, color]) => {
          const on = state.on.includes(name);
          return (
            <li key={name} className={`flex items-center gap-3 ${on ? 'font-semibold text-white' : 'text-dev-muted'}`}>
              <span className="w-4 h-4 rounded-full border-2 border-dev-muted" style={on ? { background: color } : undefined} />
              {name}
              <span className="sr-only">{on ? 'on' : 'off'}</span>
            </li>
          );
        })}
      </ul>
      <div className="col-span-2">
        <label htmlFor="water-level" className="text-sm font-semibold">Water level</label>
        <input
          id="water-level"
          type="range"
          min="0"
          max="100"
          value={level}
          onChange={(e) => setLevel(Number(e.target.value))}
          aria-valuetext={`${level}%, ${state.name}`}
          className="mt-3 w-full accent-dev-accent"
        />
        <p className="mt-3 font-mono text-sm text-dev-muted">S1-S4 = {state.bits} ({state.name})</p>
      </div>
    </div>
  );
}
