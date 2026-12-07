import {
  AMBIENT_REPS,
  LOGIN_COPY,
  MAP_GEOMETRY,
  STORY_TEXT,
} from "./loginConstants";

const [firstStopX, firstStopY] = MAP_GEOMETRY.stops[0];

export default function VisitMap({ story }) {
  const { mapRefs, pinGroupRefs } = story;
  const { geofence, stops, viewBox } = MAP_GEOMETRY;

  return (
    <div className="login-mapbox">
      <div className="login-live">
        <span className="login-live-dot" aria-hidden="true" />
        {LOGIN_COPY.liveBadge}
      </div>

      <svg
        ref={mapRefs.svg}
        data-geofence="idle"
        viewBox={viewBox}
        role="img"
        aria-label={LOGIN_COPY.mapAriaLabel}
        className="login-map"
      >
        <rect
          className="login-map-surface"
          width="310"
          height="230"
        />

        <g className="login-map-block">
          <rect x="8" y="10" width="62" height="40" rx="3" />
          <rect x="82" y="10" width="48" height="40" rx="3" />
          <rect x="142" y="10" width="40" height="30" rx="3" />
          <rect x="8" y="62" width="40" height="46" rx="3" />
          <rect x="60" y="62" width="58" height="34" rx="3" />
          <rect x="195" y="108" width="50" height="38" rx="3" />
          <rect x="258" y="70" width="44" height="40" rx="3" />
          <rect x="120" y="140" width="44" height="30" rx="3" />
          <rect x="178" y="158" width="56" height="30" rx="3" />
          <rect x="248" y="150" width="52" height="40" rx="3" />
          <rect x="8" y="120" width="50" height="34" rx="3" />
          <rect x="70" y="174" width="44" height="40" rx="3" />
          <rect x="196" y="14" width="50" height="34" rx="3" />
          <rect x="258" y="12" width="40" height="14" rx="3" />
        </g>

        <rect
          className="login-map-park"
          x="126"
          y="62"
          width="58"
          height="36"
          rx="6"
        />

        <path
          className="login-map-river"
          d="M0 210 C50 196 90 214 140 202 S230 192 310 208"
          fill="none"
          strokeWidth="12"
          strokeOpacity="0.55"
          strokeLinecap="round"
        />

        <g
          className="login-map-road"
          strokeWidth="5"
          strokeLinecap="round"
          fill="none"
        >
          <path d="M0 170 C40 160 70 140 110 128 S190 104 230 80 S290 40 310 30" />
          <path d="M70 0 C72 60 90 110 96 230" strokeWidth="3" />
          <path d="M190 0 C196 50 200 110 204 230" strokeWidth="3" />
        </g>

        <g className="login-map-minor-road" strokeWidth="2" fill="none">
          <path d="M0 56 H310" />
          <path d="M0 114 H310" />
          <path d="M0 154 H310" />
          <path d="M128 0 V230" />
          <path d="M250 0 V230" />
        </g>

        <text className="login-map-label" x="12" y="224" fontSize="11">
          Ashmoun
        </text>
        <text className="login-map-label" x="236" y="222" fontSize="11">
          Banha
        </text>
        <text className="login-map-label-ok" x="130" y="84" fontSize="11">
          Clinic
        </text>

        {AMBIENT_REPS.map((rep) => (
          <path
            key={`${rep.id}-path`}
            id={rep.id}
            d={rep.path}
            fill="none"
            strokeOpacity="0.2"
            strokeWidth="1.5"
            className={`login-map-rep-${rep.tone}`}
          />
        ))}

        {!story.reducedMotion &&
          AMBIENT_REPS.map((rep) => (
            <circle
              key={rep.id}
              r="4.5"
              strokeWidth="1.5"
              className={`login-map-rep-dot login-map-rep-dot-${rep.tone}`}
            >
              <animateMotion dur={rep.duration} repeatCount="indefinite">
                <mpath href={`#${rep.id}`} />
              </animateMotion>
            </circle>
          ))}

        <path
          ref={mapRefs.route}
          d={MAP_GEOMETRY.routePath}
          fill="none"
          stroke="none"
        />
        <path
          ref={mapRefs.routeBase}
          d={MAP_GEOMETRY.routePath}
          fill="none"
          strokeWidth="2"
          strokeLinecap="round"
          className="login-map-route-base"
        />
        <path
          ref={mapRefs.routeActive}
          d={MAP_GEOMETRY.routePath}
          fill="none"
          strokeWidth="3"
          strokeLinecap="round"
          className="login-map-route-active"
        />

        <circle
          ref={mapRefs.geofence}
          className="login-geofence"
          cx={geofence.cx}
          cy={geofence.cy}
          r={geofence.radius}
          strokeWidth="1.4"
          strokeDasharray="5 4"
          opacity="0"
        />
        <text
          ref={mapRefs.geofenceLabel}
          className="login-geofence-label"
          x={geofence.cx}
          y={geofence.cy + 52}
          textAnchor="middle"
          fontSize="11"
          opacity="0"
        >
          300 m
        </text>

        <line
          ref={mapRefs.connector}
          className="login-map-connector"
          x1="0"
          y1="0"
          x2="0"
          y2="0"
          strokeWidth="1.2"
          strokeDasharray="3 3"
          opacity="0"
        />

        <g fontSize="11" textAnchor="middle">
          {stops.map(([x, y], index) => (
            <g
              key={`stop-${x}-${y}`}
              ref={(element) => {
                pinGroupRefs.current[index] = element;
              }}
              data-state="pending"
              className="login-stop"
            >
              <circle cx={x} cy={y} r="8" strokeWidth="2" />
              <text x={x} y={y + 4}>
                {index + 1}
              </text>
            </g>
          ))}
        </g>

        <circle
          ref={mapRefs.pulse}
          className="login-pulse login-map-pulse"
          cx={firstStopX}
          cy={firstStopY}
          r="8"
        />
        <circle
          ref={mapRefs.dot}
          className="login-map-dot"
          cx={firstStopX}
          cy={firstStopY}
          r="6"
          strokeWidth="2"
        />
      </svg>

      <div className="login-pill" ref={mapRefs.pill}>
        <span className="login-pill-dot" aria-hidden="true" />
        <span ref={mapRefs.pillText}>{STORY_TEXT.plan}</span>
      </div>
    </div>
  );
}
