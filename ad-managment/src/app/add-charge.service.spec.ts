import { TestBed } from '@angular/core/testing';

import { AddChargeService } from './add-charge.service';

describe('AddChargeService', () => {
  let service: AddChargeService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(AddChargeService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
