import { act, cleanup, fireEvent, render, screen, waitFor } from "@testing-library/react";
import toast from "react-hot-toast";
import { afterEach, beforeAll, describe, expect, it } from "vitest";
import AppToaster from "../AppToaster";

const ENGLISH_SUCCESS = "Signed in successfully.";
const ARABIC_SUCCESS = "تم تسجيل الدخول بنجاح.";
const ENGLISH_ERROR = "Sign-in failed. Please try again.";
const ARABIC_ERROR = "فشل تسجيل الدخول. يرجى المحاولة مرة أخرى.";
const MIXED_TEXT = "تم حفظ Order #123 بنجاح.";

async function renderToast(message, variant = "success") {
  render(<AppToaster />);

  await act(async () => {
    toast[variant](message);
  });

  const messageElement = await screen.findByText(message);
  return {
    messageElement,
    card: messageElement.closest('[role="status"]'),
  };
}

function expectContentDirection(messageElement) {
  expect(messageElement).toHaveAttribute("dir", "auto");
  expect(messageElement).toHaveClass("text-start");
  expect(messageElement).not.toHaveClass("text-right");
}

function expectLayoutPreserved(card, messageElement) {
  // The card keeps its fixed RTL layout: icon on the start side, close button on the end side.
  expect(card).toHaveAttribute("dir", "rtl");
  expect(card).toHaveClass("flex", "items-start", "gap-2.5", "w-[min(92vw,26rem)]");
  expect(card.children).toHaveLength(3);
  expect(card.children[0].tagName).toBe("svg");
  expect(card.children[1]).toBe(messageElement);
  expect(card.children[2]).toHaveAttribute("aria-label", "Dismiss notification");
}

beforeAll(() => {
  if (!window.matchMedia) {
    window.matchMedia = () => ({
      matches: false,
      addListener() {},
      removeListener() {},
      addEventListener() {},
      removeEventListener() {},
      dispatchEvent: () => false,
    });
  }
});

afterEach(() => {
  toast.remove();
  cleanup();
});

describe("AppToaster direction", () => {
  it("renders an English success message with automatic text direction", async () => {
    const { messageElement, card } = await renderToast(ENGLISH_SUCCESS, "success");

    expectContentDirection(messageElement);
    expectLayoutPreserved(card, messageElement);
    expect(card).toHaveClass("bg-status-success-bg");
  });

  it("renders an Arabic success message with automatic text direction", async () => {
    const { messageElement, card } = await renderToast(ARABIC_SUCCESS, "success");

    expectContentDirection(messageElement);
    expectLayoutPreserved(card, messageElement);
    expect(card).toHaveClass("bg-status-success-bg");
  });

  it("renders an English error message with automatic text direction", async () => {
    const { messageElement, card } = await renderToast(ENGLISH_ERROR, "error");

    expectContentDirection(messageElement);
    expectLayoutPreserved(card, messageElement);
    expect(card).toHaveClass("bg-status-danger-bg");
  });

  it("renders an Arabic error message with automatic text direction", async () => {
    const { messageElement, card } = await renderToast(ARABIC_ERROR, "error");

    expectContentDirection(messageElement);
    expectLayoutPreserved(card, messageElement);
    expect(card).toHaveClass("bg-status-danger-bg");
  });

  it("keeps mixed Arabic/English text, numbers, and punctuation intact", async () => {
    const { messageElement } = await renderToast(MIXED_TEXT);

    expectContentDirection(messageElement);
    expect(messageElement).toHaveTextContent(MIXED_TEXT);
    expect(messageElement).toHaveTextContent("#123");
  });

  it("preserves the responsive width classes and dismiss behavior", async () => {
    const { card } = await renderToast("Dismiss check");

    expect(card).toHaveClass("w-[min(92vw,26rem)]", "rounded-xl", "shadow-lg", "transition-all");

    fireEvent.click(screen.getByRole("button", { name: "Dismiss notification" }));

    await waitFor(
      () => {
        expect(screen.queryByText("Dismiss check")).not.toBeInTheDocument();
      },
      { timeout: 3000 },
    );
  });
});
