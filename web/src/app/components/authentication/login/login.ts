import { HttpClient } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { form, FormField } from '@angular/forms/signals';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  imports: [FormField],
  templateUrl: './login.html',
  styleUrl: './login.css',
})

export class Login {
  
  loginModel = signal<LoginData>({
    username: "",
    password: ""
  });
  loginForm = form(this.loginModel);

  private http = inject(HttpClient);
  private router = inject(Router);

  onSubmit(){
    this.http.post(
        "http://localhost:5165/auth/signin", 
        { 'Username': this.loginModel().username, 'Password': this.loginModel().password}, 
        { withCredentials: true, observe: 'response' }
      )
      .subscribe(res => {
        if(res.ok){
          console.log(res);
          this.router.createUrlTree(['/']);
        }
      });
  }
}

interface LoginData {
  username: string;
  password: string;
}