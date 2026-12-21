import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class MeanCommunService {

constructor(private httpGet:HttpClient) { }

GetMeansCommu(): Observable<string[]> {
 return this.httpGet.get<string[]>("")
}

}
