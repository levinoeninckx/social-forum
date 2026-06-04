import { Routes } from '@angular/router';
import { Login } from './components/authentication/login/login';
import { Signup } from './components/authentication/signup/signup';
import { Home } from './components/home/home';
import { TopicDetails } from './components/topics/topic-details/topic-details';
import { authGuard } from './guards/auth-guard';
import { CreateTopic } from './components/create-topic/create-topic';

export const routes: Routes = [
    {
        path: "topic/create",
        component: CreateTopic,
        canActivate: [authGuard]
    },
    {
        path: "",
        component: Home,
        canActivate: [authGuard]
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
        component: TopicDetails,
        canActivate: [authGuard]
    }
];

