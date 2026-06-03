import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit, signal, WritableSignal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Topic } from '../../../types/topic';

@Component({
  selector: 'app-topic-details',
  imports: [],
  templateUrl: './topic-details.html',
  styleUrl: './topic-details.css',
})
export class TopicDetails implements OnInit {
  private route = inject(ActivatedRoute);
  private http = inject(HttpClient);
  topicId = "";
  public topic = signal({} as Topic);
  constructor(){
    this.topicId = String(this.route.snapshot.params['id']);
  }

  ngOnInit(): void {
    const sub = this.http.get<Topic>("http://localhost:5165/topics/"+this.topicId, { withCredentials: true })
      .subscribe(res => this.topic?.set(res));
  }
}