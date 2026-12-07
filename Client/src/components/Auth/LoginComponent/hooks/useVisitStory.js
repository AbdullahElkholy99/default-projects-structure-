import { useCallback, useLayoutEffect, useRef, useState } from "react";
import {
  MAP_GEOMETRY,
  STAGE_COUNT,
  STAGE_DURATION_MS,
  STORY_TEXT,
} from "../loginConstants";

const { doctor, geofence, metersPerPixel, stops } = MAP_GEOMETRY;

const clamp01 = (value) => Math.max(0, Math.min(1, value));
const easeInOut = (progress) => progress * progress * (3 - 2 * progress);

function setAttributes(element, attributes) {
  if (!element) return;

  Object.entries(attributes).forEach(([name, value]) => {
    element.setAttribute(name, String(value));
  });
}

/**
 * Finds the distance along the route (in SVG user units) closest to a stop.
 * Mirrors the 0.5 px sampling used by the original prototype.
 */
function lengthNearestTo(route, totalLength, [x, y]) {
  let nearest = 0;
  let nearestSquared = Infinity;

  for (let length = 0; length <= totalLength; length += 0.5) {
    const point = route.getPointAtLength(length);
    const dx = point.x - x;
    const dy = point.y - y;
    const squared = dx * dx + dy * dy;

    if (squared < nearestSquared) {
      nearestSquared = squared;
      nearest = length;
    }
  }

  return nearest;
}

/**
 * Owns the visit-story timeline.
 *
 * The animation runs on requestAnimationFrame and writes SVG attributes
 * directly through refs. React state is only updated when the active stage
 * changes, never on individual frames.
 */
export default function useVisitStory({ reducedMotion = false } = {}) {
  const [stage, setStage] = useState(reducedMotion ? STAGE_COUNT - 1 : 0);

  const stageRef = useRef(stage);
  const geometryRef = useRef(null);
  const frameRef = useRef(0);
  const startRef = useRef(0);

  const routeRef = useRef(null);
  const routeBaseRef = useRef(null);
  const routeActiveRef = useRef(null);
  const dotRef = useRef(null);
  const pulseRef = useRef(null);
  const geofenceRef = useRef(null);
  const geofenceLabelRef = useRef(null);
  const connectorRef = useRef(null);
  const pillRef = useRef(null);
  const pillTextRef = useRef(null);

  const pinGroupRefs = useRef([]);
  const pinCircleRefs = useRef([]);
  const pinTextRefs = useRef([]);

  const render = useCallback((nextStage, progress) => {
    const geometry = geometryRef.current;
    const route = routeRef.current;
    if (!geometry || !route) return;

    const { length, stopLengths, targetLength } = geometry;

    if (stageRef.current !== nextStage) {
      stageRef.current = nextStage;
      setStage(nextStage);
    }

    const p = clamp01(progress);
    const eased = easeInOut(p);

    let travelled = 0;
    if (nextStage === 1) {
      travelled = eased * (targetLength - 52);
    } else if (nextStage === 2) {
      travelled = targetLength - 52 + eased * 42;
    } else if (nextStage === 3) {
      travelled = targetLength - 10 + Math.min(1, p * 3) * 10;
    }

    const point = route.getPointAtLength(Math.max(0, travelled));

    setAttributes(dotRef.current, { cx: point.x, cy: point.y });
    setAttributes(pulseRef.current, { cx: point.x, cy: point.y });

    if (routeBaseRef.current) {
      routeBaseRef.current.style.strokeDashoffset = String(
        nextStage === 0 ? length * (1 - eased) : 0,
      );
    }
    if (routeActiveRef.current) {
      routeActiveRef.current.style.strokeDashoffset = String(
        length - travelled,
      );
    }

    const distance = Math.round(
      Math.hypot(point.x - doctor.x, point.y - doctor.y) * metersPerPixel,
    );
    const inside = distance <= geofence.thresholdMeters;

    for (let index = 0; index < stops.length; index += 1) {
      const group = pinGroupRefs.current[index];
      const circle = pinCircleRefs.current[index];
      const label = pinTextRefs.current[index];

      if (group) {
        group.setAttribute(
          "opacity",
          String(nextStage === 0 ? clamp01(p * 7 - index) : 1),
        );
      }

      let pinState = "pending";
      if (index < 2 && travelled >= stopLengths[index] - 1) {
        pinState = "done";
      }
      if (index === 2) {
        pinState =
          nextStage === 3 && p > 0.3
            ? "done"
            : nextStage >= 1
              ? "target"
              : "pending";
      }

      group.dataset.state = pinState;
    }

    const geofenceVisible = nextStage >= 1;
    const geofenceInside =
      (nextStage === 2 && inside) || nextStage === 3;

    if (geofenceRef.current) {
      geofenceRef.current.dataset.geofence =
        geofenceInside ? "inside" : "idle";
    }
    if (geofenceLabelRef.current) {
      geofenceLabelRef.current.dataset.geofence =
        geofenceInside ? "inside" : "idle";
    }

    setAttributes(connectorRef.current, {
      x1: point.x,
      y1: point.y,
      x2: doctor.x,
      y2: doctor.y,
      opacity: nextStage === 2 ? 0.6 : 0,
    });

    let pillText = STORY_TEXT.plan;
    let pillTone = "";

    if (nextStage === 1) {
      pillText = STORY_TEXT.travel(distance);
    } else if (nextStage === 2) {
      pillText = inside
        ? STORY_TEXT.inside(distance)
        : STORY_TEXT.outside(distance);
      pillTone = inside ? "ok" : "warn";
    } else if (nextStage === 3) {
      pillText = STORY_TEXT.report;
      pillTone = "ok";
    }

    if (
      pillTextRef.current &&
      pillTextRef.current.textContent !== pillText
    ) {
      pillTextRef.current.textContent = pillText;
    }

    const pillClassName = pillTone ? `login-pill ${pillTone}` : "login-pill";
    if (pillRef.current && pillRef.current.className !== pillClassName) {
      pillRef.current.className = pillClassName;
    }
  }, []);

  useLayoutEffect(() => {
    const route = routeRef.current;
    if (!route) return undefined;

    const length = route.getTotalLength();
    const stopLengths = stops.map((stop) =>
      lengthNearestTo(route, length, stop),
    );

    geometryRef.current = {
      length,
      stopLengths,
      targetLength: stopLengths[2],
    };

    if (routeBaseRef.current) {
      routeBaseRef.current.style.strokeDasharray = String(length);
    }
    if (routeActiveRef.current) {
      routeActiveRef.current.style.strokeDasharray = String(length);
    }

    if (reducedMotion) {
      render(STAGE_COUNT - 1, 1);
      return undefined;
    }

    render(0, 0);
    startRef.current = performance.now();

    const tick = (now) => {
      const cycle = STAGE_DURATION_MS * STAGE_COUNT;
      const elapsed = (now - startRef.current) % cycle;
      const nextStage = Math.floor(elapsed / STAGE_DURATION_MS);
      const progress = (elapsed % STAGE_DURATION_MS) / STAGE_DURATION_MS;

      render(nextStage, progress);
      frameRef.current = requestAnimationFrame(tick);
    };

    frameRef.current = requestAnimationFrame(tick);

    return () => cancelAnimationFrame(frameRef.current);
  }, [reducedMotion, render]);

  const selectStage = useCallback(
    (next) => {
      const target = Number(next);
      if (!Number.isInteger(target) || target < 0 || target >= STAGE_COUNT) {
        return;
      }

      if (reducedMotion) {
        render(target, 1);
        return;
      }

      startRef.current = performance.now() - target * STAGE_DURATION_MS;
      render(target, 0);
    },
    [reducedMotion, render],
  );

  return {
    stage,
    selectStage,
    reducedMotion,
    mapRefs: {
      route: routeRef,
      routeBase: routeBaseRef,
      routeActive: routeActiveRef,
      dot: dotRef,
      pulse: pulseRef,
      geofence: geofenceRef,
      geofenceLabel: geofenceLabelRef,
      connector: connectorRef,
      pill: pillRef,
      pillText: pillTextRef,
    },
    pinGroupRefs,
    pinCircleRefs,
    pinTextRefs,
  };
}
