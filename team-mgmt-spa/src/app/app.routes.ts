import { Routes } from '@angular/router';
import { HomeComponent } from './components/home/home.component';
import { LoginComponent } from './components/login/login.component';
import { RegisterComponent } from './components/register/register.component';
import { DashboardComponent } from './components/dashboard/dashboard.component';
import { AdminGamesComponent } from './components/admin-games/admin-games.component';
import { AdminPlayersComponent } from './components/admin-players/admin-players.component';
import { CoachScheduleComponent } from './components/coach-schedule/coach-schedule.component';
import { PlayerRequestsComponent } from './components/player-requests/player-requests.component';
import { PlayerTeamsComponent } from './components/player-teams/player-teams.component';
import { NotFoundComponent } from './components/not-found/not-found.component';
import { ForbiddenComponent } from './components/forbidden/forbidden.component';
import { authGuard } from './guards/auth.guard';
import { roleGuard } from './guards/role.guard';
import { CoachTeamsComponent } from './components/coach-teams/coach-teams.component';
import { SignupComponent } from './components/signup/signup.component';
import { AdminRequestsComponent } from './components/admin-requests/admin-requests.component';
import { PlayerDashboardComponent } from './components/player-dashboard/player-dashboard.component';
import { HealthCheckComponent } from './components/health-check/health-check.component';
import { GamesListComponent } from './components/games-list/games-list.component';

export const routes: Routes = [
  { path:'', component: HomeComponent },
  { path:'login', component: LoginComponent },
  { path:'register', component: RegisterComponent },
  { path:'dashboard', component: DashboardComponent, canActivate:[authGuard] },

  // Admin pages
  { path:'admin/games', component: AdminGamesComponent, canActivate:[authGuard, roleGuard], data:{ roles:['ADMIN'] } },
  { path:'admin/players', component: AdminPlayersComponent, canActivate:[authGuard, roleGuard], data:{ roles:['ADMIN'] } },
  { path:'admin/requests', component: AdminRequestsComponent, canActivate:[authGuard, roleGuard], data:{ roles:['ADMIN'] } },
  

  // Coach pages
  { path:'coach/schedule', component: CoachScheduleComponent, canActivate:[authGuard, roleGuard], data:{ roles:['COACH'] } },
  { path:'coach/teams', component: CoachTeamsComponent, canActivate:[authGuard, roleGuard], data:{ roles:['COACH'] } },

  // Player pages
 // { path:'player/requests', component: PlayerRequestsComponent, canActivate:[authGuard, roleGuard], data:{ roles:['PLAYER','ADMIN','COACH'] } },
  { path:'player/teams', component: PlayerDashboardComponent, canActivate:[authGuard, roleGuard],data:{ roles:['PLAYER','ADMIN','COACH']}},
  
  { path:'sign-up', component: SignupComponent }, // no canActivate
  { path:'health-check', component: HealthCheckComponent },

  { path:'games-list', component: GamesListComponent },
  { path:'forbidden', component: ForbiddenComponent },
  { path:'**', component: NotFoundComponent }

  

];
