import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs/internal/Observable';
import { Charges } from './table-charges/charges';

@Injectable({
  providedIn: 'root'
})
export class ChargesTableService {

  // private Url='http://localhost:5140/'
  constructor(private http: HttpClient) { }


  // GetadView(): Observable<Charges[]> {
  // return this.http.get<Charges[]>(`${this.Url}/api/My/GetAdView`)
  // }
GetAdView(): Observable<Charges[]> {
  return this.http.get<Charges[]>("http://localhost:5140/api/My/GetAdView")
  }

}

