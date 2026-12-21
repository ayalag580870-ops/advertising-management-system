import { Component, Input, OnInit } from '@angular/core';
import { DetilesCollection } from '../collection-table/detiles-collection';
import { InnerCollectionDetilesService } from '../inner-collection-detiles.service';

@Component({
  selector: 'inner-collection',
  templateUrl: './inner-collection.component.html',
  styleUrls: ['./inner-collection.component.css']
})
export class InnerCollectionComponent implements OnInit{

constructor(private getDetilesCollectionView:InnerCollectionDetilesService )
{
}
DETAILES_COLLECTION_DATA_ARRAY:DetilesCollection[]=[];
@Input() customerId:number;

  ngOnInit(): void {
this.getDetilesCollectionView.GetDetilesCollectionView(this.customerId).subscribe(value =>
  {this.DETAILES_COLLECTION_DATA_ARRAY=value; 
    console.log("innerCollectionView_Success")
    console.log(this.DETAILES_COLLECTION_DATA_ARRAY)
 },
  Error=>{alert("innerCollectionView_Faild");}
  );


  }






}

