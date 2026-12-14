import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MetadataListTable } from './metadata-list-table';

describe('MetadataListTable', () => {
  let component: MetadataListTable;
  let fixture: ComponentFixture<MetadataListTable>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MetadataListTable],
    }).compileComponents();

    fixture = TestBed.createComponent(MetadataListTable);
    fixture.componentRef.setInput('rows', []);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
