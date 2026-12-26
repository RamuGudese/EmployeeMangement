import { Routes } from '@angular/router';
import { Header } from './pages/private/header/header';
import { Dashboard } from './pages/private/dashboard/dashboard';
import { Login } from './pages/public/login/login';
import { Department } from './pages/private/department/department';
import { Designation } from './pages/private/designation/designation';
import { EmployeeForm } from './pages/private/employee-form/employee-form';
import { EmployeeList } from './pages/private/employee-list/employee-list';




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
    path :'',
    component: Header,
    children: [
      {
        path: 'dashboard',
        component: Dashboard
      },
      {
        path: 'department',
        component: Department
      },
      {
        path:'designation' ,
        component: Designation
      },
      {
        path:'employee-form',
        component: EmployeeForm
      },
      {
        path: 'employee-list',
        component: EmployeeList
      },


    ]
}





];
