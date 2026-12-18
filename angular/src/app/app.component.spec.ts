import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { AppComponent } from './app.component';

describe('AppComponent', () => {
  let http: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AppComponent],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('asks the user to pick a make and year first', () => {
    const fixture = TestBed.createComponent(AppComponent);
    fixture.detectChanges();

    const text = (fixture.nativeElement as HTMLElement).textContent;
    expect(text).toContain('Choose a make and a model year');
  });

  it('loads vehicle types and models once make and year are chosen', () => {
    const fixture = TestBed.createComponent(AppComponent);
    const app = fixture.componentInstance;
    fixture.detectChanges();

    app.onMakeChange({ id: 474, name: 'HONDA' });
    app.onYearChange('2015');
    fixture.detectChanges();

    http.expectOne('/api/makes/474/vehicle-types').flush([{ id: 2, name: 'Passenger Car' }]);
    http
      .expectOne('/api/makes/474/models?year=2015')
      .flush({ makeId: 474, year: 2015, vehicleType: null, count: 1, models: [{ id: 1, name: 'Civic', vehicleType: null }] });
    fixture.detectChanges();

    const text = (fixture.nativeElement as HTMLElement).textContent;
    expect(text).toContain('Passenger Car');
    expect(text).toContain('Civic');
  });

  it('refetches models with the vehicle type when a type chip is chosen', () => {
    const fixture = TestBed.createComponent(AppComponent);
    const app = fixture.componentInstance;
    app.onMakeChange({ id: 474, name: 'HONDA' });
    app.onYearChange('2015');
    fixture.detectChanges();
    http.expectOne('/api/makes/474/vehicle-types').flush([]);
    http.expectOne('/api/makes/474/models?year=2015').flush({ makeId: 474, year: 2015, vehicleType: null, count: 0, models: [] });

    app.selectType('Passenger Car');
    fixture.detectChanges();

    const req = http.expectOne((r) => r.url === '/api/makes/474/models' && r.params.has('vehicleType'));
    expect(req.request.params.get('vehicleType')).toBe('Passenger Car');
    req.flush({ makeId: 474, year: 2015, vehicleType: 'Passenger Car', count: 0, models: [] });
  });
});
