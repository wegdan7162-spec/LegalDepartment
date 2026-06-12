// ===============================
// تطور القضايا
// ===============================

var casesOptions = {
    chart: {
        type: 'area',
        height: 320,
        toolbar: {
            show: false
        }
    },
    series: [
        {
            name: 'قضايا جديدة',
            data: [12, 19, 25, 18, 35, 42, 30, 50, 48, 55, 60, 70]
        },
        {
            name: 'قضايا مغلقة',
            data: [8, 12, 18, 15, 22, 28, 25, 35, 38, 40, 52, 58]
        }
    ],
    xaxis: {
        categories: [
            'يناير',
            'فبراير',
            'مارس',
            'أبريل',
            'مايو',
            'يونيو',
            'يوليو',
            'أغسطس',
            'سبتمبر',
            'أكتوبر',
            'نوفمبر',
            'ديسمبر'
        ]
    },
    colors: ['#1B4332', '#D4AF37'],
    stroke: {
        curve: 'smooth'
    }
};

new ApexCharts(
    document.querySelector("#casesChart"),
    casesOptions
).render();


// ===============================
// توزيع القضايا
// ===============================

var distributionOptions = {
    chart: {
        type: 'donut',
        height: 320
    },
    labels: [
        'عمالية',
        'مدنية',
        'تجارية',
        'إدارية',
        'تأمينية'
    ],
    series: [35, 25, 20, 12, 8],
    colors: [
        '#1B4332',
        '#2D6A4F',
        '#40916C',
        '#D4AF37',
        '#E9C46A'
    ]
};

new ApexCharts(
    document.querySelector("#distributionChart"),
    distributionOptions
).render();


// ===============================
// أداء المحامين
// ===============================

var lawyersOptions = {
    chart: {
        type: 'bar',
        height: 320,
        toolbar: {
            show: false
        }
    },
    series: [{
        name: 'عدد القضايا',
        data: [55, 48, 40, 32, 25]
    }],
    xaxis: {
        categories: [
            'أحمد',
            'محمد',
            'علي',
            'خالد',
            'محمود'
        ]
    },
    colors: ['#1B4332']
};

new ApexCharts(
    document.querySelector("#lawyersChart"),
    lawyersOptions
).render();


// ===============================
// القضايا حسب المحكمة
// ===============================

var courtsOptions = {
    chart: {
        type: 'radar',
        height: 320
    },
    series: [{
        name: 'عدد القضايا',
        data: [90, 75, 60, 45, 30]
    }],
    labels: [
        'طرابلس',
        'بنغازي',
        'مصراتة',
        'الزاوية',
        'سبها'
    ],
    colors: ['#D4AF37']
};

new ApexCharts(
    document.querySelector("#courtsChart"),
    courtsOptions
).render();