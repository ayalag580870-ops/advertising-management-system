import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { DetilesCollection } from './collection-table/detiles-collection';

@Injectable({
  providedIn: 'root'
})
export class InnerCollectionDetilesService {

  constructor(private httpGet:HttpClient) {
   }

   GetDetilesCollectionView(customerId:number):Observable<DetilesCollection[]> {
    return this.httpGet.get<DetilesCollection[]>(`http://localhost:5140/api/My/GetDetilesCollectionView?customerId=${customerId}`)
    }


}
