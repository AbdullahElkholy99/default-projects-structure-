import { useEffect, useState } from "react";

export function useFakeProgress(done) {
  const [p, setP] = useState(0);
  useEffect(() => {
    if (done) { setP(100); return; }
    const id = setInterval(() => {
      setP((v) => (v < 90 ? v + (90 - v) * 0.06 + 0.3 : v));
    }, 100);
    return () => clearInterval(id);
  }, [done]);
  return p;
}
