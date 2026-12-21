import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import {Observable} from  'rxjs';
import { CustomerCredit } from './interface-customer-credit';

@Injectable({
  providedIn: 'root'
})
export class CustomerCreditService {

  constructor(private httpPost:HttpClient) { }
  LoadCustomerCredit(customer_Credit_Data:CustomerCredit[]):Observable<void>
  {
    const headers = new HttpHeaders({
      'Content-Type': 'application/json'
    });
    return this.httpPost.post<void>(`http://localhost:5140/api/My/LoadCustomerCredit`,customer_Credit_Data,{ headers: headers })
  }  
  
}
