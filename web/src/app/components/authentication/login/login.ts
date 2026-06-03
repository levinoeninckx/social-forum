import { HttpClient } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  username = "";
  password = "";

  private http = inject(HttpClient);

  onSubmit(){
    var response = this.http.post("http://localhost:5165/auth/login", { 'Username': this.username, 'Password': this.password}, { withCredentials: false })
      .subscribe();
  }
}
