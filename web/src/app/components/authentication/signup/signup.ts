import { HttpClient } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-signup',
  imports: [FormsModule],
  templateUrl: './signup.html',
  styleUrl: './signup.css',
})
export class Signup {
  private httpClient = inject(HttpClient);
  username = "";
  password = "";
  onSubmit(){
    const response = this.httpClient
      .post("http://localhost:5165/auth/register", { 'Username': this.username, 'Password': this.password})
      .subscribe();
  }
}
