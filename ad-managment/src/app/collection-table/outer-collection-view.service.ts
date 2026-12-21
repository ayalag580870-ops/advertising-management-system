import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { OuterCollection } from './outer-interface-for-collection';

@Injectable({
  providedIn: 'root'
})
export class OuterCollectionViewService {

  constructor(private httpGet: HttpClient) { }



GetOuterCollectionView(): Observable<OuterCollection[]> {
     return this.httpGet.get<OuterCollection[]>("http://localhost:5140/api/My/GetOuterCollectionView")
  }

}