import { TestBed } from '@angular/core/testing';

import { CustomerChargesTabViewService } from './customer-charges-tab-view.service';

describe('CustomerChargesTabViewService', () => {
  let service: CustomerChargesTabViewService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CustomerChargesTabViewService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
