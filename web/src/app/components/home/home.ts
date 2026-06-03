import { HttpClient } from '@angular/common/http';
import { Component, inject, OnDestroy, OnInit, signal } from '@angular/core';

@Component({
  selector: 'app-home',
  imports: [],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home implements OnInit {
  ngOnInit(): void {
    const sub = this.http.get<Topic[]>("http://localhost:5165/topics")
      .subscribe(res => {
        console.log(res);
        this.topics.set(res);
      });
  }

  topics = signal([] as Topic[]);
  private http = inject(HttpClient);
}


type Topic = {
  id: string;
  title: string;
  userId: string;
  user: User;
  isArchived: boolean;
}

type User = {
  id: string;
  username: string;
}