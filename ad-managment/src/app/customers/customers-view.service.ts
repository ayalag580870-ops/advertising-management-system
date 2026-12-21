import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { Customers } from './interface-customers';

@Injectable({
  providedIn: 'root'
})
export class CustomersViewService {

  constructor(private httpGet:HttpClient) { }

  GetCustomersView(): Observable<Customers[]> {
    return this.httpGet.get<Customers[]>("http://localhost:5140/api/My/CustomersView")
 }

}

