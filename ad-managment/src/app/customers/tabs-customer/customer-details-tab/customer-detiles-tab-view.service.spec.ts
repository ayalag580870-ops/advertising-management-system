import { TestBed } from '@angular/core/testing';

import { CustomerDetilesTabViewService } from './customer-detiles-tab-view.service';

describe('CustomerDetilesTabViewService', () => {
  let service: CustomerDetilesTabViewService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CustomerDetilesTabViewService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
