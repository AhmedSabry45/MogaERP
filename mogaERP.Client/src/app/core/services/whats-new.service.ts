import { Injectable } from '@angular/core';
import { environment } from '../../../env/environment';
@Injectable({
  providedIn: 'root'
})
export class WhatsNewService {
  private readonly STORAGE_KEY = 'lastSeenVersion';

  shouldShowModal(): boolean {
    const lastSeen = localStorage.getItem(this.STORAGE_KEY);
    return lastSeen !== environment.version;
  }

  markAsSeen(): void {
    localStorage.setItem(this.STORAGE_KEY, environment.version);
  }
}
