import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HeaderMainPage } from './header-main-page';

describe('HeaderMainPage', () => {
  let component: HeaderMainPage;
  let fixture: ComponentFixture<HeaderMainPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HeaderMainPage],
    }).compileComponents();

    fixture = TestBed.createComponent(HeaderMainPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
