import { Routes } from '@angular/router';
import { authGuard, roleGuard } from './core/auth.guard';
import { RestaurantList } from './pages/restaurant-list/restaurant-list';
import { RestaurantDetail } from './pages/restaurant-detail/restaurant-detail';
import { RestaurantForm } from './pages/restaurant-form/restaurant-form';
import { Login } from './pages/login/login';
import { Register } from './pages/register/register';
import { Profile } from './pages/profile/profile';
import { Roles } from './pages/roles/roles';

export const routes: Routes = [
  { path: '', component: RestaurantList },
  { path: 'login', component: Login },
  { path: 'register', component: Register },
  { path: 'profile', component: Profile, canActivate: [authGuard] },
  { path: 'roles', component: Roles, canActivate: [roleGuard(['Admin', 'Owner'])] },
  { path: 'restaurants/new', component: RestaurantForm, canActivate: [roleGuard(['Owner'])] },
  { path: 'restaurants/:id/edit', component: RestaurantForm, canActivate: [authGuard] },
  { path: 'restaurants/:id', component: RestaurantDetail, canActivate: [authGuard] },
  { path: '**', redirectTo: '' }
];
