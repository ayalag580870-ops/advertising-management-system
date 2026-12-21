import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class OuterApiService {

  constructor(private httpGet:HttpClient) { }
  getCityes()
  {
    return this.httpGet.get<any>(`http://data.gov.il/api/3/action/datastore_search?resource_id=5c78e9fa-c2e2-4771-93ff-7f400a12f7ba`)
  }


  getStreets(cityName:string)
  {
    const encodedCityName = encodeURIComponent(cityName);
    return this.httpGet.get<any>(`http://data.gov.il/api/3/action/datastore_search?resource_id=a7296d1a-f8c9-4b70-96c2-6ebb4352f8e3&q=${encodedCityName}`)
    
  }

}
