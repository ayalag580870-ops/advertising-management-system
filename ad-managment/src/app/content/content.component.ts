import { Component, Input, OnInit } from '@angular/core';
import { ContentAngegedInterface, ContentInterface } from './content-interface';
import { ContentService } from './content.service';
// import { InsertAreaService } from '../zServise_interface/insert-area.service';
// import { InsertAreaInterface } from '../zServise_interface/insert-area-interface';
// import { ContentService } from '../zServise_interface/content.service';
// import { ContentAngegedInterface, ContentInterface } from '../zServise_interface/content-interface';

@Component({
  selector: 'app-content',
  templateUrl: './content.component.html',
  styleUrls: ['./content.component.css']
})
export class ContentComponent implements OnInit {

  constructor(public ContentService: ContentService) {

  }
  db_content: ContentInterface[] = {} as ContentInterface[];

  db_angeged_content!: ContentAngegedInterface[];

  s: string;
  @Input() myId: number

  ngOnInit(): void {


    if (this.ContentService.getAdType != "מודעת מאורסים") {
      this.ContentService.GetContent(this.myId).subscribe(
        next => {
          this.db_content = next,
          this.ContentService.ContentInterface = next[0],
          console.log(this.db_content,':::::::::this.db_content');
          
        },
        error => { }
      )
    }
    else {
      this.ContentService.GetAngegedContent(this.myId).subscribe(
        next => { this.db_angeged_content = next, this.ContentService.ContentAngegedInterface = next[0] },
        error => { }
      )
    }



  }

}
