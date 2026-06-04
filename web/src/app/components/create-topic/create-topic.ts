import { HttpClient } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { form, FormField, FormRoot } from '@angular/forms/signals';
import { Router } from '@angular/router';
import { lastValueFrom, Observable } from 'rxjs';

@Component({
  selector: 'app-create-topic',
  imports: [FormField, FormRoot],
  templateUrl: './create-topic.html',
  styleUrl: './create-topic.css',
})
export class CreateTopic {
  private http = inject(HttpClient);
  private router = inject(Router);

  topicModel = signal<TopicModel>({
    title: "",
    content: ""
  });

  topicForm = form(this.topicModel, { submission: {
    action: async (field) => {
      this.saveTopic(field().value())
        .subscribe(_ => this.router.navigateByUrl("/"));
    },
  }});

  saveTopic(topic: TopicModel): Observable<void>{
    return this.http.post<void>(
      "http://localhost:5165/topics", 
      { title: topic.title, content: topic.content }, 
      { withCredentials: true }
    )
  }
}

interface TopicModel {
  title: string;
  content: string;
}