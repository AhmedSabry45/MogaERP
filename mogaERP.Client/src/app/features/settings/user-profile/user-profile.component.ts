import { Component } from '@angular/core';
import { HrService } from '../../../core/services/hr.service';
import { environment } from '../../../../env/environment';

@Component({
  selector: 'app-user-profile',
  templateUrl: './user-profile.component.html',
  styleUrl: './user-profile.component.css'
})
export class UserProfileComponent {
  userId!: string;
  userData!: any;
  constructor(private hrService: HrService) {
    this.userId = sessionStorage.getItem('userId')!;
  }
  ngOnInit(): void {
    const savedTheme = localStorage.getItem('theme');
    const toggle = document.getElementById('themeToggle') as HTMLInputElement;

    if (savedTheme === 'dark') {
      document.body.classList.add('dark-theme');
      toggle.checked = true;
    }
    this.getUserData();
  }
  getUserData() {
    this.hrService.getEmployeeDataByUserId(this.userId).subscribe({
      next: (res: any) => {
        this.userData = res.result;
        console.log(this.userData);
      },
      error: (err) => {
        console.log(err);
      }
    })
  }
  getImageUrl(imagePath: string): string {
    return `${environment.baseUrlForMedia}/${imagePath}`;
  }

  getGender(gender: string) {
    if (gender === "Male") {
      return "ذكر";
    } else {
      return "انثى";
    }
  }
  toggleDarkMode() {
    const body = document.body;
    body.classList.toggle('dark-theme');
    const isDark = body.classList.contains('dark-theme');
    localStorage.setItem('theme', isDark ? 'dark' : 'light');
  }
}
