import { MapPin } from "lucide-react";
import useReducedMotion from "./hooks/useReducedMotion";
import useVisitStory from "./hooks/useVisitStory";
import VisitMap from "./VisitMap";
import { BRAND_NAME, KPI, LOGIN_COPY, STAGES } from "./loginConstants";

export default function VisitStoryPanel() {
  const reducedMotion = useReducedMotion();
  const story = useVisitStory({ reducedMotion });
  const { selectStage, stage } = story;

  const verified = stage === STAGES.length - 1;
  const visits = verified ? KPI.visits.verified : KPI.visits.baseline;
  const compliance = verified
    ? KPI.compliance.verified
    : KPI.compliance.baseline;

  return (
    <aside className="login-panel hidden md:flex" aria-label="Visit overview">
      <div className="login-brand">
        <span className="login-brand-logo" aria-hidden="true">
          <MapPin size={17} strokeWidth={2.2} />
        </span>
        {BRAND_NAME}
      </div>

      <h2 className="login-headline">{LOGIN_COPY.headline}</h2>
      <p className="login-sub">{LOGIN_COPY.subtext}</p>

      <VisitMap story={story} />

      <div className="login-steps" role="group" aria-label="Visit stages">
        {STAGES.map((item) => {
          const state =
            item.id === stage ? " on" : item.id < stage ? " dn" : "";

          return (
            <button
              key={item.id}
              type="button"
              className={`login-step${state}`}
              onClick={() => selectStage(item.id)}
              aria-pressed={item.id === stage}
            >
              <b aria-hidden="true">{item.id + 1}</b>
              {item.label}
            </button>
          );
        })}
      </div>

      <div className="login-kpi">
        <div>
          <div className="login-kpi-label">Visits today</div>
          <div className="login-kpi-value">
            {visits} / {KPI.visits.total}
          </div>
        </div>

        <div className="login-kpi-compliance">
          <div className="login-kpi-label">Plan compliance {compliance}%</div>
          <div
            className="login-track"
            role="progressbar"
            aria-label="Plan compliance"
            aria-valuemin={0}
            aria-valuemax={100}
            aria-valuenow={compliance}
          >
            <div
              className="login-track-bar"
              style={{ width: `${compliance}%` }}
            />
          </div>
        </div>
      </div>
    </aside>
  );
}
