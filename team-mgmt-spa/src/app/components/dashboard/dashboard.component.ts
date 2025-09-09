import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { jwtDecode } from 'jwt-decode';
import { TokenService } from '../../services/token.service';

type Role = 'PLAYER' | 'COACH' | 'ADMIN';

interface Card {
  id: string;
  title: string;
  subtitle?: string;
  description?: string;
  meta?: string;
  icon?: string;
  route?: string;
  roles: Role[];
  enabled?: boolean;
}

interface QuickAction {
  label: string;
  route: string;
  roles: Role[];
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {
  user?: { username: string; roles: string[] };

  // role flags (still available if you rely on them elsewhere)
  isAuthenticated = false;
  isPlayer = false;
  isCoach = false;
  isAdmin = false;

  kpi = {
    activeTeams: 3,
    pendingRequests: 2,
    upcomingMatches: 1,
    healthChecksToday: 4
  };

  cards: Card[] = [];
  quickActions: QuickAction[] = [];

  constructor(private tokens: TokenService, private router: Router) {}

  ngOnInit() {
    const token = this.tokens.getAccessToken();
    const rolesFromToken = this.tokens.getRoles(); // whatever your TokenService returns
    console.log('DBG: raw token:', token ? '[present]' : '[absent]');
    console.log('DBG: rolesFromToken (raw):', rolesFromToken);

    const normalizedRoles = this.normalizeRoles(rolesFromToken);
    console.log('DBG: normalizedRoles:', normalizedRoles);

    // Set user and flags
    if (token) {
      const decoded: any = jwtDecode(token);
      this.user = {
        username:
          decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] ??
          decoded['unique_name'] ??
          decoded['sub'] ??
          decoded['email'] ??
          '',
        roles: normalizedRoles
      };
      this.isAuthenticated = true;
    } else {
      this.user = { username: '', roles: normalizedRoles };
      this.isAuthenticated = false;
    }

    this.setRoleFlagsFromRoles(normalizedRoles);

    // build UI lists AFTER roles are known
    this.buildCards();
    this.buildQuickActions();

    console.log('DBG: quickActions visible:', this.quickActions.map(a => a.label));
    console.log('DBG: cards enabled:', this.cards.filter(c => c.enabled).map(c => c.id));
  }

  /* ---------- robust normalization ---------- */
  /**
   * Accepts:
   * - undefined/null -> []
   * - string[] -> ['PLAYER', 'COACH']
   * - comma-separated string -> ['PLAYER','COACH']
   * - single role string -> ['PLAYER']
   * It also strips common prefixes like ROLE_ and trims + uppercases.
   */
  private normalizeRoles(roles: string | string[] | undefined | null): string[] {
    if (roles == null) return [];

    let items: string[] = [];

    if (Array.isArray(roles)) {
      items = roles.map(r => String(r));
    } else {
      // single string: could be comma separated or space separated
      const raw = String(roles);
      // try CSV fallback
      if (raw.includes(',')) {
        items = raw.split(',').map(s => s);
      } else if (raw.includes(' ')) {
        // sometimes space separated
        items = raw.split(' ').map(s => s);
      } else {
        items = [raw];
      }
    }

    // normalize each: remove ROLE_ prefix if present, uppercase, trim
    return items
      .map(s => s ?? '')
      .map(s => s.trim().toUpperCase())
      .map(s => s.startsWith('ROLE_') ? s.replace(/^ROLE_/, '') : s)
      .filter(s => s.length > 0);
  }

  /* ---------- helper for checks (tolerant) ---------- */
  /**
   * Returns true if the user has the requested role.
   * Accepts role like 'PLAYER' and will match against normalized user roles.
   */
  private hasRole(role: Role): boolean {
    const r = role.toUpperCase();
    return !!this.user?.roles.some(ur => ur.toUpperCase() === r);
  }

  private buildCards() {
    const list: Card[] = [
      { id: 'my-teams', title: 'My Teams', subtitle: 'View teams you belong to', description: 'Open your personal teams, rosters and contact details.', meta: 'Teams & roster', icon: 'bi-people', route: '/player/teams', roles: ['PLAYER', 'COACH'] },
      { id: 'health-check', title: 'Health Check', subtitle: 'Daily player health inputs', description: 'Fill or view daily health checks and past reports.', meta: 'Daily check', icon: 'bi-heart-pulse', route: '/health-check', roles: ['PLAYER'] },
      { id: 'schedule', title: 'Schedule', subtitle: 'Team schedule & matches', description: 'See upcoming matches, training sessions and timings.', meta: 'Calendar', icon: 'bi-calendar-event', route: '/coach/schedule', roles: ['COACH'] },
      { id: 'join-requests', title: 'Join Requests', subtitle: 'Pending membership requests', description: 'Review and approve join requests from players.', meta: 'Admin area', icon: 'bi-person-plus', route: '/admin/requests', roles: ['ADMIN'] },
      { id: 'manage-players', title: 'Manage Players', subtitle: 'CRUD players', description: 'Create, update or remove player profiles & details.', meta: 'Players', icon: 'bi-person-lines-fill', route: '/admin/players', roles: ['ADMIN'] },
      { id: 'manage-games', title: 'Manage Games', subtitle: 'Configure games & rules', description: 'Add or edit games, categories, and match rules.', meta: 'Games', icon: 'bi-trophy', route: '/admin/games', roles: ['ADMIN'] }
    ];

    this.cards = list.map(c => {
      const allowed = c.roles.some(r => this.hasRole(r));
      return { ...c, enabled: allowed };
    });
  }

  private buildQuickActions() {
    const all: QuickAction[] = [
      { label: 'My Teams', route: '/player/teams', roles: ['PLAYER'] },
      { label: 'Health Check', route: '/health-check', roles: ['PLAYER'] },
      { label: 'Schedule', route: '/coach/schedule', roles: ['COACH'] },
      { label: 'Join Requests', route: '/admin/requests', roles: ['ADMIN'] },
      { label: 'Manage Players', route: '/admin/players', roles: ['ADMIN'] }
    ];

    // keep the order but filter by allowed roles using hasRole()
    this.quickActions = all.filter(a => a.roles.some(r => this.hasRole(r)));
  }

  navigate(to: string) {
    this.router.navigate([to]);
  }

  onCardClick(card: Card) {
    if (!card.enabled) return;
    if (card.route) {
      this.router.navigate([card.route]);
    } else {
      console.warn('No route defined for card', card.id);
    }
  }

  private setRoleFlagsFromRoles(roles: string[]) {
    this.isPlayer = roles.includes('PLAYER');
    this.isCoach = roles.includes('COACH');
    this.isAdmin = roles.includes('ADMIN');
  }
}
