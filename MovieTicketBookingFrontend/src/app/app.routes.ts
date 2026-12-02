import { Routes } from '@angular/router';

import { Login } from './features/auth/login/login';
import { Register } from './features/auth/register/register';
import { Dashboard } from './features/dashboard/dashboard/dashboard';
import { MovieList } from './features/movies/movie-list/movie-list';
import { ShowList } from './features/shows/show-list/show-list';

import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [

  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },

  {
    path: 'login',
    component: Login
  },

  {
    path: 'register',
    component: Register
  },

  {
    path: 'dashboard',
    component: Dashboard,
    canActivate: [authGuard]
  },

  {
    path: 'movies',
    component: MovieList,
    canActivate: [authGuard]
  },

  {
    path: 'movies/:movieId/shows',
    component: ShowList,
    canActivate: [authGuard]
  },

  {
    path: '**',
    redirectTo: 'login'
  }

];