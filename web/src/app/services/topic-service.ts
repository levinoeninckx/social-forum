import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Topic } from '../types/topic';

@Injectable({
  providedIn: 'root',
})
export class TopicService {
  http = inject(HttpClient);
  private readonly baseUrl = "http://localhost:5165/topics";

  public getTopicById(topicId: string): Observable<Topic> {
    return this.http.get<Topic>(this.baseUrl+"/"+topicId);
  }
  public createPost(topicId: string, content: string): Observable<void> {
    return this.http.post<void>(this.baseUrl+"/"+topicId+"/posts", {content: content});
  }
}
