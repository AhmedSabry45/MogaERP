import { Injectable, NgZone } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import * as signalR from '@microsoft/signalr';
import { BehaviorSubject } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class NotificationsService {
  private apiUrl = 'https://localhost:7041/api/Notifications';
  private hubUrl = 'https://localhost:7041/hubs/notifications';

  private hubConnection!: signalR.HubConnection;

  notifications$ = new BehaviorSubject<any[]>([]);
  unreadCount$ = new BehaviorSubject<number>(0);

  private originalTitle = document.title;
  private titleInterval: any;
  private soundInterval: any;
  private sound = new Audio('assets/vendors/sounds/bell-notification.wav');

  constructor(private http: HttpClient, private ngZone: NgZone) {}

  startConnection(): void {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(this.hubUrl, {
        withCredentials: true,
      })
      .withAutomaticReconnect()
      .build();

    this.hubConnection
      .start()
      .then(() => {
        console.log('SignalR Connected');
        this.registerHubListeners();
        this.loadInitialData();
      })
      .catch((err) => console.error('SignalR Connection Error:', err));
  }

  private registerHubListeners(): void {
    this.hubConnection.on('ReceiveNotification', (notification) => {
      this.ngZone.run(() => {
        console.log('New Notification Received', notification);
        const current = this.notifications$.value;
        this.notifications$.next([notification, ...current]);
        this.unreadCount$.next(this.unreadCount$.value + 1);
        if (document.hidden) {
          this.startTitleBlink();
          this.startSoundAlert();
        }
      });
    });

    this.hubConnection.on('UnreadCountUpdated', (count: number) => {
      this.ngZone.run(() => {
        console.log('Unread Count Updated', count);
        this.unreadCount$.next(count);
      });
    });
  }

  private loadInitialData(): void {
    this.loadNotifications();
    this.loadUnreadCount();
  }

  loadNotifications(page = 1, pageSize = 4): void {
    this.http
      .get<any>(`${this.apiUrl}?page=${page}&pageSize=${pageSize}`)
      .subscribe({
        next: (res) => {
          const notif = res?.result?.data || [];
          this.notifications$.next(notif);
        },
        error: (err) => console.error('Error loading notifications:', err),
      });
  }

  loadUnreadCount(): void {
    this.http.get<any>(`${this.apiUrl}/unread-count`).subscribe({
      next: (res) => {
        const count = res?.result ?? 0;
        this.unreadCount$.next(count);
      },
      error: (err) => console.error('Error loading unread count:', err),
    });
  }

  markAsRead(id: number): void {
    this.http.post(`${this.apiUrl}/mark-read/${id}`, {}).subscribe({
      next: () => {
        const updated = this.notifications$.value.map((n) =>
          n.id === id ? { ...n, isRead: true } : n
        );
        this.notifications$.next(updated);
      },
      error: (err) => console.error('Error marking as read:', err),
    });
  }

  markAllAsRead(): void {
    this.http.put(`${this.apiUrl}/mark-all-read`, {}).subscribe({
      next: () => {
        const updated = this.notifications$.value.map((n) => ({
          ...n,
          isRead: true,
        }));
        this.notifications$.next(updated);
        this.unreadCount$.next(0);
      },
      error: (err) => console.error('Error marking all as read:', err),
    });
  }

  private startTitleBlink(): void {
    if (this.titleInterval) return;
    let toggle = false;
    this.titleInterval = setInterval(() => {
      document.title = toggle ? 'New Notification!' : this.originalTitle;
      toggle = !toggle;
    }, 1000);

    document.addEventListener('visibilitychange', () => {
      if (!document.hidden) this.stopAlerts();
    });
  }

  private startSoundAlert(): void {
    if (this.soundInterval) return;
    this.soundInterval = setInterval(() => {
      this.sound.currentTime = 0;
      this.sound.play().catch(() => {});
    }, 3000);
  }

  private stopAlerts(): void {
    if (this.titleInterval) {
      clearInterval(this.titleInterval);
      this.titleInterval = null;
      document.title = this.originalTitle;
    }

    if (this.soundInterval) {
      clearInterval(this.soundInterval);
      this.soundInterval = null;
    }
  }
}
