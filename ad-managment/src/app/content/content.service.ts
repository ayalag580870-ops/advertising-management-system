import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ContentAngegedInterface, ContentInterface } from './content-interface';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ContentService {

  ContentInterface:ContentInterface={}as ContentInterface;
  ContentAngegedInterface:ContentAngegedInterface={}as ContentAngegedInterface;

  content:string;




getID:number;

getAdType:string;

  constructor(private http:HttpClient) { }

  GetContent(id:number):Observable<ContentInterface[]>{
    return this.http.get<ContentInterface[]>(`${'http://localhost:5140/api/My/GetContent/'}${id}`);
  }
  GetAngegedContent(id:number):Observable<ContentAngegedInterface[]>{
    return this.http.get<ContentAngegedInterface[]>(`${'http://localhost:5140/api/My/GetAngegedContent/'}${id}`);
  }

  
}
