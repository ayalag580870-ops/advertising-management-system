import { TestBed } from '@angular/core/testing';

import { ChargesTableService } from './charges-table.service';

describe('ChargesTableService', () => {
  let service: ChargesTableService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ChargesTableService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
