import { Component } from '@angular/core';
import * as XLSX from 'xlsx';
type AOA = any[][];
import { CustomerCreditService } from '../customers/customer-credit.service';
import { CustomerCredit } from '../customers/interface-customer-credit';

@Component({
  selector: 'app-customer-credit',
  templateUrl: './customer-credit.component.html',
  styleUrls: ['./customer-credit.component.css']
})
export class CustomerCreditComponent {
constructor(private customerCredit:CustomerCreditService){}
  data: AOA = [];
  CustomerCreditData: CustomerCredit[] = []; 
  // אולי אפשר לבטל
  fileName: string = 'SheetJS.xlsx';

  onFileChange(evt: any) {
    /* wire up file reader */
    const target: DataTransfer = <DataTransfer>(evt.target);
    if (target.files.length !== 1) throw new Error('Cannot use multiple files');
    const reader: FileReader = new FileReader();
    reader.onload = (e: any) => {
      /* read workbook */
      const bstr: string = e.target.result;
      const wb: XLSX.WorkBook = XLSX.read(bstr, { type: 'binary' });

      /* grab first sheet */
      const wsname: string = wb.SheetNames[0];
      const ws: XLSX.WorkSheet = wb.Sheets[wsname];

      /* save data */
      this.data = <AOA>(XLSX.utils.sheet_to_json(ws, { header: 1 }));
      console.log("loadCustomerCredit_Succsess")

      this.CustomerCreditData = this.data.map(row => {
        return {
          customerId: row[0],
          sumCreditCard: row[1]
        } as CustomerCredit;
      });

      console.log(this.CustomerCreditData);

      this.customerCredit.LoadCustomerCredit(this.CustomerCreditData).subscribe({
        // next: x => alert(x),
        
        error: err => alert(err +"LoadCustomerCredit Faild  ")
      });
    };
    reader.readAsBinaryString(target.files[0]);
  }

}




