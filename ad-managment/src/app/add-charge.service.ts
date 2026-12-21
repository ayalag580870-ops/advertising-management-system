import { HttpClient, HttpHeaders} from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs/internal/Observable';
import { Charges } from './table-charges/charges';


@Injectable({
  providedIn: 'root'
})
export class AddChargeService {

  constructor(private httpPost:HttpClient) {}

addCharge(item:Charges,editedPrice:number):Observable<void>
{
  const headers = new HttpHeaders({
    'Content-Type': 'application/json'
  });
  const dataToSend = {
    ...item,  // כל מאפייני ה-item
    editedPrice: editedPrice  // המחיר הנערך
  };

return this.httpPost.post<void>(`http://localhost:5140/api/My/AddCharge`,JSON.stringify(dataToSend),{ headers: headers })
}
}


