import { Component } from '@angular/core';
import { WhatsNewService } from '../../core/services/whats-new.service';
import { environment } from '../../../env/environment';
@Component({
  selector: 'app-whats-new',
  templateUrl: './whats-new.component.html',
  styleUrl: './whats-new.component.css'
})
export class WhatsNewComponent {
  
  showModal = false;
  version = environment.version;

  updates = [
    {
      title: '🧠 إضافة وحدة إدارة علاقات العملاء (CRM)',
      description: 'إطلاق وحدة إدارة علاقات العملاء (CRM) الجديدة، التي تسمح بمتابعة العملاء، وإدارة فرص البيع، وتتبع الحالات بسهولة واحترافية.'
    },
    {
      title: '✅ إضافة نظام متكامل لإدارة المهام',
      description: 'إضافة نظام متكامل لإدارة المهام، يمكنك من إنشاء المهام، تعيينها، تتبع حالتها، وإدارة الأولويات بسهولة.'
    },
    {
      title: '📁 إضافة وحدة إدارة المشاريع',
      description: 'إطلاق وحدة إدارة المشاريع التي تتيح لك تنظيم المشاريع، تقسيمها لمهام فرعية، وتتبع التقدم الزمني لكل مشروع.'
    },
    {
      title: '⚡ تحسين الأداء',
      description: 'تم تحسين سرعة تحميل الصفحة الرئيسية بنسبة 30٪.'
    },
  ];

  generalNotes = [
    'حل بعض الأخطاء التي كانت تؤدي إلى بطء في التقارير.',
    'تحسين تجربة المستخدم في البحث داخل الجداول.',
    'إضافة دعم للعرض الليلي (Dark Mode).'
  ];

  constructor(private whatsNewService: WhatsNewService) {}

  ngOnInit(): void {
    if (this.whatsNewService.shouldShowModal()) {
      this.showModal = true;
      setTimeout(() => {
        const modalElement = document.getElementById('whatsNewModal');
        if (modalElement) {
          modalElement.classList.add('show');
        }
      });
    }
  }
  

  closeModal(): void {
    this.whatsNewService.markAsSeen();
    this.showModal = false;
  }
}
