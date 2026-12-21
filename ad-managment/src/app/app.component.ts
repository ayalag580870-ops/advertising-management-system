import { Component, Input, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { ChargesTableService } from './charges-table.service';
import { GetParamsService } from './get-params.service';
import { Charges } from './table-charges/charges';
// import { CHARGES_FIELDS_MAP } from 'src/app/table-charges/charge-fields-map';


@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  arry:Charges[];
  str:string;
  // ליצור ברכיב המועבר
  @Input() someInput: any;
  

constructor(private route:Router, private service:ChargesTableService,private srv:GetParamsService){
  
 
    // this.srv.GetPerams().subscribe(value =>
    // {this.str=value.perams},
    // Error=>{console.log("hi oops...")});

    // this.s.PostMethodPayments().subscribe(value =>
    //   {this.str=value.peram},
    //   Error=>{console.log("hi oops...")});
}

  ngOnInit(): void {
    // this.service.GetAdView().subscribe(value =>
    //   {this.arry=value},
    //    Error=>{alert("oops...")});
  }
 
}



