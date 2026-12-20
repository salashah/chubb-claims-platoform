import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ClaimsList } from './claims-list';

describe('ClaimsList', () => {
  let component: ClaimsList;
  let fixture: ComponentFixture<ClaimsList>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ClaimsList]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ClaimsList);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
