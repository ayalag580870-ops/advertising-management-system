import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class UpdatePriceService {

  constructor(private httpPut:HttpClient) { }


UpdatePrice(publicationDateId: number, price: number):Observable<any>{
  return this.httpPut.put(`http://localhost:5140/api/My/ChangeStatusfor_Awaiting_payment`, { publicationDateId, price })
}

}
  



