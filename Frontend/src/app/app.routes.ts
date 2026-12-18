import { Routes } from '@angular/router';
import { MainPageComponent } from './components/main-page/main-page.component';
import { UserListComponent } from './components/users/user-list/user-list.component';

export const routes: Routes = [
    {
        path: '',
        component: MainPageComponent
    },
    {
        path: 'users',
        component: UserListComponent
    }
];
