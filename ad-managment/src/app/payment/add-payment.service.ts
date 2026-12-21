import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AddPaymentService {

  constructor(private httpPost:HttpClient) { }
  AddPaymentMethud(customerId:number,debitAmount:Number,paymentMethod:number,details:string,userId:number):Observable<void>
{
  return this.httpPost.post<void>(`http://localhost:5140/api/My/AddPaymentMethud${customerId}/${debitAmount}/${paymentMethod}/${details}/${userId}`,"")

}
}