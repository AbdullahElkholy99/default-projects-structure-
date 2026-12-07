import { Component } from "react";

export default class RouteBoundary extends Component {
  constructor(props) {
    super(props);
    this.state = { hasError: false, error: null };
  }

  static getDerivedStateFromError(error) {
    return { hasError: true, error };
  }

  componentDidCatch() {
    // Intentionally swallowed: UI fallback is rendered below.
  }

  handleRetry = () => {
    this.setState({ hasError: false, error: null });
    if (typeof this.props.onRetry === "function") {
      this.props.onRetry();
    }
  };

  render() {
    if (this.state.hasError) {
      return (
        <div className="flex min-h-[40vh] flex-col items-center justify-center gap-3 p-6 text-center">
          <h2 className="text-lg font-semibold text-text-main">Something went wrong</h2>
          <p className="max-w-md text-sm text-text-muted">
            This page could not be loaded. Please try again.
          </p>
          <button
            type="button"
            onClick={this.handleRetry}
            className="rounded-lg bg-primary px-4 py-2 text-sm font-semibold text-on-primary"
          >
            Retry
          </button>
        </div>
      );
    }

    return this.props.children;
  }
}
