import { Component, OnInit, ViewChild } from '@angular/core';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { animate, state, style, transition, trigger } from '@angular/animations';
import { Charges } from './charges';
import { ChargesTableService } from '../charges-table.service';
import { ChangeStatusService } from '../change-status.service';
import { Router } from '@angular/router';
import { switchMap } from 'rxjs/operators';
import { DeleteADService } from '../delete-ad.service';
import { AddChargeService } from '../add-charge.service';


@Component({
  selector: 'table-charges',
  styleUrls: ['./table-charges.component.css'],
  templateUrl: './table-charges.component.html',
  animations: [
    trigger('detailExpand', [
      state('collapsed', style({ height: '0px', minHeight: '0' })),
      state('expanded', style({ height: '*' })),
      transition('expanded <=> collapsed', animate('225ms cubic-bezier(0.4, 0.0, 0.2, 1)')),
    ]),
  ],

})
export class TableChargesComponent implements OnInit {
  dataSource: MatTableDataSource<Charges> = new MatTableDataSource();
  fieldsMap: { [key: string]: string };
  columnsToDisplay : string[];
  columnsToDisplayWithExpand: string[];
  ELEMENT_DATA: Charges[] = [];
  data: any = {};
  expandedItem: Charges | null = null;
  itemId:number|null=null
  editedPrice:number

  @ViewChild(MatSort) sort!: MatSort;
  @ViewChild(MatPaginator) paginator!: MatPaginator;

  constructor(private route:Router, private getAdView: ChargesTableService,private changeStatus:ChangeStatusService, private cancelTransaction:DeleteADService,private add_Charge:AddChargeService) {
    this.fieldsMap = CHARGES_FIELDS_MAP;
    this.columnsToDisplay = Object.keys(this.fieldsMap);
    this.columnsToDisplayWithExpand = [...this.columnsToDisplay, 'expand'];
  }

  ngOnInit(): void {
     this.getAdView.GetAdView().subscribe(value =>
     {this.ELEMENT_DATA=value; 
      this.ELEMENT_DATA = value.filter((item:Charges) => item != null);
      this.dataSource.data = this.ELEMENT_DATA;
    },
     Error=>{alert("adView_Faild");}
     );
    
  }

  ngAfterViewInit() {
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
  }
 
  applyColumnFilter(column: string, event: Event) {
    const inputElement = event.target as HTMLInputElement;
    const filterValue = inputElement.value.toLowerCase();

    this.dataSource.filterPredicate = (data: Charges, filter: string) => {
      const valueToSearch = (data[column]?.toString().toLowerCase() || '').trim();
      // const valueToSearch = data[column] !== null && data[column] !== undefined
      //   ? data[column].toString().toLowerCase()
      //   : '';
      return valueToSearch.includes(filter);
    };
    this.dataSource.filter = filterValue;

    if (this.dataSource.paginator) {
      this.dataSource.paginator.firstPage();
    }
  }

  stopPropagationForFilter(event: Event) {
    event.stopPropagation();
  }
  
  stopPropagationForSort(event: Event) {
    event.stopPropagation();
  }

  toggleRow(item: Charges) {
    this.expandedItem = this.expandedItem === item ? null : item;
  }
  
  
  applySorting(column: string) {
  this.dataSource.sort?.sort({ id: column, start: 'asc', disableClear: false });
}

ChangeStatus(publicationDateId:number) {
  this.changeStatus.ChangeStatus(publicationDateId, 8).pipe(
    switchMap(() => this.getAdView.GetAdView())
  ).subscribe(
    value => {
      console.log("changeStatus_Success");
      this.ELEMENT_DATA = value.filter((item: Charges) => item != null);
      this.dataSource.data = this.ELEMENT_DATA;
    },
    error => {
      alert("changeStatus_Faild");
    }
  );
  }

  AddCharge(item:Charges,editedPrice:number)
  {
    return this.add_Charge.addCharge(item,editedPrice).subscribe(value=>{console.log("addCharge_Success")},
    error=>{alert("addCharge_Faild")})
  }

 StatementPriceField(publicationDateId:number):void
 {
  this.itemId=(this.itemId===publicationDateId)?null:publicationDateId
 }


SaveEditPrice(publicationDateId:number,editedPrice:number)
{
  const index=this.ELEMENT_DATA.findIndex(item=>item.publicationDateId===publicationDateId);
  if(index!==-1)
  {
    this.ELEMENT_DATA[index].price=editedPrice;
    this.dataSource.data=[...this.ELEMENT_DATA];
  }
this.itemId=null
 }

  CancelTransaction(publicationDateId:number)
  {
  this.cancelTransaction.CancelTransaction(publicationDateId,10).subscribe(
    value=>{
      console.log("cancelTransaction_Success")
      this.ngOnInit();
    },
  error=>
  {
    alert("cancelTransaction_Faild")
  }
  )
  }


  getFieldLabel(field: string): string {
    return this.fieldsMap[field] || field;
  }

}
export const CHARGES_FIELDS_MAP: { [key: string]: string } = {
  adId: 'קוד מודעה',
  publicationDate: 'תאריך פרסום',
  sizeAndLocation: 'גודל ומיקום',
  price: 'מחיר',
  customerName: 'שם לקוח',
  contactDetails: 'פרטי יצירת קשר'
};

