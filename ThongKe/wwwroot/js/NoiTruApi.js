$(function () {
    function formatDate(date) {
        let year = date.getFullYear();
        let month = String(date.getMonth() + 1).padStart(2, '0');
        let day = String(date.getDate()).padStart(2, '0');
        return `${year}-${month}-${day}`;
    }

    function getInitialDate() {
        let storedDate = localStorage.getItem('selectedDate');
        let today = new Date();
        let formattedToday = formatDate(today);

        if (storedDate) {
            let storedDateObj = new Date(storedDate);
            if (formatDate(storedDateObj) === formattedToday) {
                return storedDateObj;
            }
        }
        localStorage.setItem('selectedDate', today.toISOString());
        return today;
    }

    function onDateChange(newDate) {
        let selectedDate = new Date(newDate);
        if (!isNaN(selectedDate)) {
            localStorage.setItem('selectedDate', selectedDate.toISOString());
            loadThongKe(selectedDate);
        } else {
            console.error('Invalid date:', newDate);
        }
    }

    $(document).ready(function () {
        $('#dateInput').on('change', function () {
            let newDate = $(this).val();
            onDateChange(newDate);
        });

        let initialDate = getInitialDate();
        $('#dateInput').val(formatDate(initialDate));
        loadThongKe(initialDate);
    });


    function loadThongKe(date) {
        let formattedDate = formatDate(date);
        let startDate = new Date(date);
        let endDate = new Date(startDate);
        endDate.setDate(startDate.getDate() - 7);
        let formattedEndDate = formatDate(endDate);

        //NỘI TRÚ

            $.ajax({
            url: `/api/NoiTruApi/ThongKeNoiTru/${formattedDate}`,
            method: 'GET',
            success: function (data) {
                let tableBody = '';
                data.forEach((item, index) => {
                    tableBody += `
                        <div class="col-lg-12 col-12">
                           <div class="small-box bg-primary">
                                <div class="row m-2 inner justify-content-between align-items-center">
                                    <span>${item.tenThongKe}</span>
                                    <span><strong> ${item.giaTri}</strong></h4>
                                </div>
                            </div>
                         </div>
                    `;
                });
                $('#logThongKeNoiTru').html(tableBody);
            }
        });

        $.ajax({
            url: `/api/NoiTruAPI/DieuTriTheoKhoa/${formattedDate}`,
            method: 'GET',
            success: function (data) {
                let labels = [];
                let soLuongData = [];

                data.forEach(item => {
                    labels.push(item.tenKhoaPhong);
                    soLuongData.push(item.soLuong);
                });

                // Xóa biểu đồ cũ nếu tồn tại
                $('#barChart3').remove();

                // Thêm canvas mới cho biểu đồ cột
                $('#barChart3Container').append('<canvas id="barChart3" width="800" height="400"></canvas>');

                // Vẽ biểu đồ cột mới
                var ctx = document.getElementById('barChart3').getContext('2d');
                new Chart(ctx, {
                    type: 'bar',
                    data: {
                        labels: labels,
                        datasets: [{
                            label: 'Số Lượng',
                            backgroundColor: 'rgba(60,141,188,0.9)',
                            borderColor: 'rgba(60,141,188,0.8)',
                            pointRadius: false,
                            pointColor: '#3b8bba',
                            pointStrokeColor: 'rgba(60,141,188,1)',
                            pointHighlightFill: '#fff',
                            pointHighlightStroke: 'rgba(60,141,188,1)',
                            data: soLuongData
                        }]
                    },
                    options: {
                        responsive: true,
                        maintainAspectRatio: false,
                        plugins: {
                            labels: {
                                render: 'value',
                                fontColor: '#000',
                                fontStyle: 'bold',
                            }
                        }
                    }
                });
            },
            error: function (xhr, status, error) {
                console.error('Lỗi:', status, error);
            }
        });

        $.ajax({
            url: `/api/NoiTruApi/BieuDoCaMo/${formattedEndDate}/${formattedDate}`,
            method: 'GET',
            success: function (data) {
                let labels = [];
                let soLuongData1 = {};
                let soLuongData2 = {};
                let soLuongData3 = {};

                data.forEach(item => {
                    let formattedDate = new Date(item.t).toLocaleDateString('en-GB');

                    if (!labels.includes(formattedDate)) {
                        labels.push(formattedDate);
                        soLuongData1[formattedDate] = 0;
                        soLuongData2[formattedDate] = 0;
                        soLuongData3[formattedDate] = 0;
                    }

                    soLuongData1[formattedDate] += item.soLuong1;
                    soLuongData2[formattedDate] += item.soLuong2;
                    soLuongData3[formattedDate] += item.soLuong3;
                });

                let soLuongData1Array = labels.map(date => soLuongData1[date]);
                let soLuongData2Array = labels.map(date => soLuongData2[date]);
                let soLuongData3Array = labels.map(date => soLuongData3[date]);

                let tongSoLuong1 = soLuongData1Array.reduce((a, b) => a + b, 0);
                let tongSoLuong2 = soLuongData2Array.reduce((a, b) => a + b, 0);
                let tongSoLuong3 = soLuongData3Array.reduce((a, b) => a + b, 0);

                $('#keHoachThongSo').text(`Kế hoạch: ${tongSoLuong1}`);
                $('#capCuuThongSo').text(`Cấp cứu: ${tongSoLuong2}`);
                $('#yeuCauThongSo').text(`Yêu cầu: ${tongSoLuong3}`);

                var barChartData2 = {
                    labels: labels,
                    datasets: [
                        {
                            label: `Kế hoạch: ${tongSoLuong1}`,
                            backgroundColor: 'rgba(60,141,188,0.9)',
                            borderColor: 'rgba(60,141,188,0.8)',
                            data: soLuongData1Array
                        },
                        {
                            label: `Cấp cứu: ${tongSoLuong2}`,
                            backgroundColor: 'rgba(210, 214, 222, 1)',
                            borderColor: 'rgba(210, 214, 222, 1)',
                            data: soLuongData2Array
                        },
                        {
                            label: `Yêu cầu: ${tongSoLuong3}`,
                            backgroundColor: 'rgba(255, 159, 64, 0.9)',
                            borderColor: 'rgba(255, 159, 64, 0.8)',
                            data: soLuongData3Array
                        }
                    ]
                };

                var barChartOptions2 = {
                    responsive: true,
                    maintainAspectRatio: false,
                    scales: {
                        x: {
                            stacked: false,
                            ticks: {
                                autoSkip: false
                            }
                        },
                        y: {
                            stacked: false
                        }
                    },
                    plugins: {
                        labels: {
                            render: 'value',
                            fontColor: '#000',
                            fontStyle: 'bold'
                        }
                    }
                };

                $('#barChart2').remove(); // Xóa phần tử canvas cũ
                $('#barChart2Container').append('<canvas id="barChart2" width="400" height="400"></canvas>'); // Thêm canvas mới
                var barChartCanvas2 = $('#barChart2').get(0).getContext('2d'); // Lấy ngữ cảnh 2D của canvas mới

                new Chart(barChartCanvas2, {
                    type: 'bar',
                    data: barChartData2,
                    options: barChartOptions2
                });
            },
            error: function (xhr, status, error) {
                console.error('Lỗi:', status, error);
            }

        });
    }

    setInterval(function () {
        let today = new Date();
        if (formatDate(today) === formatDate(selectedDate)) {
            loadThongKe(today);
        } else {
            console.log(selectedDate);
            loadThongKe(selectedDate);
        }
    }, 60000);
    let selectedDate = getInitialDate();
});