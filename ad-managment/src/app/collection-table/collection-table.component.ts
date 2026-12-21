
import { Component,OnInit} from '@angular/core';
import { animate, state, style, transition, trigger } from '@angular/animations';
import { OuterCollection} from './outer-interface-for-collection';
import { MatTableDataSource } from '@angular/material/table';
import { OuterCollectionViewService } from './outer-collection-view.service';
import { DetilesCollection } from './detiles-collection';
import { MatDialog} from '@angular/material/dialog';
import { PaymentComponent } from '../payment/payment.component';

@Component({
  selector: 'collection-table',
  styleUrls: ['./collection-table.component.css'],
  templateUrl: './collection-table.component.html',
  animations: [
    trigger('detailExpand', [
      state('collapsed', style({ height: '0px', minHeight: '0' })),
      state('expanded', style({ height: '*' })),
      transition('expanded <=> collapsed', animate('225ms cubic-bezier(0.4, 0.0, 0.2, 1)')),
    ]),
  ],
})


export class CollectionTableComponent implements OnInit {
  dataSource: MatTableDataSource<OuterCollection> = new MatTableDataSource();
  fieldsMap: { [key: string]: string };
  columnsToDisplay : string[];
  columnsToDisplayWithExpand: string[];
  OUTER_COLLECTION_DATA: OuterCollection[] = [];

  data: any = {};
  // משתנה עבור עריכה לתשלום חלקי שכל הקלטים מקושרים אליו ב ngmodel

  expandedCollection: DetilesCollection | null = null;
constructor(private getOuteCollectionView:OuterCollectionViewService,public paymentDialog:MatDialog )
{
  this.fieldsMap = OUTER_COLLECTION_FIELDS_MAP;
  this.columnsToDisplay = Object.keys(this.fieldsMap);
  this.columnsToDisplayWithExpand = [...this.columnsToDisplay, 'expand'];
}   

ngOnInit(): void {
  this.getOuteCollectionView.GetOuterCollectionView().subscribe(value =>
  {this.OUTER_COLLECTION_DATA=value; 
   this.OUTER_COLLECTION_DATA = value.filter((collectionForCustomer: OuterCollection) => collectionForCustomer != null);
   this.dataSource.data = this.OUTER_COLLECTION_DATA;
   console.log("outerCollectionView_Succsess")
   console.log(this.OUTER_COLLECTION_DATA)
 },
  Error=>{alert("outerCollectionView_Faild");}
  );
}



  Paying(sum:number,customerId:number,creditCardBalance:number){
    const dialogRef = this.paymentDialog.open(PaymentComponent,{data:{sum:sum,customerId:customerId,creditCardBalance:creditCardBalance}});
    // dialogRef.afterClosed().subscribe(result => {
    //   console.log(`Dialog result: ${result}`);
    // });
  
  }

  getFieldLabel(field: string): string {
    return this.fieldsMap[field] || field;
  }

  // setData(newData: OuterCollection[]): void {
  //   this.dataSource.data = newData;
  // }


}

export const OUTER_COLLECTION_FIELDS_MAP: { [key: string]: string } = {
  billingDate: 'תאריך',
  sum: 'סכום ',
  customerName: 'שם לקוח',
  contactDetails: 'פרטי יצירת קשר'
};




