import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs/internal/Observable';

@Injectable({
  providedIn: 'root'
})
export class DeleteADService {

  constructor(private httpPut:HttpClient) 
  { 
  }
  CancelTransaction(publicationDateId:number,newStatus:number):Observable<any>{
    return this.httpPut.put(`http://localhost:5140/api/My/UpdateStatusFor_cancelled/${publicationDateId}`,{newStatus: newStatus});
    }
}
