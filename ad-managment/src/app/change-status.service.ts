import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs/internal/Observable';


@Injectable({
  providedIn: 'root'
})
export class ChangeStatusService {

  constructor(private httpPut:HttpClient) 
  { 
  }
  ChangeStatus(publicationDateId:number,newStatus:number):Observable<any>{
    return this.httpPut.put(`http://localhost:5140/api/My/ChangeStatusfor_Awaiting_payment/${publicationDateId}`, { newStatus: newStatus });
    }
}
