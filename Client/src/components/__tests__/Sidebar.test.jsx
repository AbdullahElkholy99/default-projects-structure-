import { cleanup, render, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter, useLocation } from 'react-router-dom';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import Sidebar from '../Sidebar';

const mockLogout = vi.fn();
const mockUseAuth = vi.fn();

vi.mock('../../context/useAuth', () => ({ useAuth: () => mockUseAuth() }));
vi.mock('../../routes/navigation', () => ({
  getSidebarModel: () => ({
    primary: [{ id: 'dashboard', label: 'Dashboard', path: '/dashboard', icon: 'grid' }],
    groups: [{
      id: 'ops',
      label: 'Operations',
      icon: 'folder',
      children: [{ id: 'visits', label: 'Visits', path: '/visits' }],
    }],
  }),
}));

function LocationProbe() {
  const location = useLocation();
  return <div data-testid="location">{location.pathname}</div>;
}

function renderSidebar(collapsed = false) {
  mockUseAuth.mockReturnValue({
    isAuthenticated: true,
    role: 'Manager',
    roles: ['Manager'],
    permissions: [],
    logout: mockLogout,
  });
  return render(
    <MemoryRouter initialEntries={['/dashboard']}>
      <Sidebar collapsed={collapsed} onToggle={() => {}} />
      <LocationProbe />
    </MemoryRouter>
  );
}

describe('Sidebar sign out', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  afterEach(() => {
    cleanup();
  });

  it('renders the Sign Out button with icon and label in the bottom footer when expanded', () => {
    renderSidebar(false);

    const button = screen.getByRole('button', { name: 'Sign Out' });
    expect(button).toBeInTheDocument();
    expect(within(button).getByText('Sign Out')).toBeInTheDocument();
    expect(button.querySelector('svg')).toBeInTheDocument();
    expect(button.closest('.mr-sidebar-footer')).toBeInTheDocument();
    expect(button).not.toHaveAttribute('title');
  });

  it('shows icon only with a tooltip when collapsed', () => {
    renderSidebar(true);

    const button = screen.getByRole('button', { name: 'Sign Out' });
    expect(button).toHaveAttribute('title', 'Sign Out');
    expect(button.querySelector('.mr-item-label')).toBeNull();
    expect(button.querySelector('svg')).toBeInTheDocument();
  });

  it('calls the existing logout service and redirects to login', async () => {
    const user = userEvent.setup();
    mockLogout.mockResolvedValue(undefined);
    renderSidebar(false);

    await user.click(screen.getByRole('button', { name: 'Sign Out' }));

    expect(mockLogout).toHaveBeenCalledTimes(1);
    await waitFor(() => expect(screen.getByTestId('location')).toHaveTextContent('/login'));
  });

  it('still redirects to login when the server revoke fails', async () => {
    const user = userEvent.setup();
    mockLogout.mockRejectedValue(new Error('revoke failed'));
    renderSidebar(false);

    await user.click(screen.getByRole('button', { name: 'Sign Out' }));

    expect(mockLogout).toHaveBeenCalledTimes(1);
    await waitFor(() => expect(screen.getByTestId('location')).toHaveTextContent('/login'));
  });
});
