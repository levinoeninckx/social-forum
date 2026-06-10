import { Component, inject, OnInit, signal, WritableSignal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Topic } from '../../../types/topic';
import { form } from '@angular/forms/signals';
import { TopicService } from '../../../services/topic-service';

@Component({
  selector: 'app-topic-details',
  imports: [],
templateUrl: './topic-details.html',
  styleUrl: './topic-details.css',
})
export class TopicDetails implements OnInit {
  private route = inject(ActivatedRoute);
  private topicService = inject(TopicService);
  topicId = "";
  public topic = signal({} as Topic);
  postForm = form(signal<string>(""));

  constructor(){
    this.topicId = String(this.route.snapshot.params['id']);
  }

  ngOnInit(): void {
    this.topicService.getTopicById(this.topicId)
      .subscribe(res => this.topic?.set(res));
  }
}