import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormArray, FormControl, FormGroup, ValidatorFn, Validators } from '@angular/forms';
import { AddCustomerService } from '../add-customer.service';
import { OuterApiService } from './outer-api';
import { map, Observable, of, startWith } from 'rxjs';
import { NewCustomerDetiles } from '../new-customer-detiles-interface';
import { MatSelectChange } from '@angular/material/select';
import { MeanCommunService } from 'src/app/mean-commun.service';
import { KeyValue } from '@angular/common';

@Component({
  selector: 'app-dialog-add-customer',
  templateUrl: './dialog-add-customer.component.html',
  styleUrls: ['./dialog-add-customer.component.css']
})
export class DialogAddCustomerComponent implements OnInit {

  types: KeyValue<number, string>[] = [{ key: 1, value: 'מייל' }, { key: 2, value: 'טלפון' }, { key: 3, value: 'פקס' }]


  constructor(private add_customer: AddCustomerService, private get_cities_or_streets: OuterApiService, private cd: ChangeDetectorRef, private get_meansCommun: MeanCommunService) {

    this.cutomersForm = new FormGroup({
      customerName: new FormControl('', [Validators.required, Validators.pattern('^[a-zA-Zא-ת ]+$')]),
      customerType: new FormControl(['', Validators.required]),
      identification: new FormControl('', [Validators.required, Validators.pattern('^[0-9]+$'), Validators.maxLength(9), Validators.minLength(9)]),
      city: new FormControl('', [Validators.required, this.cityFieldControl()]),
      street: new FormControl('', [Validators.required, this.streetFieldControl()]),
      houseNumber: new FormControl('', [Validators.required]),
      meansOfCommunicationArray: new FormArray([]),
      nameForInvoice: new FormControl('', [Validators.required]),
      cityForInvoice: new FormControl('', [Validators.required]),
      streetForInvoice: new FormControl('', [Validators.required]),
      houseNumberForInvoice: new FormControl('', [Validators.required]),
    });
    // this.cutomersForm = new FormGroup({
    //   customerName: new FormControl(''),
    //   customerType: new FormControl(''),
    //   identification: new FormControl(''),
    //   city: new FormControl('', [ this.cityFieldControl()]),
    //   street: new FormControl('',[ this.streetFieldControl()]),
    //   houseNumber: new FormControl(),
    //   meansOfCommunicationArray:new FormArray([]),
    //   nameForInvoice: new FormControl(''),
    //   cityForInvoice: new FormControl(''),
    //   streetForInvoice: new FormControl(''),
    //   houseNumberForInvoice: new FormControl(''),
    // });


  }


  //  selectOptions: string[] = ['טלפון', 'מייל', 'פקס'];  // אפשרויות בחירה לאמצעי תקשורת
  //  availableOptions: Observable<string[]>[] = []; // אפשרויות זמינות לאמצעי תקשורת

  ngOnInit(): void {

    this.get_cities_or_streets.getCityes().subscribe(
      value => {
        if (value && value.result && value.result.records) {
          this.cities = value.result.records.map(record => record.שם_ישוב.trim()).slice(1);

          console.log(this.cities);
        }
      },
      error => { alert("getCities_Faild"); }
    );

    // this.get_meansCommun.GetMeansCommu().subscribe(
    //   value => {
    //       this.selectOptions =value;

    //       console.log(this.selectOptions);
    //     },
    //   error => { alert("getMeansCommu_Faild"); }
    // );

    this.filteredCityOptions = this.cutomersForm.get('city')?.valueChanges.pipe(
      startWith(''),
      map(value => this.filterCity(value || '')));





    this.filteredStreetOptions = this.cutomersForm.get('street')?.valueChanges.pipe(
      startWith(''),
      map(value => this.filterStreet(value || '')));





    this.cutomersForm.get('identification')?.disable()
    this.cutomersForm.get('customerType')?.valueChanges.subscribe(value => {
      if (value) {
        this.cutomersForm.get('identification')?.enable();
      } else {
        this.cutomersForm.get('identification')?.disable();
      }
    })


    // this.updateAvailableOptions(); 
    this.addCommunication();

    // this.cutomersForm.get('meansOfCommunicationArray')?.valueChanges.subscribe(array => {
    //   array.forEach((control, index) => {
    //     if (control && control.selectMean) {
    //       this.onMeanSelectionChange(control.selectMean, index);
    //     }
    //   });
    // });


  }


  cities: string[] = [];
  streets: string[] = [];

  cutomersForm: FormGroup

  communicationForm: FormGroup

  selectedCustomerType: string

  filteredCityOptions: Observable<string[]>;

  filteredStreetOptions: Observable<string[]>;

  public i: any;
  public counter: number = 0;

  n: NewCustomerDetiles;



  isFirstCommunucationAddition: Boolean = true; // משתנה לעקוב אם זו הפעם הראשונה

  onCustomerTypeChange(event: any) {
    const selectedValue = event.value;
    if (selectedValue === "1") {
      this.selectedCustomerType = "1"; // תז
    } else if (selectedValue === "2") {
      this.selectedCustomerType = "2"; // חפ
    }
  }

  filterCity(value: string): string[] {
    const filterValue = value.toLowerCase();

    return this.cities.filter(option => option.toLowerCase().includes(filterValue));
  }


  filterStreet(value: string): string[] {
    const filterValue = value.toLowerCase();

    return this.streets.filter(option => option.toLowerCase().includes(filterValue));
  }


  GetStreets() {
    const cityControl = this.cutomersForm.get('city');
    const cityName = cityControl.value;

    if (cityControl.valid) {

      this.get_cities_or_streets.getStreets(cityName).subscribe(
        value => {
          if (value && value.result && value.result.records) {
            this.streets = [];
            this.cutomersForm.get('street').reset();
            this.streets = value.result.records.map(record => record.שם_רחוב).filter(street => street !== cityName);

            console.log(this.streets);
          }

        },
        error => { alert("getStreets_Faild"); }

      );
    }
  }

  onCityChange() {
    const cityValue = this.cutomersForm.get('city')?.value;
    if (cityValue) {
      this.GetStreets();
    }
  }

  onCitySelected(event: any) {
    const selectedCity = event.option.value;
    this.cutomersForm.get('city')?.setValue(selectedCity);
    this.GetStreets();
  }

  onCityBlur() {
    this.GetStreets();
  }

  streetFieldControl(): ValidatorFn {


    return (control: FormControl) => {
      const value = control.value ? control.value.trim() : ''; // מסיר רווחים מתחילת וסוף הערך

      if (!value) {
        console.log("the value is valid")
        return null; // אם הערך ריק, אז אין שגיאה
      }


      if (this.streets.includes(control.value) && control.value != ' ') {
        console.log("the value is valid")
        return null;
      }
      else {
        console.log("the value is invalid")
        return { 'streetError': true }
      };

    }
  }

  cityFieldControl(): ValidatorFn {


    return (control: FormControl) => {
      const value = control.value ? control.value.trim() : ''; // מסיר רווחים מתחילת וסוף הערך

      if (!value) {
        console.log("the value is valid")
        return null; // אם הערך ריק, אז אין שגיאה
      }


      if (this.cities.includes(control.value) && control.value != ' ') {
        console.log("the value is valid")
        return null;
      }
      else {
        console.log("the value is invalid")
        return { 'cityError': true }
      };

    }
  }

  get MeansOfCommunicationArray() {
    return this.cutomersForm.get('meansOfCommunicationArray') as FormArray;
  }

  addCommunication() {

    this.MeansOfCommunicationArray.push(new FormGroup({
      selectMean: new FormControl(),
      details: new FormControl(''),
      main: new FormControl(false) // אם זו הפעם הראשונה, הגדר את הערך ל-1
    }));
    // this.updateAvailableOptions();
    this.counter++;
    this.isFirstCommunucationAddition = false; // אחרי הפעם הראשונה, עדכן את המשתנה
    this.cd.detectChanges(); // אם יש צורך ב־ChangeDetection ידני
  }



  // updateAvailableOptions() {

  // this.availableOptions = this.MeansOfCommunicationArray.controls.map((control, index) => {
  //   return of(this.selectOptions.filter(option =>
  //     !this.MeansOfCommunicationArray.controls.some((ctrl, i) => i !== index && ctrl.get('selectMean')?.value === option)
  //   ));
  // });
  // }


  // updateValidators(index: number) {
  //   console.log("index",index)
  //   const control = this.getCommunicationControl(index, 'details');
  //     const selectedMean = this.getCommunicationControl(index, 'selectMean')?.value;
  //     console.log("selectedMean",selectedMean)

  //     // ננקה את כל ה-Validators הקודמים
  //     control.clearValidators();

  //     // הוספת ה-Validators המתאימים לכל אמצעי קשר
  //     switch (selectedMean) {
  //       case 'מייל':
  //         control.setValidators([Validators.required, Validators.email]);
  //         break;
  //       case 'טלפון':
  //       case 'פקס':
  //         console.log("wwww")
  //         control.setValidators([Validators.required, Validators.pattern('^\\+?\\d{1,4}?[-.\\s]?\\(?\\d{1,3}?\\)?[-.\\s]?\\d{1,4}[-.\\s]?\\d{1,4}[-.\\s]?\\d{1,9}$')]);
  //         break;
  //       default:
  //         control.setValidators([Validators.required]);
  //         break;
  //     }
  // console.log("ttttt")
  //     // נעדכן את מצב ה-Validation
  //     control?.updateValueAndValidity();
  // }

  // getCommunicationControl(index: number, controlName: string): FormControl {
  //   const formGroup = this.MeansOfCommunicationArray.at(index) as FormGroup;
  //   if (!formGroup) return null;
  //   return formGroup.get(controlName) as FormControl;
  // }


  onMeanSelectionChange(event: any, index: number) {

    const selectedValue = event.value;

  }





  // getInputType(index: number): string {
  //   const selectedMean = this.getCommunicationControl(index, 'selectMean')?.value;

  //   // עדכון Validators כאן

  //   //את זה שמתי בהערה
  //   // this.updateValidators(index);

  //   switch (selectedMean) {
  //     case 'מייל':
  //       return 'email';
  //     case 'טלפון':
  //     case 'פקס':
  //       return 'tel';
  //     default:
  //       return 'text';
  //   }

  // }

  // getPatternErrorMessage() {
  //   const selectedMean = this.cutomersForm.get('selectMean')?.value;
  //   if (selectedMean === 'טלפון') {
  //     return 'יש להזין מספר טלפון תקין';
  //   } else if (selectedMean === 'פקס') {
  //     return 'יש להזין מספר פקס תקין';
  //   }
  //   return '';
  // }


  // onKeydown(event: KeyboardEvent) {
  //   if (event.key !== 'Tab' && event.key !== 'ArrowUp' && event.key !== 'ArrowDown' && event.key !== 'Enter' && event.key !== 'Escape') {
  //     event.preventDefault();
  //   }
  // }

  resetForm() {
    this.cutomersForm.reset({
      customerName: '',
      customerType: '',
      identification: '',
      city: '',
      street: ''
    });
    this.cutomersForm.markAsUntouched();
    this.cutomersForm.markAsPristine();



  }



  addNewCustomer() {

    this.cutomersForm.markAllAsTouched();


    //  console.log('cutomersForm',this.cutomersForm.value);
    var c: NewCustomerDetiles = this.cutomersForm.value
    // console.log(c, 'ששששששששששש');
    // c.meansCommunication.map(x => x.selectMean = <number>x.selectMean)
    // console.log(c.meansCommunication, 'this.cutomersForm.value');
    var cc = this.cutomersForm.controls['meansOfCommunicationArray'].value.filter(x => {
      if (x.selectMean == "1")
        x.selectMean = 1
      if (x.selectMean == "2")
        x.selectMean = 2
      if (x.selectMean == "3")
        x.selectMean = 3
      return x
    })
    console.log(cc, 'this.cutomersForm.value');
    c.meansCommunication = cc
    return this.add_customer.AddCustomer(c).subscribe(value => { console.log("addCustomer_Success") },
      error => { alert("addCustomer_Faild") })
  }


}
