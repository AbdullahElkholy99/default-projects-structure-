import { useEffect, useState } from "react";
import "./BioverseLoader.css";

export default function BioverseLoader({ progress = 0, delay = 200 }) {
  const [visible, setVisible] = useState(delay <= 0);

  useEffect(() => {
    if (visible) return undefined;
    const id = setTimeout(() => setVisible(true), delay);
    return () => clearTimeout(id);
  }, [delay, visible]);

  const value = Math.min(100, Math.max(0, Math.round(progress)));

  if (!visible) return null;

  return (
    <div
      className="bv-loader"
      role="progressbar"
      aria-valuemin={0}
      aria-valuemax={100}
      aria-valuenow={value}
      aria-label="Loading"
    >
      <svg className="bv-logo" viewBox="20 80 160 185" aria-hidden="true">
        <g className="bv-strands" fill="none" strokeLinecap="round">
          <path d="M72 96C34 134 78 170 112 192C142 212 150 236 126 252" stroke="#1f6fb5" strokeWidth="15" />
          <path d="M148 108C158 142 124 160 98 180C68 202 56 232 80 252" stroke="#0d3b6e" strokeWidth="15" />
        </g>
        <g className="bv-rungs" stroke="#0d3b6e" strokeWidth="6" strokeLinecap="round">
          <line x1="76" y1="206" x2="130" y2="206" />
          <line x1="72" y1="222" x2="134" y2="222" />
          <line x1="76" y1="238" x2="128" y2="238" />
        </g>
      </svg>
      <p className="bv-text">Loading</p>
      <p className="bv-count">{value}%</p>
    </div>
  );
}
