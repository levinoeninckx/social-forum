import { Routes } from '@angular/router';
import { Login } from './components/authentication/login/login';
import { Signup } from './components/authentication/signup/signup';
import { Home } from './components/home/home';
import { TopicDetails } from './components/topics/topic-details/topic-details';

export const routes: Routes = [
    {
        path: "",
        component: Home
    },
    {
        path: "login",
        component: Login
    },
    {
        path: "register",
        component: Signup
    },
    {
        path: "topic/:id",
        component: TopicDetails
    }
];

