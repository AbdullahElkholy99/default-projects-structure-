import { cleanup, render, screen } from "@testing-library/react";
import { afterEach, describe, expect, it } from "vitest";
import { StatCard } from "../StatCard";

afterEach(() => {
  cleanup();
});

function TestIcon(props) {
  return <svg data-testid="stat-icon" {...props} />;
}

const baseProps = {
  icon: TestIcon,
  label: "Total Events",
  value: "42",
  unit: "events",
  labelToday: "All matching events",
};

describe("StatCard", () => {
  it("applies the primary KPI gradient as a background image", () => {
    render(<StatCard {...baseProps} gradient="primary" />);

    const card = screen.getByText("Total Events").closest("div[style]");
    expect(card.getAttribute("style")).toContain(
      "background-image: var(--color-kpi-gradient-primary)",
    );
    expect(card).not.toHaveClass("bg-[var(--color-kpi-gradient-primary)]");
  });

  it("applies the dark KPI gradient for the secondary variant", () => {
    render(<StatCard {...baseProps} gradient="dark" />);

    const card = screen.getByText("Total Events").closest("div[style]");
    expect(card.getAttribute("style")).toContain(
      "background-image: var(--color-kpi-gradient-dark)",
    );
  });

  it("uses a readable text hierarchy on the gradient", () => {
    render(<StatCard {...baseProps} gradient="primary" />);

    expect(screen.getByText("Total Events")).toHaveClass("text-white");
    expect(screen.getByText("42")).toHaveClass("text-3xl", "font-bold", "text-white");
    expect(screen.getByText("events")).toHaveClass("text-white/90");
    expect(screen.getByText("All matching events")).toHaveClass("text-white/90");
    expect(screen.getByTestId("stat-icon")).toHaveClass("text-white");
  });

  it("allows long labels and hints to wrap without clipping", () => {
    render(
      <StatCard
        {...baseProps}
        gradient="dark"
        label="Events in Selected Period"
        labelToday="Selected date range"
      />,
    );

    const card = screen.getByText("Events in Selected Period").closest("div[style]");
    expect(card).toHaveClass("h-full", "min-w-0");
    expect(card).toHaveStyle({ minHeight: "148px" });
    expect(screen.getByText("Events in Selected Period")).toHaveClass(
      "min-w-0",
      "break-words",
    );
    expect(screen.getByText("Selected date range")).toHaveClass(
      "max-w-[40%]",
      "break-words",
    );
  });
});
